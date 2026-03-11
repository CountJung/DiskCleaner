# Windows Disk Cleanup Tool — AI Master Plan

## 1. Project Goal

Develop a Windows desktop application that scans and cleans unnecessary files to reclaim disk space.

The application must be:

* Safe (no automatic deletion)
* Transparent (preview before delete)
* Lightweight
* Built entirely with free/open-source libraries

Target Platform:
Windows 10 / Windows 11

Language:
C# (.NET 8)

UI Framework:
WPF + WPF UI

Architecture:
MVVM using CommunityToolkit.Mvvm

---

# 2. Key Features

## 2.1 Disk Scan

Scan system locations for removable files:

* Windows Temp Folder
* User Temp Folder
* Browser Cache
* Windows Update Cache
* Recycle Bin
* Log Files
* Large Files (>100MB)

Display:

* File count
* Total size
* Category breakdown

---

## 2.2 Safe Preview

Before deleting any file:

Show:

* File name
* Full path
* Size
* Last modified date
* Category

Users must manually approve deletion.

---

## 2.3 Cleanup

After confirmation:

Delete selected files.

Requirements:

* Safe deletion
* Error handling
* Skip locked files
* Show progress

---

## 2.4 Disk Usage Visualization

Use charts to display:

* Disk usage categories
* Cleanup results
* Largest folders

Preferred library:

ScottPlot.WPF

---

# 3. UI Requirements

UI must use:

WPF UI Fluent Design

Views required:

DashboardView
ScanView
ResultsView
CleanupView
SettingsView

Features:

Theme mode toggle: Light / Dark / System
Modern cards layout
Progress bars during scanning

---

# 4. Architecture Structure

Solution Structure:

```
/DiskCleaner
   /Views
   /ViewModels
   /Models
   /Services
   /Core
   /Utilities
```

ViewModels must use:

CommunityToolkit.Mvvm

Commands must use:

RelayCommand

---

# 5. Scanning Engine

Responsibilities:

* Recursive directory scanning
* File size calculation
* Category classification

Scan Targets:

```
C:\Windows\Temp
%TEMP%
C:\Windows\SoftwareDistribution\Download
Browser Cache Locations
Recycle Bin
```

Must support:

Async scanning

Avoid UI blocking.

---

# 6. Cleanup Engine

Deletion rules:

* Only delete files confirmed by user
* Skip system protected files
* Skip files currently in use
* Log every deletion attempt

Use:

```
File.Delete()
Directory.Delete()
```

Include exception handling.

---

# 7. Logging

Use Serilog.

Log:

* scan start
* scan results
* deletion results
* errors

Log location:

```
%AppData%\DiskCleaner\logs
```

---

# 8. Security Rules

The program must never delete:

* Windows System32
* Program Files
* Program Files (x86)

Always confirm before deletion.

---

# 9. Performance Requirements

Scan must:

* run asynchronously
* support cancellation
* update progress

Target:

Scanning 1TB disk in under 30 seconds metadata scan.

---

# 10. Administrator Privileges

Some folders require elevation.

Add application manifest:

```
requireAdministrator
```

The program must prompt UAC automatically.

---

# 11. Development Order

Step 1:
File scanning engine

Step 2:
Results data model

Step 3:
WPF UI list display

Step 4:
Deletion engine

Step 5:
Charts

Step 6:
Optimization

---

# 12. Out of Scope

Do not implement:

Registry cleaning
Driver cleanup
Aggressive system file deletion
Automatic cleanup without preview

Safety first.

END OF MASTER PLAN
