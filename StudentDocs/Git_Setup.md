# Setting up your team's Git repo

The project is ready for Git: it already has a `.gitignore` (Unity and FMOD) and a `.gitattributes`
(Git LFS for the large lighting file). You don't need to add or change either.

**You'll need:** [GitHub Desktop](https://desktop.github.com/) (it includes Git LFS), Unity **6000.3.25f1**,
and FMOD Studio **2.03.x** (2.03.15 recommended).

---

## One person: create the repo

1. Unzip the project somewhere that **isn't** a synced folder (avoid OneDrive / Dropbox / iCloud).
2. Open it in Unity once, then close Unity.
3. GitHub Desktop → **File → Add Local Repository** → choose the project folder.
   It will say it isn't a Git repository → click **create a repository**.
   - Leave **Git ignore** set to **None** and **License** to **None** (the project already has its `.gitignore`).
   - When GitHub Desktop asks to **initialize Git LFS**, click **Initialize Git LFS**.
4. Commit everything ("Initial commit").
5. **Publish repository** → keep **Private** ticked.
   The first upload is about 1.6 GB, so give it time.
6. On GitHub: **Settings → Collaborators** → invite your teammates.

## Everyone else: get the project

1. Accept the invite, then GitHub Desktop → **File → Clone Repository** → pick the team repo.
   Clone it somewhere that isn't a synced folder. When asked to **initialize Git LFS**, click **Initialize Git LFS**.
2. Open **`3DGameKitFMOD/3DGameKitFMOD.fspro`** in FMOD Studio → **File → Build**.
   (Built banks aren't stored in Git — see below.)
3. Open the project in Unity. The first open takes a while.

---

## Working day to day

- **Pull before you start**, commit small and often, push when something works.
- **After every pull, Build in FMOD Studio.** Built banks (`3DGameKitFMOD/Build/`) aren't in Git, so everyone
  builds their own. That way two people building never conflict.
- **Split the work so you don't edit the same file at the same time.** Unity scenes can't be merged well:
  agree who is editing **Level1** (ambience emitters, music zones…) at any one time. Before committing, check the
  changed-files list — if Level1 is there and you didn't mean to change it, right-click it → **Discard changes**.
- FMOD events are separate files, so working on **different events** at the same time is fine.

## If something goes wrong

- **Level1 looks dark or flat after cloning** → Git LFS didn't download the lighting. In GitHub Desktop use
  **Repository → Pull**; with command-line Git run `git lfs install` then `git lfs pull`.
- **FMOD "bank not found" / no FMOD sound** → open the FMOD project and **Build**, then in Unity **FMOD → Refresh Banks**.
- **Files show as changed but you didn't change them** → common with FMOD: `FMODStudioSettings.asset` re-sorts its
  platform list (it saves in a different order on Mac and Windows), and FMOD Studio re-saves an event's file when you
  open or audition it. Nothing really changed — **Discard** them, or commit them; both are fine.
- **The first push fails or times out** → retry on a faster connection. It's a one-time large upload.
- **A merge conflict on Level1** → keep one person's version ("use mine" / "use theirs") and have the other redo
  their change.
- **Command-line Git instead of GitHub Desktop** → install [Git LFS](https://git-lfs.com/) and run
  `git lfs install` once before `git init` / `git clone`.
