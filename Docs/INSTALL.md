# Setup guide — A3 Cabin in the Woods

Ordered steps to get a computer ready for the project, on **macOS or Windows**. Do them **in order**: Git LFS must be installed **before** anyone commits a `.blend`, `.fbx`, image or audio file, otherwise those files go into Git as normal (huge) blobs.

Who does what:

- **Both of you:** steps 1–5 and 7.
- **Only one person (the repo owner, `edd-araujo`):** step 6 (create the Unity project). The other person waits for that commit, then does step 7.

On Windows, run the commands in **PowerShell** (or *Windows Terminal*). Open a **new** terminal after each install so the new commands are found.

---

## 1. Package manager

**macOS — Homebrew:**

```sh
brew --version
```

If the command is not found, install it from <https://brew.sh> and follow the instructions it prints at the end to add `brew` to your PATH.

**Windows — winget** (comes with Windows 10/11):

```powershell
winget --version
```

If it's missing, install **App Installer** from the Microsoft Store.

## 2. Git + Git LFS

**macOS:**

```sh
brew install git git-lfs
```

**Windows:**

```powershell
winget install --id Git.Git -e
winget install --id GitHub.GitLFS -e
git config --global core.longpaths true   # avoids errors with long Unity paths
```

**Both:**

```sh
git lfs install          # sets up the LFS hooks for your user, run once
git lfs version          # should print a version
git config --global user.name  "Your Name"
git config --global user.email "you@example.com"   # same email as your GitHub account
```

Line endings are handled by the repository's `.gitattributes`, so you don't need to change `core.autocrlf`.

## 3. GitHub CLI (to clone and work with issues)

**macOS:** `brew install gh`
**Windows:** `winget install --id GitHub.cli -e`

**Both:**

```sh
gh auth login            # choose GitHub.com → HTTPS → log in with the browser
gh auth status           # should say "Logged in to github.com"
```

## 4. Blender

**macOS:** `brew install --cask blender`
**Windows:** `winget install --id BlenderFoundation.Blender -e`

Check the version (on Windows, if `blender` isn't found, use *Help → About Blender* instead):

```sh
blender --version        # e.g. "Blender 5.3.0"
```

Open it once to confirm it starts. **Both of you must use the same major version** (check in *Help/Blender → About Blender*); a file saved in a newer version may not open correctly in an older one. The repo owner's computer has **Blender 5.3.0**.

**macOS troubleshooting:** if `brew install --cask blender` fails with `No such file or directory @ rb_file_s_rename - (...blender-...dmg.incomplete, ...)`, Homebrew's own `curl` is too old to trust the download server's SSL certificate (the download fails before it starts, so the error message is misleading). Update it and try again:

```sh
brew upgrade ca-certificates curl
brew install --cask blender
```

This also upgrades other packages that depend on `curl` (for example PHP), so check the list it prints.

**Cross-platform rule for `.blend` files:** never leave absolute paths like `/Users/...` or `C:\Users\...` in a file. If a `.blend` uses an image, run *File → External Data → Make Paths Relative* (or *Pack Resources*) before saving.

## 5. Unity Hub + Unity 6 LTS editor

**macOS:** `brew install --cask unity-hub`
**Windows:** `winget install --id Unity.UnityHub -e`

In Unity Hub:

1. **Sign in** with a Unity account (create a free one if needed) and activate a **Personal** license when it asks (*Preferences → Licenses → Add → Get a free personal license*).
2. Install the project's editor version: **Unity 6.3 LTS — `6000.3.28f1`**.
   - Easiest way: with Unity Hub installed, open this link in the browser: `unityhub://6000.3.28f1/8f082d2fe476` (or *Installs → Install Editor → Archive*, and search for `6000.3.28f1`).
   - **Everyone must install exactly this version.** Don't pick the version Hub marks as *Recommended*: it can be a newer non-LTS release (for example Unity 6.6), and a project saved in a newer editor can't go back to an older one.
3. In the modules list, add build support for **the other** operating system, so either of you can build for both:
   - On **macOS** → **Windows Build Support (Mono)**
   - On **Windows** → **Mac Build Support (Mono)**
   - **Documentation** (optional, offline docs).
4. Wait for the download and install to finish (several GB).

### Code editor for the C# scripts

**VS Code (recommended):**

- macOS: `brew install --cask visual-studio-code dotnet-sdk`
- Windows: `winget install --id Microsoft.VisualStudioCode -e` and `winget install --id Microsoft.DotNet.SDK.11 -e` (any .NET SDK 8 or newer works; if this ID isn't found, run `winget search Microsoft.DotNet.SDK` and install the highest number)

Then, on both:

```sh
code --install-extension visualstudiotoolsforunity.vstuc
```

In Unity (after step 6/7): *Settings/Preferences → External Tools → External Script Editor → Visual Studio Code*.

## 6. Create the Unity project (only the repo owner, only once)

Unity Hub won't create a project inside a folder that already has files, so create it somewhere temporary and move it into the repository:

1. In Unity Hub: **Projects → New project → Universal 3D** template (URP).
   - Project name: `tmp-unity`
   - Location: `~/Developer/UNIFACS`
   - Untick *Connect to Unity Cloud* / *Use Unity Version Control* (we use Git).
2. Wait for Unity to open, then **close Unity**.
3. Move the project into the repository and delete the temporary folder:

   ```sh
   cd ~/Developer/UNIFACS
   mv tmp-unity/Assets tmp-unity/Packages tmp-unity/ProjectSettings a3-realidade-virtual/
   rm -rf tmp-unity        # Library/, Logs/ etc. are regenerated automatically
   ```

4. In Unity Hub: **Projects → Add → Add project from disk** → select `~/Developer/UNIFACS/a3-realidade-virtual`. Open it.
5. Check these settings (most are already the defaults in Unity 6, just confirm):
   - *Edit → Project Settings → Editor → Asset Serialization → Mode:* **Force Text**
   - *Edit → Project Settings → Version Control → Mode:* **Visible Meta Files**
   - *Edit → Project Settings → Player → Other Settings → Scripting Backend:* **Mono** (lets you build Windows and macOS versions from either computer)
   - *Edit → Project Settings → Player → Other Settings → Active Input Handling:* **Input System Package (New)**
   - *Edit → Project Settings → Player → Product Name:* **Cabana na Floresta** (this is the name of the built `.exe` / `.app`)
6. Create the project folder `Assets/_Project/` with subfolders `Art/Models`, `Materials`, `Textures`, `Audio`, `Prefabs`, `Scenes`, `Scripts`.
   - In *Window → Package Management → Package Manager*, install **Test Framework** (used by the automated tests) and remove **Version Control** (we use Git).
   - Delete the template's sample files: `Assets/TutorialInfo/`, `Assets/Readme.asset` and `Assets/Scenes/`.
7. Close Unity, then commit and push:

   ```sh
   cd ~/Developer/UNIFACS/a3-realidade-virtual
   git status              # Library/, Temp/, Logs/, UserSettings/ must NOT appear
   git add Assets Packages ProjectSettings
   git commit -m "Create Unity 6 URP project"
   git push
   ```

## 7. Get the project on the other computer (teammate)

After step 6 is pushed. On Windows, keep the folder close to the drive root (e.g. `C:\Dev`) to stay under the 260-character path limit.

```sh
cd ~/Developer                 # Windows: cd C:\Dev
gh repo clone edd-araujo/a3-cabin-in-the-woods
cd a3-cabin-in-the-woods
git lfs pull
```

Then in Unity Hub: **Projects → Add → Add project from disk** → select the cloned folder. The first open takes a few minutes (Unity rebuilds `Library/`). If Hub says the editor version is missing, install the exact version it asks for (step 5).

---

## Building for both platforms

*File → Build Profiles* (Unity 6):

- **Windows:** platform *Windows*, architecture *Intel 64-bit*. Output: a folder with an `.exe`; copy the **whole folder**, not just the `.exe`.
- **macOS:** platform *macOS*, architecture *Intel 64-bit + Apple silicon*. Output: an `.app`.
  - The app isn't signed by Apple, so macOS may block it the first time. Right-click the app → **Open**, or run `xattr -dr com.apple.quarantine "Cabin.app"`.

Test each build **on a real computer of that system** (for Windows: a lab computer or a friend's PC) at least once before the presentation.

---

## Final checklist

- [ ] `git lfs version` prints a version
- [ ] `gh auth status` says you're logged in
- [ ] Blender opens, and both of you have the same major version
- [ ] Unity Hub shows **6000.3.28f1** on every computer, plus build support for the other OS
- [ ] The project opens in Unity without errors in the Console
- [ ] `git status` is clean after opening the project (no `Library/` or `Temp/` files listed)
