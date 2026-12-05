# Release notes

One file per release, named `vX.Y.Z.md` to match the tag. The app shows the bullets on Home; the release workflow uses the whole file as the GitHub release text and adds the download and checksum details itself.

Keep each note short and for users:

- 3 to 6 bullets, one line each, starting with **New**, **Improved** or **Fixed**.
- Say what changed for the user, not how it was built. Leave out internal refactors, test counts, review findings, file names and known-limitation essays.
- Merge related changes into one bullet.

Template:

```markdown
# SimpLoaderVI X.Y.Z

- New: one-line summary of a new feature.
- Improved: one-line summary of something that works better.
- Fixed: one-line summary of a bug that no longer happens.
```

Anything under a `## ` heading appears only on GitHub, not in the app. Use it rarely, for a one-time note such as an upgrade step.

Every note ends with a `## From Americas Launcher (upstream)` section (from 2.2.17 on): one-line bullets for what this version took over from [isaac-btw/AmericasLauncher](https://github.com/isaac-btw/AmericasLauncher), naming the upstream version or commit where it helps, or `- Nothing new from upstream in this version.` It does not count toward the 3 to 6 bullets and, being under a `## ` heading, shows only on GitHub. Put any other `## ` section before it.

```markdown
## From Americas Launcher (upstream)

- Ported: one-line summary of an upstream change (upstream X.Y.Z).
```
