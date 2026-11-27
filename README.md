# TaskScheduler Task Reader
TaskScheduler Task Reader: reads all Task Scheduler tasks of all users, straight from the task files



## 👤 Author

* [@remusrigo](https://github.com/RemusRigo)
* [@remusrigo](https://sourceforge.net/u/remusrigo/profile)



## ✨ Features

* Reads the task files from `%SystemRoot%\System32\Tasks` (all subfolders), or browse for path
* Task list: name, folder, author, enabled, run as
* Task details: URI, description, registration date, logon type, run level, settings, actions (command, arguments, working directory) and triggers
* Task files that can't be parsed are shown in red, with the error on mouse over and in the details panel
* Runs as administrator (manifest), so the tasks of all users can be read



## ⚙️ User's Guide

See the [User's Guide](Users%20Guide.md) for downloads, runtimes, installation and usage.



## 🛠️ Statistics

![Lang](https://img.shields.io/badge/Language-VB.NET-blue)
<br>
![API](https://img.shields.io/badge/API-AdvAPI32-lightblue)
![API](https://img.shields.io/badge/API-User32-lightblue)
<br>
![Runtime](https://img.shields.io/badge/Runtime-.NET%208.0-lightblue)
![Runtime](https://img.shields.io/badge/Runtime-.NET%2010.0-lightblue)
<br>
![IDE](https://img.shields.io/badge/IDE-Visual%20Studio-purple)
<br>
![XML](https://img.shields.io/badge/File-XML-yellow)
<br>
![status](https://img.shields.io/badge/status-completed-brightgreen) 
<br>
![Downloads](https://img.shields.io/github/downloads/RemusRigo/TaskSchedulerTaskReader-VB.NET/total)



## 🗺️ Roadmap

* 2026-11-27: Fix: About dialog (own instance owned by the main window, system menu ID masking)
* 2026-11-26: Fix: if a task fails, show some information in the panel and on mouse over
* 2026-11-26: Fix: IDE error for multiple frameworks
* 2026-11-26: Fix: DPI detection
* 2026-09-12: Fix: UI & some code
* 2026-09-11: Project started



## References

* [Task Scheduler file format](https://github.com/libyal/dtformats/blob/main/documentation/Job%20file%20format.asciidoc)
