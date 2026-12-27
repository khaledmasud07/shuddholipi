# Getting ShuddhoLipi signed with a trusted certificate (free)

The app currently signs itself with a self-signed certificate, which Windows does not trust, so it
shows as an unknown publisher. To get a **trusted** signature without buying a certificate, use
**SignPath Foundation**, which signs open-source projects for free. The publisher then shows as
*SignPath Foundation*, not your own name.

This is a one-time setup. After it, every tagged release is signed automatically by CI.

## What you need to do (the parts that need your account)

1. **Put this project on public GitHub.**
   - Create a new **public** repository.
   - Push this folder to it (see the commands your assistant gives you).
   - Turn on 2-factor authentication (MFA) on your GitHub account (SignPath requires it, on SignPath too).

2. **Apply to SignPath Foundation.**
   - Go to https://signpath.org/apply and submit this repository.
   - Approval is not guaranteed. Their terms (https://signpath.org/terms) ask for a project that is already
     released, actively maintained and has a verifiable reputation. A brand-new project may be refused.
   - Publish a first, unsigned release before applying (push the tag `v1.2`).

3. **After approval, in the SignPath portal:**
   - Note your **Organization ID**.
   - Create (or confirm) a project with slug **`shuddholipi`**, a signing policy slug
     **`release-signing`**, and an **Artifact Configuration** for a single PE file
     (`ShuddhoLipi.exe`). If you choose different slugs, change them in
     `.github/workflows/release.yml` to match.
   - Create a **CI user API token**.

4. **In the GitHub repository settings:**
   - Settings → Secrets and variables → Actions:
     - Add a **secret** named `SIGNPATH_API_TOKEN` = the SignPath API token.
     - Add a **variable** named `SIGNPATH_ORGANIZATION_ID` = your SignPath Organization ID.

5. **Release.**
   - Push a tag such as `v1.2` (or run the *Release* workflow from the Actions tab).
   - Approve the signing request in SignPath; every release needs this.
   - CI builds the exe, SignPath signs it, and a GitHub Release is created with the signed
     `ShuddhoLipi-1.2.zip` and `ShuddhoLipi-web.html`.

## What I (the assistant) can do for you

- Lay out the repository, license, build and the CI workflow — done in this folder.
- Help you push it, write the release notes, and adjust the workflow if your SignPath slugs differ.

## What I cannot do

- Create your GitHub or SignPath account, enable MFA, or hold any token for you.
- Obtain or use a certificate issued to anyone else. A trusted signature can only be produced by a
  certificate tied to a verified identity (yours, or SignPath Foundation's on your behalf).

## Important caveats

- A brand-new trusted signature still has **no SmartScreen reputation** at first, so Windows may show
  a warning for a while until the publisher builds reputation.
- If your office blocks unknown `.exe` files by **policy** (AppLocker, Smart App Control, managed
  antivirus), even a trusted signature may not be enough — that needs IT's approval. Confirm the real
  reason the exe does not run before relying on signing to fix it.
