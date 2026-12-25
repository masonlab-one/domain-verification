# Changelog

All notable changes to this project are recorded here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow
[Semantic Versioning](https://semver.org/spec/v2.0.0.html). From 1.0.0 on, a breaking change to the public API (tracked
in `PublicAPI.*.txt`) needs a new major version.

## [Unreleased]

## [0.1.1] - 2026-12-25

### Fixed
- Tokens are compared as UTF-8, not ASCII. ASCII turned every non-ASCII character into `?`, so two different
  non-ASCII tokens of the same length matched. Tokens from `CreateChallenge` were never affected.

## [0.1.0] - 2026-12-24

### Added

- First release of `MasonLab.DomainVerification`, targeting .NET 10 and 11.
