# Submission Checklist and GitHub Proof

Use this checklist before handing in the repository deliverable.

## Pre-Submission Checklist

- [ ] The GitHub repository is **public**.
- [ ] A fresh clone restores and runs with `dotnet run`.
- [ ] The app opens at `http://localhost:5000`.
- [ ] Organizations: create, read, update, and delete work.
- [ ] Venues: create, read, update, and delete work.
- [ ] Bookings: create, read, update, and delete work.
- [ ] Equipment Requests: create, read, update, and delete work.
- [ ] Search works on all four tables.
- [ ] Validation messages appear in the visible message area.
- [ ] Overlapping bookings are rejected.
- [ ] Deleting a parent with children shows a friendly message.
- [ ] `README.md` is complete and renders correctly on GitHub.
- [ ] Every feature branch was merged into `dev` through a Pull Request.
- [ ] `dev` was merged into `main` through the final Pull Request.
- [ ] Commit history is sequential and uses meaningful messages.
- [ ] `bin/`, `obj/`, and `*.db` files are not committed.
- [ ] The final demo works after deleting the local database and restarting.

## GitHub Proof Screenshots

Capture these for the documentation or submission appendix.

1. **Public repository page** - shows the repository name, description, `README`, and the Public badge.
2. **Branches page** - shows `main`, `dev`, and the feature branches used during development.
3. **Commit history** - GitHub's commits page or `git log --oneline --graph --all --decorate` showing the sequential history.
4. **Network graph** - shows the feature branches merging into `dev` and `dev` merging into `main`.
5. **Merged Pull Request list** - filter by `is:pr is:merged` and capture the list of Stage PRs.
6. **One merged feature PR** - shows the PR title, base branch, compare branch, commits, and the purple Merged badge.
7. **Final `dev` into `main` PR** - shows the release merge.
8. **README rendered on GitHub** - shows the title, architecture diagram, tech stack table, setup steps, and ER diagram.
9. **Collaborator settings** - optional, if the instructor requires proof of team access.

## Local Screenshots for the Demo

- Organization tab with the form and table.
- Venue tab after adding or editing a venue.
- Booking form with organization and venue dropdowns open.
- Overlapping-booking validation message.
- Equipment Request tab with a booking selected.
- Search results in at least one table.
- Friendly parent-delete error message.

## Final Git Verification

```powershell
git status
git branch -a
git log --oneline --graph --all --decorate
```

Expected result:

- Working tree clean.
- `main` and `dev` exist.
- The latest `main` commit is the final merge from `dev`.
- Feature commits appear in order with no single "final upload" commit.
