# Running Redfish

The solution builds one executable, `Redfish.exe`, plus its SMBLibrary dependencies.
Both foreground hosting and the Windows service use `%ProgramData%\Redfish\Settings.xml`.
The file is initialized with empty settings when missing. Files beside the executable are left untouched;
settings from older versions are not migrated.

New settings directories grant Modify access to the user creating them and Full Control to
LocalSystem and Windows administrators, with those permissions inherited by the settings file.
Service installation initializes settings before starting the service, so the installer user can
also edit settings from the UI without elevation. Existing directory permissions are preserved.
If a different Windows user will manage Redfish, or the service runs under a custom account,
an administrator must explicitly grant that account access to this directory.

| Command | Behavior |
| --- | --- |
| `Redfish.exe` | Opens the WPF interface. |
| `Redfish.exe --service` | Runs under the Windows Service Control Manager without creating the WPF application. |
| `Redfish.exe --install-service` | Registers or updates `RedfishService` and its inbound TCP firewall rule. Requires administrator rights. |
| `Redfish.exe --uninstall-service` | Stops and removes `RedfishService` and removes its firewall rule. Requires administrator rights. |
| `Redfish.exe --start-service` | Starts the registered service and waits for it to run. Requires service-control permissions. |
| `Redfish.exe --stop-service` | Stops the registered service, waiting for completion; succeeds if it is absent. Requires service-control permissions. |

Append `--quiet` to service-management commands to suppress dialogs. Failures are written to
standard error and return exit code 1; invalid arguments return exit code 2. The Inno Setup
installer captures this output in its log. See `installer/README.md` for packaging instructions.

The **Run as Service** checkbox launches the registration operation with a UAC elevation prompt,
waits for it to finish, and saves the setting after success. Checking installs the service;
unchecking stops and uninstalls it. Starting and stopping from the main window still require running
the main window as administrator.

The **Enable logging** checkbox controls whether server activity is written to the `Logs` folder
next to `Redfish.exe` (one file per day, `yyyy-mm-dd.log`). The choice is stored in `Settings.xml`
as `<Logging Enabled="true" />` or `Enabled="false"` under `Settings`. Clearing the checkbox
stops all log writing, including the per-operation disk sync, which is the cheapest way to avoid log
growth on a busy share. For the standalone application the change takes effect immediately; a running
Windows service picks up the saved setting on its next start.

Shares are published under their alias: the `Name` attribute of each `<Shared>` node in
`Settings.xml`. The main window lists the alias above the folder path. Double-click a row, or select
it and press **Alias**, to rename it without moving the folder. Aliases must be unique (compared
case-insensitively), no longer than 80 characters, cannot end with a dot or a space, and cannot contain
`\ / : * ? " < > |`. Adding a folder whose name is already in use gets a numbered alias such as
`Photos (2)`. A renamed alias takes effect when the server is restarted.

The address picked in the main window is remembered per user: it is stored in the user's own
settings file, not in `Settings.xml`, and the window falls back to **Any address** when that
address is no longer present on the machine.

The server negotiates SMB 2.0.2, SMB 2.1 and SMB 3.0; SMB 3.0 is enabled by default and the
**Enable SMB3** checkbox stores its state as `<SMB3 Enabled="true" />` under `Settings`. SMB 2 stays
available so older clients negotiate down. The ceiling is SMB 3.0: SMBLibrary does not implement
SMB 3.0.2 / 3.1.1, and it supports SMB3 signing (AES-CMAC) but not SMB3 encryption
(AES-CCM transform messages), so a client that requires encrypted SMB cannot connect. Changing the
setting requires a server restart because the dialect is chosen during negotiate.

Each share carries an access mode, selectable from the **Access** drop-down once a share is highlighted:
**Read-only** publishes the share with an empty write list, so clients can browse and read but cannot
write, create or delete; **Full access** grants the same accounts read, write and create rights.
The mode is stored as the share's `<WriteAccess>` node (empty means read-only) and takes effect when
the server restarts.

Registration uses the quoted absolute path to `Redfish.exe` with `--service`, automatic startup,
and LocalSystem for newly installed services. Updating an existing service preserves its account.
Registration does not start the service. Keep the executable and its dependencies at the registered location.

Service installation and firewall updates are separate Windows operations. A failed initial installation
attempt removes the newly created service. An update failure may leave an existing service partly updated;
the application reports the failure and retains the previous checkbox setting, and the operation can be retried.

Build with Visual Studio MSBuild (the WPF project targets .NET Framework 4.8):

