## v1.3.84-pre.2 (prerelease)

Changes since v1.3.84-pre.1:

- Bump Polyfill from 12.1.0 to 12.2.0 (dependabot[bot])
- Bump the ktsu group with 1 update (dependabot[bot])
- Pin ktsu SDKs to one version (github-actions[bot])

## v1.3.84-pre.1 (prerelease)

Changes since v1.3.83:

- Bump the ktsu group with 10 updates (dependabot[bot])

## v1.3.83 (patch)

Changes since v1.3.82:

- [patch] Name the PID file's temporary file by process ID (Claude)
- Test the shared host's legacy start-time check against a real process [patch] (Claude)
- Check a legacy PID's start time only under the dotnet host [patch] (Claude)

## v1.3.83-pre.2 (prerelease)

Changes since v1.3.83-pre.1:

- Bump Polyfill from 12.0.0 to 12.1.0 (dependabot[bot])

## v1.3.83-pre.1 (prerelease)

Changes since v1.3.82:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.82 (patch)

Changes since v1.3.81:

- [patch] Recognise a running instance after its executable is replaced on Linux (Claude)

## v1.3.81 (patch)

Changes since v1.3.80:

- Run the unusable-data-folder test on Linux only, where an in-process HOME moves ApplicationData (Claude)
- Point HOME at the blocked folder too, since macOS ignores XDG_CONFIG_HOME (Claude)
- [patch] Throw the documented exception when the app-data folder can't be created (Claude)
- Ignore a legacy PID file whose process started after the file was written [patch] (Claude)

## v1.3.80 (patch)

Changes since v1.3.79:

- ci: call the shared Update SDKs workflow instead of the inline script (#229) (matt-edmondson)

## v1.3.79 (patch)

Changes since v1.3.78:

- Pin System.Text.Json to 10.0.16 and enable transitive pinning (#228) (matt-edmondson)

## v1.3.79-pre.2 (prerelease)

Changes since v1.3.79-pre.1:

- Bump Polyfill from 11.4.5 to 12.0.0 (dependabot[bot])

## v1.3.79-pre.1 (prerelease)

Changes since v1.3.78:

- Bump the ktsu group with 10 updates (dependabot[bot])

## v1.3.78 (patch)

Changes since v1.3.77:

- Recognise a running instance after the wall clock is stepped on Linux [patch] (#216) (matt-edmondson)
- Treat an unreaped zombie instance as exited on Linux [patch] (#223) (matt-edmondson)
- Build the PID file path from BCL strings so trimmed and AOT apps launch [patch] (#224) (matt-edmondson)

## v1.3.78-pre.2 (prerelease)

Changes since v1.3.78-pre.1:

- Bump MSTest.Sdk from 4.5.2 to 4.5.3 (dependabot[bot])

## v1.3.78-pre.1 (prerelease)

Changes since v1.3.77:

- Bump the ktsu group with 12 updates (dependabot[bot])

## v1.3.77 (patch)

Changes since v1.3.76:

- Throw for a PID file that can't be read or written instead of reporting another instance [patch] (#209) (matt-edmondson)
- Serialize the PID file with a source-generated context so trimmed and AOT apps launch [patch] (#212) (matt-edmondson)
- Fall back to the name and start time when MainModule is null [patch] (#215) (matt-edmondson)
- Regenerate CompatibilitySuppressions.xml after the Polyfill 11.4.5 bump [patch] (#208) (matt-edmondson)

## v1.3.77-pre.6 (prerelease)

Changes since v1.3.77-pre.5:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.77-pre.5 (prerelease)

Changes since v1.3.77-pre.4:

- Bump MSTest.Sdk from 4.4.1 to 4.5.1 (dependabot[bot])
- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.77-pre.4 (prerelease)

Changes since v1.3.77-pre.3:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.77-pre.3 (prerelease)

Changes since v1.3.77-pre.2:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.77-pre.2 (prerelease)

Changes since v1.3.77-pre.1:

- Bump Polyfill from 11.4.1 to 11.4.3 (dependabot[bot])
- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.77-pre.1 (prerelease)

Changes since v1.3.76:

- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.3.76 (patch)

Changes since v1.3.75:

- Move CI onto the shared ci-shared.yml pipeline (Claude)

## v1.3.75 (patch)

Changes since v1.3.74:

- Bound the PID file replace loop, and resolve the test analyzer findings (Claude)
- Test the PID file write failing, and report it through TryWritePidFile (Claude)
- Unit-test the start-time comparison, including its fallbacks (Claude)
- Wait for the helper's main module before describing it in tests (Claude)
- Wait for the helper's main module before describing it in tests (Claude)
- Replace the PID file atomically and treat contention as another instance [patch] (Claude)
- Compare the stored StartTime before treating a PID as another instance [patch] (Claude)

## v1.3.74 (patch)

Changes since v1.3.73:

- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.3.73 (patch)

Changes since v1.3.72:

- Bump the ktsu group with 12 updates (dependabot[bot])

## v1.3.72 (patch)

Changes since v1.3.71:

- Bump the ktsu group with 10 updates (dependabot[bot])

## v1.3.71 (patch)

Changes since v1.3.70:

- Bump the ktsu group with 11 updates (dependabot[bot])

## v1.3.70 (patch)

Changes since v1.3.69:

- Bump Polyfill from 11.3.0 to 11.4.0 (dependabot[bot])
- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.69 (patch)

Changes since v1.3.68:

- Bump the ktsu group with 11 updates (dependabot[bot])

## v1.3.68 (patch)

Changes since v1.3.67:

- Bump MSTest.Sdk from 4.4.0 to 4.4.1 (dependabot[bot])
- Bump the ktsu group with 3 updates (dependabot[bot])
- Bump the ktsu group with 12 updates (dependabot[bot])

## v1.3.67 (patch)

Changes since v1.3.66:

- Gate Dependabot auto-merge on CI actually being green (Claude)

## v1.3.66 (patch)

Changes since v1.3.65:

- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.3.65 (patch)

Changes since v1.3.64:

- fix: tolerate truncated process names in the legacy PID check [patch] (Claude)
- style: use a using declaration for the legacy PID test process [patch] (Claude)
- fix: confirm process identity for legacy PID files [patch] (Claude)

## v1.3.64 (patch)

Changes since v1.3.63:

- ci: adopt the consolidated .NET workflow [patch] (Claude)

## v1.3.63 (patch)

Changes since v1.3.62:

- Bump Polyfill from 11.2.0 to 11.3.0 (dependabot[bot])
- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.62 (patch)

Changes since v1.3.61:

- Bump the ktsu group with 3 updates (dependabot[bot])
- Bump System.Text.Json from 10.0.11 to 10.0.12 (dependabot[bot])

## v1.3.61 (patch)

Changes since v1.3.60:

- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.3.60 (patch)

Changes since v1.3.59:

- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.3.59 (patch)

Changes since v1.3.58:

- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.3.58 (patch)

Changes since v1.3.57:

- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.3.57 (patch)

Changes since v1.3.56:

- Bump MSTest.Sdk from 4.3.3 to 4.4.0 (dependabot[bot])
- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.3.56 (patch)

Changes since v1.3.55:

- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.3.55 (patch)

Changes since v1.3.54:

- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.3.54 (patch)

No significant changes detected since v1.3.53.

## v1.3.53 (patch)

Changes since v1.3.52:

- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.3.52 (patch)

Changes since v1.3.51:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.51 (patch)

Changes since v1.3.50:

- ci: make the SonarQube quality gate opt in [patch] (matt-edmondson)
- ci: adopt the unified dotnet workflow [patch] (matt-edmondson)

## v1.3.50 (patch)

Changes since v1.3.49:

- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.3.49 (patch)

No significant changes detected since v1.3.48.

## v1.3.48 (patch)

Changes since v1.3.47:

- Bump the ktsu group with 10 updates (dependabot[bot])

## v1.3.47 (patch)

Changes since v1.3.46:

- Bump the ktsu group with 12 updates (dependabot[bot])

## v1.3.46 (patch)

Changes since v1.3.45:

- chore: store icon.png in LFS as .gitattributes declares (matt-edmondson)
- docs: scope build badge to the default branch (matt-edmondson)

## v1.3.45 (patch)

Changes since v1.3.44:

- Stop Update SDKs failing when there is nothing to update (matt-edmondson)

## v1.3.44 (patch)

Changes since v1.3.43:

- Fix KTSU0001/KTSU0007 package reference errors for ktsu.Sdk 2.26 analyzers (matt-edmondson)
- Sync .github\workflows\dotnet.yml (KtsuTools)
- Sync .editorconfig (KtsuTools)
- Sync global.json (KtsuTools)
- Sync .github\workflows\dotnet.yml (KtsuTools)

## v1.3.43 (patch)

Changes since v1.3.42:

- chore: update ktsu.Sdk to 2.21.1 [patch] (matt-edmondson)

## v1.3.42 (patch)

Changes since v1.3.41:

- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.3.41 (patch)

Changes since v1.3.40:

- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.3.40 (patch)

Changes since v1.3.39:

- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.3.39 (patch)

Changes since v1.3.38:

- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.3.38 (patch)

Changes since v1.3.37:

- Bump the ktsu group with 11 updates (dependabot[bot])

## v1.3.37 (patch)

Changes since v1.3.36:

- Bump Polyfill from 10.11.1 to 10.11.2 (dependabot[bot])
- Bump the ktsu group with 11 updates (dependabot[bot])

## v1.3.36 (patch)

Changes since v1.3.35:

- Bump Polyfill from 10.11.0 to 10.11.1 (dependabot[bot])
- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.3.35 (patch)

Changes since v1.3.34:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.3.34 (patch)

Changes since v1.3.33:

- chore: remove unused SourceLink package versions (matt-edmondson)
- chore: update package references and add semantics strings (matt-edmondson)

## v1.3.33 (patch)

Changes since v1.3.32:

- Remove stale files (matt-edmondson)

## v1.3.32 (patch)

Changes since v1.3.31:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.31 (patch)

Changes since v1.3.30:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.30 (patch)

Changes since v1.3.29:

- Bump Polyfill from 10.8.0 to 10.8.1 (dependabot[bot])
- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.3.29 (patch)

Changes since v1.3.28:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.28 (patch)

Changes since v1.3.27:

- Bump the ktsu group with 2 updates (dependabot[bot])
- Bump Polyfill from 10.7.0 to 10.7.1 (dependabot[bot])

## v1.3.27 (patch)

Changes since v1.3.26:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.26 (patch)

Changes since v1.3.25:

- Bump Polyfill from 10.6.0 to 10.7.0 (dependabot[bot])

## v1.3.25 (patch)

Changes since v1.3.24:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.24 (patch)

Changes since v1.3.23:

- Bump Polyfill from 10.5.1 to 10.6.0 (dependabot[bot])
- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.23 (patch)

Changes since v1.3.22:

- Bump MSTest.Sdk from 4.2.2 to 4.2.3 (dependabot[bot])

## v1.3.22 (patch)

Changes since v1.3.21:

- Bump the microsoft group with 2 updates (dependabot[bot])

## v1.3.21 (patch)

Changes since v1.3.20:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.20 (patch)

Changes since v1.3.19:

- Bump Polyfill from 10.4.0 to 10.5.1 (dependabot[bot])

## v1.3.19 (patch)

Changes since v1.3.18:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.18 (patch)

Changes since v1.3.17:

- Bump Polyfill from 10.3.0 to 10.4.0 (dependabot[bot])

## v1.3.17 (patch)

Changes since v1.3.16:

- Bump MSTest.Sdk from 4.2.1 to 4.2.2 (dependabot[bot])
- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.16 (patch)

Changes since v1.3.15:

- Bump the microsoft group with 2 updates (dependabot[bot])

## v1.3.15 (patch)

Changes since v1.3.14:

- Bump the microsoft group with 2 updates (dependabot[bot])

## v1.3.14 (patch)

Changes since v1.3.13:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.13 (patch)

Changes since v1.3.12:

- Bump Polyfill from 10.1.1 to 10.3.0 (dependabot[bot])
- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.12 (patch)

Changes since v1.3.11:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.11 (patch)

Changes since v1.3.10:

- Bump Polyfill from 10.0.0 to 10.1.1 (dependabot[bot])

## v1.3.10 (patch)

Changes since v1.3.9:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.9 (patch)

Changes since v1.3.8:

- Bump MSTest.Sdk from 4.1.0 to 4.2.1 (dependabot[bot])
- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.8 (patch)

Changes since v1.3.7:

- Bump Polyfill from 9.24.0 to 10.0.0 (dependabot[bot])
- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.7 (patch)

Changes since v1.3.6:

- Bump Polyfill from 9.23.0 to 9.24.0 (dependabot[bot])

## v1.3.6 (patch)

Changes since v1.3.5:

- Bump Polyfill from 9.22.0 to 9.23.0 (dependabot[bot])
- Bump Polyfill from 9.18.0 to 9.22.0 (dependabot[bot])
- Bump the microsoft group with 2 updates (dependabot[bot])
- Bump the microsoft group with 2 updates (dependabot[bot])
- Bump Polyfill from 9.17.0 to 9.18.0 (dependabot[bot])
- Bump Polyfill from 9.16.0 to 9.17.0 (dependabot[bot])
- Bump Polyfill from 9.14.0 to 9.16.0 (dependabot[bot])
- Bump the ktsu group with 1 update (dependabot[bot])
- Bump Polyfill from 9.13.0 to 9.14.0 (dependabot[bot])
- Bump the ktsu group with 2 updates (dependabot[bot])
- Bump Polyfill from 9.12.0 to 9.13.0 (dependabot[bot])
- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.5 (patch)

Changes since v1.3.4:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.4 (patch)

Changes since v1.3.3:

- Bump Polyfill from 9.11.0 to 9.12.0 (dependabot[bot])
- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.3 (patch)

Changes since v1.3.2:

- Bump Polyfill from 9.10.0 to 9.11.0 (dependabot[bot])
- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.2 (patch)

Changes since v1.3.1:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.1 (patch)

Changes since v1.3.0:

- Bump Polyfill from 9.9.0 to 9.10.0 (dependabot[bot])

## v1.3.0 (minor)

Changes since v1.2.0:

- Refactor IsAlreadyRunning method for improved clarity and efficiency; add legacy PID handling and enhance process checks (matt-edmondson)
- Add project configuration and documentation updates (matt-edmondson)
- Remove outdated Copilot documentation and add CLAUDE.md for project guidance (matt-edmondson)
- Sync .github\workflows\dotnet.yml (KtsuTools)
- Remove legacy build scripts (matt-edmondson)
- Remove .github\workflows\project.yml (matt-edmondson)
- migrate to dotnet 10 (matt-edmondson)
- Remove unnecessary PackageReference for Polyfill from SingleAppInstance project (matt-edmondson)
- Remove unnecessary PackageReference for Microsoft.Testing.Extensions.CodeCoverage (matt-edmondson)
- [patch] Fix TargetFrameworks property in test project (matt-edmondson)
- Remove redundant package references from test project (matt-edmondson)
- Add Directory.Packages.props and global.json for centralized package version management; update GitHub Actions workflows for improved CI/CD processes and SDK updates; introduce CompatibilitySuppressions.xml for compatibility diagnostics; refactor SingleAppInstance project files for .NET 9 compatibility; enhance PSBuild.psm1 with optional parameters for NuGet and Ktsu package keys. (matt-edmondson)
- Update .editorconfig, .gitignore, .runsettings, and PSBuild.psm1 for improved configurations and coverage settings (matt-edmondson)
- Update ktsu.AppDataStorage package version to 1.15.5 (matt-edmondson)
- Remove Directory.Build.props, Directory.Build.targets, and several PowerShell scripts for metadata and version management. Update SingleAppInstance and its tests to use 'var' for variable declarations and add copyright information. (matt-edmondson)
- Remove .markdownlint.json configuration file, update DESCRIPTION.md for clarity, and change project SDK references in .csproj files to ktsu.Sdk.Lib and ktsu.Sdk.Test version 1.8.0. (matt-edmondson)
- Update README to match standard template format (matt-edmondson)
- Update test command to run in a single process (matt-edmondson)
- Refactor SingleAppInstanceTests for better isolation (matt-edmondson)
- Clarify command line usage by providing an example for non-interactive mode with `git` commands (matt-edmondson)
- Add guidelines for using command line in non-interactive mode and directory context (matt-edmondson)
- Refine workflow guidelines for clarity on specialized tool usage and documentation checks (matt-edmondson)
- Update language-specific guidelines to clarify tool usage and fallback options (matt-edmondson)
- Update language-specific guidelines to clarify test execution commands and improve resource management (matt-edmondson)
- Set max cpus for tests to 1 (matt-edmondson)
- Refactor SingleAppInstanceTests to simplify file deletion logic and remove unnecessary try-finally blocks, ensuring clearer test flow and improved readability. (matt-edmondson)
- Comment out MaxCpuCount setting in .runsettings to disable process-level parallelization (matt-edmondson)
- Enhance SingleAppInstanceTests by adding assertions to verify PID file handling and initial state checks (matt-edmondson)
- Organize and enhance Copilot documentation with detailed guidelines on memory usage, coding standards, and project management practices. (matt-edmondson)
- Add SingleAppInstance.Test project to solution and configure build settings (matt-edmondson)
- Refactor SingleAppInstanceTests to improve clarity and structure of test methods, ensuring accurate PID file handling and process information validation. (matt-edmondson)
- Enhance memory.jsonl to include additional details for SingleAppInstance tests and project structure (matt-edmondson)
- Update Copilot instructions for .NET project build and testing guidelines (matt-edmondson)
- Refine README.md to enhance feature descriptions and clarify technical implementation details for SingleAppInstance (matt-edmondson)
- Enhance memory.jsonl to include advanced process detection and compatibility details for SingleAppInstance class (matt-edmondson)
- Refine README.md for clarity and usage instructions of SingleAppInstance (matt-edmondson)
- Add tests for SingleAppInstance behavior with no other instance running and custom launch logic (matt-edmondson)
- Enhance SingleAppInstance to store and verify process information in JSON format (matt-edmondson)
- Add memory.jsonl file with project and class details (matt-edmondson)
- Add workflow and process guidelines to Copilot instructions (matt-edmondson)
- Add comprehensive Copilot instructions and memory management guidelines (matt-edmondson)
- Add markdownlint configuration file for linting rules (matt-edmondson)
- Update packages (matt-edmondson)

## v1.2.17 (patch)

Changes since v1.2.16:

- Bump the microsoft group with 2 updates (dependabot[bot])
- Bump the ktsu group with 1 update (dependabot[bot])

## v1.2.16 (patch)

Changes since v1.2.15:

- Bump Polyfill from 9.8.1 to 9.9.0 (dependabot[bot])
- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.2.15 (patch)

Changes since v1.2.14:

- Remove outdated Copilot documentation and add CLAUDE.md for project guidance (matt-edmondson)
- Sync .github\workflows\dotnet.yml (KtsuTools)

## v1.2.15-pre.1 (prerelease)

Changes since v1.2.14:

- Sync .github\workflows\dotnet.yml (KtsuTools)

## v1.2.14 (patch)

Changes since v1.2.13:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.2.14-pre.1 (prerelease)

Changes since v1.2.13:

- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.2.13 (patch)

Changes since v1.2.12:

- Remove legacy build scripts (matt-edmondson)

## v1.2.12 (patch)

Changes since v1.2.11:

- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync global.json (ktsu[bot])
- Bump the ktsu group with 1 update (dependabot[bot])
- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])
- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Bump the microsoft group with 2 updates (dependabot[bot])
- Bump MSTest.Sdk from 4.0.2 to 4.1.0 (dependabot[bot])
- Bump Polyfill from 9.8.0 to 9.8.1 (dependabot[bot])
- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync global.json (ktsu[bot])
- Bump Polyfill from 9.7.7 to 9.8.0 (dependabot[bot])
- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync global.json (ktsu[bot])
- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync global.json (ktsu[bot])
- Sync COPYRIGHT.md (ktsu[bot])
- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])
- Sync global.json (ktsu[bot])
- Sync COPYRIGHT.md (ktsu[bot])
- Bump the ktsu group with 5 updates (dependabot[bot])

## v1.2.12-pre.12 (prerelease)

Changes since v1.2.12-pre.11:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.2.12-pre.11 (prerelease)

Changes since v1.2.12-pre.10:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])

## v1.2.12-pre.10 (prerelease)

Changes since v1.2.12-pre.9:

- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Bump the microsoft group with 2 updates (dependabot[bot])

## v1.2.12-pre.9 (prerelease)

Changes since v1.2.12-pre.8:

- Bump MSTest.Sdk from 4.0.2 to 4.1.0 (dependabot[bot])

## v1.2.12-pre.8 (prerelease)

Changes since v1.2.12-pre.7:

- Bump Polyfill from 9.8.0 to 9.8.1 (dependabot[bot])

## v1.2.12-pre.7 (prerelease)

Changes since v1.2.12-pre.6:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.2.12-pre.6 (prerelease)

Changes since v1.2.12-pre.5:

- Bump Polyfill from 9.7.7 to 9.8.0 (dependabot[bot])

## v1.2.12-pre.5 (prerelease)

Changes since v1.2.12-pre.4:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.2.12-pre.4 (prerelease)

Changes since v1.2.12-pre.3:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync global.json (ktsu[bot])
- Sync COPYRIGHT.md (ktsu[bot])

## v1.2.12-pre.3 (prerelease)

Changes since v1.2.12-pre.2:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])

## v1.2.12-pre.2 (prerelease)

Changes since v1.2.12-pre.1:

- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])
- Sync global.json (ktsu[bot])
- Sync COPYRIGHT.md (ktsu[bot])

## v1.2.12-pre.1 (prerelease)

Changes since v1.2.11:

- Bump the ktsu group with 5 updates (dependabot[bot])

## v1.2.11 (patch)

Changes since v1.2.10:

- Remove .github\workflows\project.yml (matt-edmondson)

## v1.2.11-pre.2 (prerelease)

Changes since v1.2.11-pre.1:

- Bump Polyfill from 9.7.6 to 9.7.7 (dependabot[bot])

## v1.2.11-pre.1 (prerelease)

Changes since v1.2.10:

- Bump the ktsu group with 5 updates (dependabot[bot])

## v1.2.10 (patch)

Changes since v1.2.9:

- migrate to dotnet 10 (matt-edmondson)

## v1.2.9 (patch)

Changes since v1.2.8:

- Remove unnecessary PackageReference for Polyfill from SingleAppInstance project (matt-edmondson)

## v1.2.8 (patch)

Changes since v1.2.7:

- Remove unnecessary PackageReference for Microsoft.Testing.Extensions.CodeCoverage (matt-edmondson)

## v1.2.8-pre.1 (prerelease)

Changes since v1.2.7:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.2.7 (patch)

Changes since v1.2.6:

- [patch] Fix TargetFrameworks property in test project (matt-edmondson)
- Remove redundant package references from test project (matt-edmondson)

## v1.2.7-pre.4 (prerelease)

Changes since v1.2.7-pre.3:

- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])

## v1.2.7-pre.3 (prerelease)

Changes since v1.2.7-pre.2:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.2.7-pre.2 (prerelease)

Changes since v1.2.7-pre.1:

- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.2.7-pre.1 (prerelease)

Changes since v1.2.6:

- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .gitattributes (ktsu[bot])
- Sync .runsettings (ktsu[bot])

## v1.2.6 (patch)

Changes since v1.2.5:

- Add Directory.Packages.props and global.json for centralized package version management; update GitHub Actions workflows for improved CI/CD processes and SDK updates; introduce CompatibilitySuppressions.xml for compatibility diagnostics; refactor SingleAppInstance project files for .NET 9 compatibility; enhance PSBuild.psm1 with optional parameters for NuGet and Ktsu package keys. (matt-edmondson)
- Update .editorconfig, .gitignore, .runsettings, and PSBuild.psm1 for improved configurations and coverage settings (matt-edmondson)
- Update ktsu.AppDataStorage package version to 1.15.5 (matt-edmondson)

## v1.2.6-pre.18 (prerelease)

Changes since v1.2.6-pre.17:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync .editorconfig (ktsu[bot])
- Sync .gitattributes (ktsu[bot])
- Sync .gitignore (ktsu[bot])
- Sync .mailmap (ktsu[bot])
- Sync .runsettings (ktsu[bot])

## v1.2.6-pre.17 (prerelease)

Changes since v1.2.6-pre.16:

- Update ktsu.AppDataStorage to 1.15.4 (dependabot[bot])

## v1.2.6-pre.16 (prerelease)

Changes since v1.2.6-pre.15:

- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync .editorconfig (ktsu[bot])
- Sync .gitattributes (ktsu[bot])
- Sync .gitignore (ktsu[bot])
- Sync .mailmap (ktsu[bot])
- Sync .runsettings (ktsu[bot])

## v1.2.6-pre.15 (prerelease)

No significant changes detected since v1.2.6-pre.14.

## v1.2.6-pre.14 (prerelease)

No significant changes detected since v1.2.6-pre.13.

## v1.2.6-pre.13 (prerelease)

No significant changes detected since v1.2.6-pre.12.

## v1.2.6-pre.12 (prerelease)

No significant changes detected since v1.2.6-pre.11.

## v1.2.6-pre.11 (prerelease)

No significant changes detected since v1.2.6-pre.10.

## v1.2.6-pre.10 (prerelease)

No significant changes detected since v1.2.6-pre.9.

## v1.2.6-pre.9 (prerelease)

No significant changes detected since v1.2.6-pre.8.

## v1.2.6-pre.8 (prerelease)

No significant changes detected since v1.2.6-pre.7.

## v1.2.6-pre.7 (prerelease)

No significant changes detected since v1.2.6-pre.6.

## v1.2.6-pre.6 (prerelease)

No significant changes detected since v1.2.6-pre.5.

## v1.2.6-pre.5 (prerelease)

No significant changes detected since v1.2.6-pre.4.

## v1.2.6-pre.4 (prerelease)

No significant changes detected since v1.2.6-pre.3.

## v1.2.6-pre.3 (prerelease)

No significant changes detected since v1.2.6-pre.2.

## v1.2.6-pre.2 (prerelease)

No significant changes detected since v1.2.6-pre.1.

## v1.2.6-pre.1 (prerelease)

Changes since v1.2.5:

- Sync scripts\PSBuild.psm1 (ktsu[bot])

## v1.2.5 (patch)

Changes since v1.2.4:

- Remove Directory.Build.props, Directory.Build.targets, and several PowerShell scripts for metadata and version management. Update SingleAppInstance and its tests to use 'var' for variable declarations and add copyright information. (matt-edmondson)
- Remove .markdownlint.json configuration file, update DESCRIPTION.md for clarity, and change project SDK references in .csproj files to ktsu.Sdk.Lib and ktsu.Sdk.Test version 1.8.0. (matt-edmondson)

## v1.2.5-pre.3 (prerelease)

Changes since v1.2.5-pre.2:

- Bump ktsu.AppDataStorage from 1.11.0 to 1.15.0 in the ktsu group (dependabot[bot])

## v1.2.5-pre.2 (prerelease)

Changes since v1.2.5-pre.1:

- Bump ktsu.AppDataStorage from 1.7.2 to 1.11.0 in the ktsu group (dependabot[bot])

## v1.2.5-pre.1 (prerelease)

Changes since v1.2.4:

- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .editorconfig (ktsu[bot])

## v1.2.4 (patch)

Changes since v1.2.3:

- Update README to match standard template format (matt-edmondson)

## v1.2.3 (patch)

Changes since v1.2.2:

- Update test command to run in a single process (matt-edmondson)
- Refactor SingleAppInstanceTests for better isolation (matt-edmondson)
- Clarify command line usage by providing an example for non-interactive mode with `git` commands (matt-edmondson)
- Add guidelines for using command line in non-interactive mode and directory context (matt-edmondson)
- Refine workflow guidelines for clarity on specialized tool usage and documentation checks (matt-edmondson)
- Update language-specific guidelines to clarify tool usage and fallback options (matt-edmondson)
- Update language-specific guidelines to clarify test execution commands and improve resource management (matt-edmondson)
- Set max cpus for tests to 1 (matt-edmondson)
- Refactor SingleAppInstanceTests to simplify file deletion logic and remove unnecessary try-finally blocks, ensuring clearer test flow and improved readability. (matt-edmondson)
- Comment out MaxCpuCount setting in .runsettings to disable process-level parallelization (matt-edmondson)
- Enhance SingleAppInstanceTests by adding assertions to verify PID file handling and initial state checks (matt-edmondson)
- Organize and enhance Copilot documentation with detailed guidelines on memory usage, coding standards, and project management practices. (matt-edmondson)
- Add SingleAppInstance.Test project to solution and configure build settings (matt-edmondson)
- Refactor SingleAppInstanceTests to improve clarity and structure of test methods, ensuring accurate PID file handling and process information validation. (matt-edmondson)
- Enhance memory.jsonl to include additional details for SingleAppInstance tests and project structure (matt-edmondson)
- Update Copilot instructions for .NET project build and testing guidelines (matt-edmondson)
- Refine README.md to enhance feature descriptions and clarify technical implementation details for SingleAppInstance (matt-edmondson)
- Enhance memory.jsonl to include advanced process detection and compatibility details for SingleAppInstance class (matt-edmondson)
- Refine README.md for clarity and usage instructions of SingleAppInstance (matt-edmondson)
- Add tests for SingleAppInstance behavior with no other instance running and custom launch logic (matt-edmondson)
- Enhance SingleAppInstance to store and verify process information in JSON format (matt-edmondson)
- Add memory.jsonl file with project and class details (matt-edmondson)
- Add workflow and process guidelines to Copilot instructions (matt-edmondson)

## v1.2.2 (patch)

Changes since v1.2.1:

- Add comprehensive Copilot instructions and memory management guidelines (matt-edmondson)
- Add markdownlint configuration file for linting rules (matt-edmondson)

## v1.2.2-pre.3 (prerelease)

Changes since v1.2.2-pre.2:

- Bump ktsu.AppDataStorage from 1.7.1 to 1.7.2 in the ktsu group (dependabot[bot])

## v1.2.2-pre.2 (prerelease)

Changes since v1.2.2-pre.1:

- Sync .editorconfig (ktsu[bot])

## v1.2.2-pre.1 (prerelease)

Changes since v1.2.1:

- Bump ktsu.AppDataStorage from 1.7.0 to 1.7.1 in the ktsu group (dependabot[bot])

## v1.2.1 (patch)

Changes since v1.2.0:

- Update packages (matt-edmondson)

## v1.2.0 (minor)

Changes since v1.1.0:

- Add LICENSE template (matt-edmondson)

## v1.1.1-pre.2 (prerelease)

Changes since v1.1.1-pre.1:

- Sync scripts\make-version.ps1 (ktsu[bot])
- Sync scripts\make-changelog.ps1 (ktsu[bot])

## v1.1.1-pre.1 (prerelease)

Changes since v1.1.0:

- Sync scripts\make-version.ps1 (ktsu[bot])
- Sync scripts\make-changelog.ps1 (ktsu[bot])
- Sync .editorconfig (ktsu[bot])
- Sync .gitignore (ktsu[bot])
- Sync Directory.Build.targets (ktsu[bot])

## v1.1.0 (minor)

Changes since v1.0.0-pre.19:

- Apply new editorconfig (matt-edmondson)

## v1.0.0-pre.19 (prerelease)

Changes since v1.0.0-pre.18:

- Bump ktsu.AppDataStorage from 1.4.7 to 1.5.0 in the ktsu group (dependabot[bot])

## v1.0.0-pre.18 (prerelease)

Changes since v1.0.0-pre.17:

- Sync scripts\make-version.ps1 (ktsu[bot])
- Sync scripts\make-changelog.ps1 (ktsu[bot])

## v1.0.0-pre.17 (prerelease)

Changes since v1.0.0-pre.16:

- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.0.0-pre.16 (prerelease)

Changes since v1.0.0-pre.15:

- Sync scripts\make-version.ps1 (ktsu[bot])
- Sync scripts\make-changelog.ps1 (ktsu[bot])

## v1.0.0-pre.15 (prerelease)

Changes since v1.0.0-pre.14:

- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.0.0-pre.14 (prerelease)

Changes since v1.0.0-pre.13:

- Revert unintended changes (Damon3000s)
- Review Feedback (Damon3000s)
- Create the directory the Pid will be stored in (Damon3000s)

## v1.0.0-pre.13 (prerelease)

Changes since v1.0.0-pre.12:

- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.0.0-pre.12 (prerelease)

No significant changes detected since v1.0.0-pre.11.

## v1.0.0-pre.11 (prerelease)

No significant changes detected since v1.0.0-pre.10.

## v1.0.0-pre.10 (prerelease)

Changes since v1.0.0-pre.9:

- Catch DirectoryNotFoundException (Damon3000s)

## v1.0.0-pre.9 (prerelease)

Changes since v1.0.0-pre.8:

- Bump MSTest from 3.7.2 to 3.7.3 (dependabot[bot])

## v1.0.0-pre.8 (prerelease)

No significant changes detected since v1.0.0-pre.7.

## v1.0.0-pre.7 (prerelease)

No significant changes detected since v1.0.0-pre.6.

## v1.0.0-pre.6 (prerelease)

Changes since v1.0.0-pre.5:

- Bump MSTest from 3.7.1 to 3.7.2 (dependabot[bot])

## v1.0.0-pre.5 (prerelease)

Changes since v1.0.0-pre.4:

- Bump coverlet.collector from 6.0.3 to 6.0.4 (dependabot[bot])

## v1.0.0-pre.4 (prerelease)

No significant changes detected since v1.0.0-pre.3.

## v1.0.0-pre.3 (prerelease)

No significant changes detected since v1.0.0-pre.2.

## v1.0.0-pre.2 (prerelease)

Changes since v1.0.0-pre.1:

- Remove ktsu.ScopedAction package from project (matt-edmondson)

## v1.0.0-pre.1 (prerelease)

No significant changes detected since v0.0.1-pre.1.

## v0.0.1-pre.1 (prerelease)

- Remove ktsu.ScopedAction package from project (matt-edmondson)
- Initial commit (matt-edmondson)

