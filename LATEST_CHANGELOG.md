## v1.3.81 (patch)

Changes since v1.3.80:

- Run the unusable-data-folder test on Linux only, where an in-process HOME moves ApplicationData (Claude)
- Point HOME at the blocked folder too, since macOS ignores XDG_CONFIG_HOME (Claude)
- [patch] Throw the documented exception when the app-data folder can't be created (Claude)
- Ignore a legacy PID file whose process started after the file was written [patch] (Claude)

