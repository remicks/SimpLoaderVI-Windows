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
