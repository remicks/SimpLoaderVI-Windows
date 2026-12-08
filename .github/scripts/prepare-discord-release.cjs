// SPDX-License-Identifier: GPL-3.0-only
// Adapted from remicks/RMPCS-Windows .github/scripts/prepare-discord-release.cjs
// Source blob: 576a75e7f8c127ba1fd29026bc21e8cd9dd8b52c
'use strict';
const fs = require('node:fs');
const crypto = require('node:crypto');
const path = require('node:path');
const REPOSITORY = 'remicks/SimpLoaderVI-Windows';
const BASE = `https://github.com/${REPOSITORY}`;
function versionTag(value) {
  if (typeof value !== 'string' || value.trim() !== value || !/^v(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)$/.test(value)) throw new Error('Use an exact SimpLoaderVI release tag such as v3.1.0.');
  return value.slice(1);
}
function webhookToken(value) {
  let url;
  try { url = new URL((value || '').trim()); } catch { throw new Error('DISCORD_WEBHOOK_URL is missing or invalid. Set the repository Actions secret.'); }
  const match = /^\/api(?:\/v[0-9]+)?\/webhooks\/[0-9]{17,20}\/([A-Za-z0-9_-]{30,200})$/.exec(url.pathname);
  if (url.protocol !== 'https:' || !['discord.com', 'discordapp.com'].includes(url.hostname) || url.port || url.username || url.password || url.search || url.hash || !match) throw new Error('Use a standard HTTPS Discord webhook URL without query parameters.');
  return match[1];
}
function summarizeNotes(body) {
  // Keep announcements deterministic and short; the full changelog stays on GitHub.
  const lines = body.replace(/\r/g, '').replace(/```[^\n]*\n[\s\S]*?(?:```|$)/g, '').split('\n');
  const bullets = lines.filter(line => /^[-*+]\s+/.test(line)).map(line => line.replace(/^[-*+]\s+/, ''));
  const candidates = bullets.length ? bullets : lines.filter(line => line.trim() && !/^\s*(?:#|SimpLoaderVI\s+v\d|\[|https?:\/\/)/i.test(line));
  const highlights = [];
  for (const candidate of candidates) {
    let text = candidate.replace(/!?\[([^\]]*)\]\([^)]*\)/g, '$1').replace(/<[^>]*>/g, '').replace(/[*_`~]/g, '').replace(/@/g, '\uFF20').replace(/\s+/g, ' ').trim();
    if (!text) continue;
    text = text.match(/^.*?[.!?](?=\s|$)/u)?.[0] || text;
    if (text.length > 140) {
      const shortened = text.slice(0, 139).replace(/\s+\S*$/, '').trimEnd();
      text = shortened + '\u2026';
    }
    if (!highlights.includes(text)) highlights.push(text);
    if (highlights.length === 3) break;
  }
  return highlights.length ? highlights.map(text => `\u2022 ${text}`).join('\n') : 'See the release notes for details.';
}
function prepareRelease(release, tag) {
  const version = versionTag(tag);
  if (!release || release.draft !== false || release.tag_name !== tag || release.html_url !== `${BASE}/releases/tag/${tag}` || typeof release.body !== 'string' || release.body.length > 65536 || typeof release.prerelease !== 'boolean') throw new Error('The requested release is not a valid published SimpLoaderVI release.');
  const setupName = `SimpLoaderVI-${tag}-Setup-win-x64.exe`;
  const portableName = `SimpLoaderVI-${tag}-Portable-win-x64.zip`;
  const names = [setupName, portableName, 'SHA256SUMS.txt'];
  if (!Array.isArray(release.assets) || !names.every(name => release.assets.filter(a => a.name === name && a.state === 'uploaded' && Number.isSafeInteger(a.size) && a.size > 0 && a.browser_download_url === `${BASE}/releases/download/${tag}/${name}`).length === 1)) throw new Error('Release files are missing or still uploading. No announcement prepared.');
  const download = `${BASE}/releases/download/${tag}`;
  const notes = summarizeNotes(release.body);
  return {
    name: `SimpLoaderVI ${tag}${release.prerelease ? ' (Preview)' : ''}`,
    url: release.html_url,
    body: `${release.prerelease ? '**Preview release**' : '**New release**'}\n\n[Install SimpLoaderVI](${download}/${setupName}) | [Portable ZIP](${download}/${portableName})\n[Checksums](${download}/SHA256SUMS.txt)\n\n${notes}\n\n[Full release notes and all downloads](${release.html_url})`
  };
}
function testMessage(prepared, enabled) {
  return enabled ? { ...prepared, name: `[Test] ${prepared.name}`, body: `**Release announcements are now enabled**\nFuture SimpLoaderVI releases will be announced in this channel.\n\nThis is a Discord notification test. No new version is being announced. The latest published version and its downloads are linked below.\n\n${prepared.body.replace('**New release**', '**Latest release**').replace('**Preview release**', '**Existing preview release**')}` } : prepared;
}
async function readRelease(tag, token, fetcher = fetch) {
  versionTag(tag);
  const response = await fetcher(`https://api.github.com/repos/${REPOSITORY}/releases/tags/${encodeURIComponent(tag)}`, {
    redirect: 'error', signal: AbortSignal.timeout(15000),
    headers: { Accept: 'application/vnd.github+json', Authorization: `Bearer ${token}`, 'X-GitHub-Api-Version': '2022-11-28', 'User-Agent': 'SimpLoaderVI-release-announcements' }
  });
  if (!response.ok) throw new Error(`Release metadata could not be verified (HTTP ${response.status}).`);
  if (Number(response.headers.get('content-length')) > 1048576) throw new Error('Release metadata exceeds its size budget.');
  const chunks = []; let bytes = 0;
  for await (const chunk of response.body) { bytes += chunk.length; if (bytes > 1048576) throw new Error('Release metadata exceeds its size budget.'); chunks.push(chunk); }
  return JSON.parse(Buffer.concat(chunks).toString('utf8'));
}
function outputFields(file, fields) {
  for (const [name, value] of Object.entries(fields)) {
    const delimiter = `SimpLoaderVI_${crypto.randomUUID()}`;
    fs.appendFileSync(file, `${name}<<${delimiter}\n${value}\n${delimiter}\n`, 'utf8');
  }
}
async function main() {
  if (process.env.GITHUB_REPOSITORY !== REPOSITORY) throw new Error('Announcements are restricted to the SimpLoaderVI repository.');
  const token = webhookToken(process.env.DISCORD_WEBHOOK_URL);
  console.log(`::add-mask::${token}`);
  const tag = process.env.RELEASE_TAG;
  versionTag(tag);
  const prepared = testMessage(prepareRelease(await readRelease(tag, process.env.GH_TOKEN), tag), process.env.DISCORD_TEST === 'true');
  if (!process.env.GITHUB_OUTPUT) throw new Error('GitHub Actions output file is unavailable.');
  if (!process.env.RUNNER_TEMP) throw new Error('Runner temporary folder is unavailable.');
  const eventPath = path.join(process.env.RUNNER_TEMP, 'simploadervi-discord-release.json');
  fs.writeFileSync(eventPath, JSON.stringify({ release: { name: prepared.name, body: prepared.body, html_url: prepared.url } }), 'utf8');
  outputFields(process.env.GITHUB_OUTPUT, { ...prepared, event_path: eventPath });
  console.log(`Verified ${tag}: published release, complete download set, and webhook-secret format. No Discord request made during preflight.`);
}
if (require.main === module) main().catch(() => { console.error('Announcement preflight failed. Check the saved webhook secret, exact release tag and completed release files. Secret values were not printed.'); process.exitCode = 1; });
module.exports = { versionTag, webhookToken, summarizeNotes, prepareRelease, testMessage, readRelease, outputFields };
