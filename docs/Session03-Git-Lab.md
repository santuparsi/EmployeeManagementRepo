# Session 3: Git lab

Use Git Bash on Windows or Terminal on macOS. Run commands from EmployeeManagement after extracting the ZIP. Commands are for an isolated training copy. The supplied .gitignore is a starting example; review before committing. Configure your actual name/email.

## 1. Initialize and stage
```bash
git --version
git init -b main
git config user.name "Training Developer"
git config user.email "developer@example.com"
git status
git add .gitignore .gitattributes
git status
git add .
git diff --cached --stat
git commit -m "Initial EmployeeManagement application"
git log --oneline
```
Expected: clean main branch with one commit; no bin/obj outputs tracked.

## 2. Fast-forward merge
```bash
git switch -c feature/employee-list-sorting
```
In src/EmployeeManagement.Api/Services/EmployeeStore.cs, replace:
`OrderBy(employee => employee.Id)`
with `OrderBy(employee => employee.Name).ThenBy(employee => employee.Id)`.
```bash
git diff
git add src/EmployeeManagement.Api/Services/EmployeeStore.cs
git commit -m "Sort employee list by name"
git switch main
git merge --ff-only feature/employee-list-sorting
git log --graph --oneline --all
```
Expected: main and the feature branch point to the same commit.

## 3. Three-way merge without conflict
```bash
git switch -c feature/employee-list-docs
echo "Employee list is sorted by name, then by ID." >> docs/AzureBoards.md
git add docs/AzureBoards.md
git commit -m "Document employee list ordering"
git switch main
echo "Local health-check endpoint: /health." >> README.md
git add README.md
git commit -m "Document local health verification"
git merge --no-edit feature/employee-list-docs
git log --graph --oneline --all
```
Expected: a new merge commit with two parents, because branches diverged.

## 4. Intentional conflict
```bash
git switch -c feature/api-message
```
Edit the Training:Message value in src/EmployeeManagement.Api/appsettings.json from "Employee Management API" to "Employee Registration API".
```bash
git add src/EmployeeManagement.Api/appsettings.json
git commit -m "Update registration API message"
git switch main
```
Edit the same value on main to "Employee Management Service".
```bash
git add src/EmployeeManagement.Api/appsettings.json
git commit -m "Update service message"
git merge feature/api-message
git status
```
Expected: conflict in appsettings.json. Open it and remove the conflict markers, choosing the agreed message "Employee Management and Registration API". Preserve valid JSON.
```bash
git add src/EmployeeManagement.Api/appsettings.json
git commit -m "Resolve API message merge conflict"
git log --graph --oneline --all
git status
dotnet test EmployeeManagement.sln
```
If you need to abandon an in-progress merge before committing, use git merge --abort (start merges with a clean working tree).

## 5. Remote commands without cloud accounts
An offline bare repo simulates a remote. Use a fresh sibling directory name; don't reuse a real remote or existing repo. Run from EmployeeManagement.
```bash
git init --bare --initial-branch=main ../EmployeeManagement-remote.git
git remote add origin ../EmployeeManagement-remote.git
git push -u origin main
git clone ../EmployeeManagement-remote.git ../EmployeeManagement-developer-b
cd ../EmployeeManagement-developer-b
git config user.name "Developer B"
git config user.email "developer-b@example.com"
echo "Verified by Developer B." >> README.md
git add README.md
git commit -m "Record local verification"
git push
cd ../EmployeeManagement
git fetch origin
git log --oneline main..origin/main
git merge --ff-only origin/main
git pull --ff-only
git status
```
Expected: fetch updates origin/main without changing the checked-out files; merge integrates it; final pull reports up-to-date. Session 4 will use a real hosted remote. Rename the practice remote before adding a hosted origin: git remote rename origin practice.

## Troubleshooting
- Not a git repository: cd into the extracted EmployeeManagement root.
- Identity unknown: set user.name and user.email.
- Cannot switch: commit or stash changes first.
- Non-fast-forward push: fetch, inspect, integrate; don't force-push on shared main.
- Conflict: git status, edit markers, git add, git commit.
- To leave git log pager, press q.
- Verify clean working tree before each exercise.

## Hands-on assignment
Create a feature branch to document an additional API validation scenario, commit, merge into main, inspect the graph and verify the API on a .NET 10 machine. Keep this repository for Session 4.
