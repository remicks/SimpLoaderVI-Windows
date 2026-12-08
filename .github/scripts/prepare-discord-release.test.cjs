// SPDX-License-Identifier: GPL-3.0-only
// Adapted safeguards and layout checks from remicks/RMPCS-Windows.
'use strict';
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { versionTag, webhookToken, summarizeNotes, prepareRelease, testMessage, readRelease, outputFields } = require('./prepare-discord-release.cjs');
const base = 'https://github.com/remicks/SimpLoaderVI-Windows';
function release(tag = 'v3.1.0') {
  const names = [`SimpLoaderVI-${tag}-Setup-win-x64.exe`, `SimpLoaderVI-${tag}-Portable-win-x64.zip`, 'SHA256SUMS.txt'];
  return { draft: false, tag_name: tag, prerelease: false, html_url: `${base}/releases/tag/${tag}`, body: '# Changes\n- Cleaner Home. Technical detail.\n- Saved icons.\n- Easier setup.\n- More changes.', assets: names.map(name => ({ name, size: 100, state: 'uploaded', browser_download_url: `${base}/releases/download/${tag}/${name}` })) };
}
test('exact version tags reject paths, whitespace and shell syntax', () => {
  assert.equal(versionTag('v3.1.0'), '3.1.0');
  for (const value of ['latest', 'v3.1.0/other', 'v03.1.0', 'v3.1.0\n', 'v3.1.0;echo unsafe', undefined]) assert.throws(() => versionTag(value));
});
test('webhooks accept only standard official HTTPS paths', () => {
  const suffix = `/api/webhooks/123456789012345678/${'a'.repeat(68)}`;
  assert.equal(webhookToken('https://discord.com' + suffix), 'a'.repeat(68));
  for (const value of ['', 'http://discord.com' + suffix, 'https://discord.com.evil.test' + suffix, 'https://user@discord.com' + suffix, 'https://discord.com' + suffix + '?wait=true', 'https://discord.com' + suffix + '#x', 'https://127.0.0.1' + suffix, 'https://discord.com' + suffix + '/github']) assert.throws(() => webhookToken(value));
});
test('RMPCS-style compact layout uses this app and exactly its three downloads', () => {
  const prepared = prepareRelease(release(), 'v3.1.0');
  assert.equal(prepared.name, 'SimpLoaderVI v3.1.0');
  assert.match(prepared.body, /Install SimpLoaderVI/); assert.match(prepared.body, /Portable ZIP/); assert.match(prepared.body, /Checksums/);
  assert.ok(!/RMPCS|RUNTIMES|Offline setup|Rusty/.test(prepared.body));
  assert.ok(prepared.body.endsWith(`[Full release notes and all downloads](${base}/releases/tag/v3.1.0)`));
});
test('future versions use matching names rather than stale downloads', () => {
  const value = release('v3.1.1'); assert.match(prepareRelease(value, 'v3.1.1').body, /SimpLoaderVI-v3.1.1-Setup-win-x64.exe/);
  value.assets[0].name = 'SimpLoaderVI-v3.1.0-Setup-win-x64.exe'; assert.throws(() => prepareRelease(value, 'v3.1.1'));
});
test('draft, wrong repository/tag, incomplete and duplicate assets fail closed', () => {
  for (const change of [{draft:true}, {tag_name:'v3.1.1'}, {html_url:'https://evil.test'}, {assets:[]}, {prerelease:null}]) assert.throws(() => prepareRelease({...release(),...change},'v3.1.0'));
  for (const change of [{state:'new'}, {size:0}, {browser_download_url:'https://evil.test/file'}]) { const value=release(); Object.assign(value.assets[0],change); assert.throws(()=>prepareRelease(value,'v3.1.0')); }
  const duplicate = release(); duplicate.assets.push(duplicate.assets[0]); assert.throws(()=>prepareRelease(duplicate,'v3.1.0'));
});
test('summary is three short highlights without mentions or code examples', () => {
  const summary = summarizeNotes('```text\n- Hidden example\n```\n- **Updated** [settings](https://example.com). More details.\n- Notify @everyone safely.\n- ' + 'Long detail '.repeat(80) + '\n- Fourth item');
  assert.equal(summary.split('\n').length,3); assert.ok(summary.split('\n').every(x=>x.length<=142));
  assert.ok(!summary.includes('@')); assert.ok(!summary.includes('Hidden example')); assert.ok(!summary.includes('Fourth item'));
});
test('empty/prose and large notes retain compact previews', () => {
  assert.equal(summarizeNotes(''), 'See the release notes for details.');
  const value=release(); value.body=Array.from({length:100},(_,i)=>`- Change ${i}: ${'detail '.repeat(70)}`).join('\n');
  assert.ok(prepareRelease(value,'v3.1.0').body.length<1400); assert.ok(testMessage(prepareRelease(value,'v3.1.0'),true).body.length<1600);
});
test('preview releases and explicit tests are clearly labelled', () => {
  const value=release(); value.prerelease=true; const prepared=prepareRelease(value,'v3.1.0'); assert.match(prepared.name,/Preview/);
  assert.ok(testMessage(prepared,true).name.startsWith('[Test]')); assert.match(testMessage(prepared,true).body,/No new version is being announced/);
  assert.equal(testMessage(prepared,false),prepared);
  assert.match(testMessage(prepared,true).body,/Future SimpLoaderVI releases will be announced in this channel/);
  assert.ok(!testMessage(prepareRelease(release(),'v3.1.0'),true).body.includes('**New release**'));
});
test('metadata uses fixed authenticated GitHub endpoint and refuses redirects', async () => {
  const result=await readRelease('v3.1.0','fixture-read-token',async(url,options)=>{
    assert.equal(url,'https://api.github.com/repos/remicks/SimpLoaderVI-Windows/releases/tags/v3.1.0'); assert.equal(options.redirect,'error'); assert.equal(options.headers.Authorization,'Bearer fixture-read-token');
    return new Response(JSON.stringify(release()),{status:200});
  }); assert.equal(result.tag_name,'v3.1.0');
});
test('metadata refuses unavailable and oversized responses', async () => {
  await assert.rejects(readRelease('v3.1.0','fixture',async()=>new Response('',{status:404})));
  await assert.rejects(readRelease('v3.1.0','fixture',async()=>new Response('x'.repeat(1048577))));
});
test('multiline release output stays data without shell interpolation', () => {
  const fs=require('node:fs'),os=require('node:os'),path=require('node:path'); const dir=fs.mkdtempSync(path.join(os.tmpdir(),'simploadervi-announcement-')); const file=path.join(dir,'out');
  try { outputFields(file,{body:'line one\n$(not-executed)\nEOF\nline two'}); const text=fs.readFileSync(file,'utf8'); assert.match(text,/body<<SimpLoaderVI_/); assert.match(text,/\$\(not-executed\)/); }
  finally { fs.unlinkSync(file); fs.rmdirSync(dir); }
});
