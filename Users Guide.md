# TaskScheduler Task Reader: User's Guide



## Downloads & Runtimes

Download the latest release from the [Releases page](https://github.com/RemusRigo/TaskSchedulerTaskReader-VB.NET/releases).

Each release contains one folder per framework and architecture:

|Folder|Target Framework|Architecture|Required Runtime|
|-|-|-|-|
|`net8.0 x64`|.NET 8.0|64-bit|[.NET 8.0 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/8.0)|
|`net8.0 x86`|.NET 8.0|32-bit|[.NET 8.0 Desktop Runtime (x86)](https://dotnet.microsoft.com/download/dotnet/8.0)|
|`net10.0 x64`|.NET 10.0|64-bit|[.NET 10.0 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/10.0)|
|`net10.0 x86`|.NET 10.0|32-bit|[.NET 10.0 Desktop Runtime (x86)](https://dotnet.microsoft.com/download/dotnet/10.0)|

> **Which one do I need?** On 64-bit Windows 10/11, use **x64**. Pick the .NET version whose
> **Desktop Runtime** you already have installed, or install one from the links above.
> The plain ".NET Runtime" is not enough; the app needs the **Desktop** Runtime.

To check which runtimes are installed, run `dotnet --list-runtimes` and look for a `Microsoft.WindowsDesktop.App 8.x` or `10.x` line.



## Install

TaskScheduler Task Reader is portable: there is no installer.

1. Download and extract the folder that matches your system (see the table above), e.g. `net8.0 x64`.
2. Copy the **whole folder** to a permanent location, for example `D:\My Apps\TaskScheduler Task Reader\`.
   The folder must contain all 4 files: `TaskScheduler Task Reader.exe`, `.dll`, `.deps.json`, `.runtimeconfig.json`.
3. Double-click `TaskScheduler Task Reader.exe` and accept the administrator prompt
   (the `System32\Tasks` folder can be read only by administrators).

> If Windows blocks the file ("Windows protected your PC"), right-click `TaskScheduler Task Reader.exe` →
> **Properties** → check **Unblock** → **OK**, then try again.



## Usage

1. **Path** is set to `C:\Windows\System32\Tasks`, where Windows keeps one XML file per scheduled task.
   To read tasks copied from another PC, click the browse button and choose that folder.
2. Click **Scan**. The upper list shows all the tasks found in the folder and its subfolders:

   |Column|Description|
   |-|-|
   |**Task**|Task name|
   |**Folder**|Task Scheduler folder, e.g. `\Microsoft\Windows\Defrag`|
   |**Author**|Who created the task|
   |**Enabled**|Whether the task can run|
   |**Run As**|The user account the task runs as|

3. Click a task: the lower list shows its details:

   * Task Path, URI, Author, Description, Registration Date, Documentation
   * Enabled, Hidden, Run As, Logon Type, Run Level
   * Multiple Instances, Priority, Execution Time Limit, Allow Start On Demand, Start When Available, Disallow If On Batteries
   * Actions: command, Arguments, Working Directory
   * Triggers: Trigger Enabled, End Boundary

Task files that can't be parsed (damaged or not a task definition) are listed in **red**:
hover over the row to see the error, or click it to see the file path, the error message and the error type in the lower list.
If no tasks are found because some folders can't be accessed, those folders are listed in a message after the scan.

Right-click the title bar → **About...** for version information.



## Uninstall

Delete the folder you copied in step 2 of *Install*. The app doesn't write any settings.
