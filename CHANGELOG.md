# Changelog

## 0.3.0

- Added the active sequence, position and clickable previous and next levels to the Level Definition Inspector header, including derived assets that use the standard Unity header.
- Added a stacked layout for narrow Inspectors and disabled navigation for missing neighbors and sequence boundaries.
- Kept navigation read-only. No asset migration or runtime changes are required.

## 0.2.0

- Added optional `LevelGroup` assets and a `Group` reference on `LevelDefinition`. Existing sequences keep their navigation order without any migration.
- Added `LevelSequence.GetGroups()` and `GetLevelsInGroup()` for building ordered chapter lists while preserving level order within each group.
- Added group highlights and a read-only group preview to the sequence Inspector.
- Added a filterable list of assigned levels and an editable accent color to the group Inspector. New groups receive a color automatically.

## 0.1.3

- Updated package and documentation links for the renamed AweDev Level Sequence repository.
- Added production inspector and build-validation screenshots to the README.
- Updated the tagged Git installation example to the current release.
- Removed nonexistent top-level sample and documentation `.meta` paths from the package file list.
- Updated editor and sample API usage for warning-free Unity 6 compatibility while preserving Unity 2022.3 behavior.

## 0.1.2

- Included Unity `.meta` files and package metadata in the published package file list.
- Updated the package version to match the `v0.1.2` release tag.

## 0.1.1

- Added an explicit package file list so Git installations include samples and documentation.
- Kept Unity package tilde folders such as `Samples~` and `Documentation~` trackable.

## 0.1.0

- Added initial runtime level sequence API.
- Added replaceable scene loading abstraction.
- Added editor validation and Build Settings reporting.
- Added package-safe reference image capture for Level Definitions.
- Added configurable capture folder, filename format, and resolution settings.
- Added Unity project name defaults, optional Product Name folder source, and scene name filename token for reference image capture.
- Improved Build Validation settings labels, tooltips, and build-sync prompt cancellation behavior.
- Added MIT license and package metadata polish.
