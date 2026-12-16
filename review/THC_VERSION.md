# v4.2.0-THC version audit

- Existing v4.1.7 uses the stable GitHub /releases/latest endpoint and requires a numeric tag before it derives the installer or portable filename. A literal v4.2.0-THC cannot become an in-app offer, even if forced into the response.
- Tag workflow validation, the release packager, the signer and Discord likewise require numeric tags. The draft workflow explicitly marks the release non-prerelease. Only the GitHub release title, release notes and Help & About label use the edition name.
- Setup and application projects build as numeric 4.2.0. Setup receives the existing silent/relaunch flags; portable update retains the numeric journal and rollback. The package names, official repository, public key, signed repository/tag payload and release asset checking are unchanged.
- Offline tests use fake GitHub assets, throwaway cryptographic keys and disposable package fixtures. The actual locally built v4.1.7 updater assembly was also invoked on the two tag shapes without starting the app. No hosted 4.2.0 release, live upgrade, signer invocation or announcement is executed.
