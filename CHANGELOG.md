# Changelog

Notable changes to the Care Coordinator Automation Platform are recorded here. This file is maintained in the repository and is separate from GitHub Releases; releases can link to entries here when the project adopts versioned releases.

## 1.5.0 - 2026-12-22

### Added

- Patient reminders with patient-level management and dashboard visibility.
- Patient order-management entries and related care-management operations.
- Dashboard task and work-area presentation updates.

### Changed

- Improved reminder-panel loading so the panel appears while reminder data is being fetched.
- Employee number allocation now advances past the highest stored `EMP-` value, supporting imported users and leaving lower gaps unused without a manual sequence reset.
- Refreshed dashboard styling.

### Documentation

- Updated the README with version 1.5 features, migration behavior, and employee sequence handling.
