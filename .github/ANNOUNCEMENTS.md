# Release announcements

Prepared for SimpLoaderVI using the same reusable GitHub Actions workflow and compact Discord embed layout as remicks/RMPCS-Windows. Adapted from its discord-release.yml (blob b1f07d57b309027a8122d51e7e2df1cb4c455cb7) and prepare-discord-release.cjs (blob 576a75e7f8c127ba1fd29026bc21e8cd9dd8b52c), under the repositories' GPL v3 license. Uses the same immutable Discord-action pin, with SimpLoaderVI naming and Vice Nights pink (#FF4FAE).

## One-time setup

1. In Discord, create a webhook in the intended release channel under Server Settings > Integrations > Webhooks. Copy its standard webhook URL.
2. Open https://github.com/remicks/SimpLoaderVI-Windows/settings/secrets/actions/new.
3. Set the name to DISCORD_WEBHOOK_URL and the secret value to the copied URL. Use the standard URL without a /github suffix. Do not put it in source files, issues or chat.
4. After the prepared workflows are committed/pushed, future successful releases call the announcement job after public publication. This method uses an Actions secret; no separate GitHub Settings > Webhooks entry is needed.

## Layout and behavior

- Username/footer: SimpLoaderVI Releases / SimpLoaderVI.
- Avatar and footer icon: the refined 2048px cyan/pink VI PNG with circular-crop margins, served from immutable artwork commit 0d5a5e1b4bcc7931ea0baedc7dcaabb4a41377be in this repository. No separate Discord avatar upload is required for workflow announcements.
- Embed title: SimpLoaderVI vX.Y.Z (previews labelled separately).
- Installer and portable links, followed by checksums.
- Three short changelog highlights, capped at 140 characters each, then a full release-notes/downloads link.
- Preflight requires the exact public release and all three nonempty, uploaded files at this repository's exact versioned GitHub download URLs. It checks upload metadata, not package contents/digests; the release pipeline verifies checksums before publication.
- Drafts, mismatched/foreign download URLs and incomplete releases refuse delivery. Webhook tokens are masked; changelog mentions are neutralized. Both jobs use read-only repository permissions and pinned actions.
- Ordinary source pushes affecting announcement files run only offline safeguard tests. They never announce the latest existing release. A failed Discord announcement does not remove/rebuild an already published app release.

## Preview and retry

Use Actions > Announce SimpLoaderVI releases > Run workflow, enter an exact published tag (for example v3.1.0). Leave announce off for preflight only. Setting test_message labels a requested test and explains that future releases will be announced in this channel, with links to the selected existing release; announce must also be enabled to actually post it. Adding the secret alone never posts a test or announces an existing release.

To announce an existing release or retry a failed delivery, explicitly run that workflow with the tag and announce enabled. Check previous delivery status first: manual reruns intentionally can send another message. No persistent exactly-once guarantee is claimed. The release job calls the reusable workflow explicitly because releases made with GITHUB_TOKEN do not normally trigger another release-event workflow; manually published releases also have a release:published path.

Offline validation: node --test .github/scripts/prepare-discord-release.test.cjs. No Discord request occurs in these tests or in the preflight. Only the final step, `node .github/scripts/prepare-discord-release.cjs send`, posts, and it posts only the prepared summary.

Since 3.5.1 releases are published by hand after signing, so the workflow runs on `release: published`. A third-party Discord action would read that event's full release notes and ignore the summary (GITHUB_EVENT_PATH cannot be overridden), which is why the post is built and sent by our own script, in the same layout as LootDrop and RMPCS.

## Activation and first delivery

Enabled from commit 469f6c0. GitHub run [47952791893](https://github.com/remicks/SimpLoaderVI-Windows/actions/runs/47952791893) completed successfully with release_tag=v3.1.0, announce=true and test_message=true. This was the single user-requested channel-introduction test, using the VI avatar/footer and existing-version download links. No new app release was created. Future release publication invokes the reusable workflow automatically. Do not rerun a successful delivery merely to check it; inspect the run instead.
