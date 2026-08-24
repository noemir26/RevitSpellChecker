# Revit Sheet Spell Checker

A Revit 2024 add-in for performing spell checking across drawing sheets, annotations, and views. The tool provides flexible sheet selection, acronym management, persistent user dictionaries, and navigation directly to misspelled items.

> **Current Status:** Phase 2 Complete
>
> ✅ Ribbon Integration  
> ✅ Sheet Selection UI  
> ✅ All Sheets Selection  
> ✅ Manual Sheet Selection  
> ⏳ Sheet Set Selection  
> ⏳ Spell Checking Engine  
> ⏳ Acronym Dictionary Management  
> ⏳ Results Navigation

---

# Features

## Current Features

### Custom Revit Ribbon Tab

Creates a dedicated ribbon tab:

```text
QA Tools
```

Containing:

```text
Sheet Spell Check
```

button.

### Sheet Selection Window

Allows users to select sheets for processing.

Current options:

```text
● All Sheets

● Manual Selection
```

Displays all non-placeholder sheets in the active Revit document.

### Revit 2024 Integration

Built using:

```text
Revit API 2024
.NET Framework 4.8
```

---

# Planned Features

## Sheet Selection Methods

```text
All Sheets

Sheet Sets

Manual Selection
```

## Spell Checking

Scan:

```text
Text Notes

View Titles

Sheet Titles

Generic Annotations

Tags

Callouts

Section References
```

## Acronym Manager

Before reporting spelling issues:

```text
MEP
SHS
RHS
LVL
FFL
RL
```

Users can add recognised acronyms to a persistent dictionary.

## Persistent Dictionary

Stores user-defined words in:

```text
%APPDATA%\RevitSpellChecker\
```

Example:

```json
[
  "MEP",
  "SHS",
  "RHS",
  "LVL"
]
```

Dictionary persists between:

- Revit sessions
- Model changes
- Windows restarts

## Results Window

Provides:

```text
Misspelled Word
Suggestion
Sheet Number
Sheet Name
View Name
Context
```

## Click-To-Locate

Double-clicking a result:

```text
Bracng → S101 → General Arrangement
```

will:

- Open the corresponding view
- Zoom to the offending element
- Highlight the annotation

---

# Project Structure

Development solution structure:

```text
RevitSpellChecker
│
├── Properties
│
├── Ribbon
│   └── RibbonBuilder.cs
│
├── Commands
│   └── SpellCheckCommand.cs
│
├── Services
│   └── SheetCollectorService.cs
│
├── Models
│   └── SheetSelectionModel.cs
│
├── UI
│   ├── SheetSelectionWindow.xaml
│   └── SheetSelectionWindow.xaml.cs
│
├── Resources
│
├── App.cs
│
├── bin
└── obj
```

---

# Deployment Structure

Files deployed to Revit:

```text
C:\ProgramData\Autodesk\Revit\Addins\2024\
│
├── RevitSpellChecker.addin
│
└── RevitSpellChecker\
    └── RevitSpellChecker.dll
```

Future versions:

```text
C:\ProgramData\Autodesk\Revit\Addins\2024\
│
├── RevitSpellChecker.addin
│
└── RevitSpellChecker\
    ├── RevitSpellChecker.dll
    │
    ├── Dictionaries\
    │   ├── en_AU.aff
    │   └── en_AU.dic
    │
    ├── Resources\
    │   └── spellcheck32.png
    │
    └── Dependencies\
        ├── Newtonsoft.Json.dll
        └── Hunspell.dll
```

---

# Installation

## 1. Clone Repository

```bash
git clone https://github.com/yourusername/RevitSpellChecker.git
```

## 2. Open Solution

Open:

```text
RevitSpellChecker.sln
```

using Visual Studio 2022.

## 3. Build Solution

```text
Build
→ Build Solution
```

Output:

```text
bin\Debug\RevitSpellChecker.dll
```

or

```text
bin\Release\RevitSpellChecker.dll
```

## 4. Copy DLL

Copy:

```text
RevitSpellChecker.dll
```

to:

```text
C:\ProgramData\Autodesk\Revit\Addins\2024\RevitSpellChecker\
```

## 5. Create Add-In Manifest

Create:

```text
RevitSpellChecker.addin
```

inside:

```text
C:\ProgramData\Autodesk\Revit\Addins\2024\
```

Contents:

```xml
<?xml version="1.0" encoding="utf-8"?>
<RevitAddIns>

  <AddIn Type="Application">

    <Name>Sheet Spell Checker</Name>

    <Assembly>
      C:\ProgramData\Autodesk\Revit\Addins\2024\RevitSpellChecker\RevitSpellChecker.dll
    </Assembly>

    <AddInId>
      7B420A4F-3590-4D42-A6C8-B97F2B11AF20
    </AddInId>

    <FullClassName>
      RevitSpellChecker.App
    </FullClassName>

    <VendorId>RN</VendorId>

  </AddIn>

</RevitAddIns>
```

## 6. Launch Revit

Open Revit 2024.

You should see:

```text
QA Tools
```

Ribbon tab.

Click:

```text
Sheet Spell Check
```

to launch the sheet selection window.

---

# Development Requirements

## Software

```text
Revit 2024
Visual Studio 2022
.NET Framework 4.8
```

## Revit References

Add references from:

```text
C:\Program Files\Autodesk\Revit 2024\
```

Required DLLs:

```text
RevitAPI.dll
RevitAPIUI.dll
```

Set:

```text
Copy Local = False
```

for both references.

## WPF References

Required assemblies:

```text
PresentationCore
PresentationFramework
WindowsBase
System.Xaml
```

---

# Visual Studio Setup

## Create Project

Create:

```text
Class Library (.NET Framework)
```

Target:

```text
.NET Framework 4.8
```

## Create Project Folders

```text
Ribbon
Commands
Services
Models
UI
Resources
```

## Remove Default Class

Delete:

```text
Class1.cs
```

and replace with custom project files.

---

# Current Workflow

```text
Open Revit
        ↓
QA Tools Tab
        ↓
Sheet Spell Check
        ↓
Sheet Selection Window
        ↓
Select Sheets
        ↓
OK
        ↓
Selected Sheet Count Displayed
```

---

# Roadmap

## Phase 3

- Sheet Sets
- Search box
- Checkbox sheet selection
- Multi-select improvements
- Dictionary service

## Phase 4

- Hunspell integration
- Australian English dictionary

## Phase 5

- Annotation extraction
- Text note scanning
- Tag scanning
- View title scanning

## Phase 6

- Results grid
- Navigation service
- Zoom-to-error

## Phase 7

- Export results
- Batch correction tools
- Project-specific dictionaries

---

# Troubleshooting

## Add-in Does Not Load

Verify:

```text
C:\ProgramData\Autodesk\Revit\Addins\2024\
```

contains:

```text
RevitSpellChecker.addin
```

and that the path inside the add-in file points to the correct DLL.

## "Assembly Does Not Exist"

Check:

```text
C:\ProgramData\Autodesk\Revit\Addins\2024\RevitSpellChecker\
```

contains:

```text
RevitSpellChecker.dll
```

## Revit Namespaces Not Found

Ensure references have been added:

```text
RevitAPI.dll
RevitAPIUI.dll
```

and that the project targets:

```text
.NET Framework 4.8
```

---

# Author

**Noemi Radu Netoiu**  
Junior Structural Technician  
Adelaide, South Australia

---

# License

This project is currently under active development and intended for internal Revit QA and documentation review workflows.
