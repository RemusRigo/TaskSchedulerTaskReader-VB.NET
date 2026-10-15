# TaskScheduler Task Reader
TaskScheduler Task Reader: reads all Task Scheduler tasks of all users, straight from the task files



## Author

* [@remusrigo](https://github.com/RemusRigo)
* [@remusrigo](https://sourceforge.net/u/remusrigo/profile)



## Features

* Reads the task files from `%SystemRoot%\System32\Tasks` (all subfolders), or any other folder you choose
  (e.g. a copy from another PC)
* Task list: name, folder, author, enabled, run as
* Task details: URI, description, registration date, logon type, run level, settings, actions (command, arguments,
  working directory) and triggers
* Runs as administrator (manifest), so the tasks of all users can be read



## User's Guide

See the [User's Guide](UsersGuide.md) for downloads, runtimes, installation and usage.



## Statistics

![VB.NET](https://img.shields.io/badge/Language-VB.NET-blue)
![API](https://img.shields.io/badge/API-AdvAPI32-lightblue)
![API](https://img.shields.io/badge/API-User32-lightblue)
![Runtime](https://img.shields.io/badge/Runtime-.NET%208.0-lightblue)
![Runtime](https://img.shields.io/badge/Runtime-.NET%2010.0-lightblue)
![VS](https://img.shields.io/badge/IDE-Visual%20Studio-purple)
![XML](https://img.shields.io/badge/File-XML-yellow)
<br>
![status](https://img.shields.io/badge/status-completed-brightgreen) 
![GitHub Downloads (all assets, all releases)](https://img.shields.io/github/downloads/RemusRigo/TaskSchedulerTaskReader-VB.NET/total)



## Roadmap

* 2026-09-12: Fix: UI &  some code
* 2026-09-11: Project started



## References

* [Task Scheduler file format](https://github.com/libyal/dtformats/blob/main/documentation/Job%20file%20format.asciidoc)
