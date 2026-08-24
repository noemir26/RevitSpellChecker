# Revit Sheet Spell Checker

A Revit 2024 add-in for performing spell checking across drawing sheets, annotations, and views. The tool provides flexible sheet selection, sheet set support, custom dictionary management, and navigation directly to misspelled items.

> **Current Status:** Phase 3 Complete
>
> ✅ Ribbon Integration  
> ✅ Sheet Selection Window  
> ✅ All Sheets Selection  
> ✅ Manual Sheet Selection (Checkbox-Based)  
> ✅ Sheet Set Selection  
> ✅ Sheet Search / Filter  
> ✅ Select All / Select None  
> ✅ User Dictionary Service Framework  
> ⏳ Hunspell Spell Checking Engine  
> ⏳ Acronym Management Window  
> ⏳ Results Grid  
> ⏳ Click-to-Locate Navigation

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

---

### Sheet Selection Window

Allows users to select sheets for processing.

Available options:

```text
● All Sheets

● Sheet Set

● Manual Selection
```

Displays all non-placeholder sheets in the active Revit document.

---

### Sheet Set Support

Users can select from existing Revit sheet sets.

Example:

```text
Sheet Set

[IFC Issue Set ▼]
```

Uses Revit's built-in:

```csharp
ViewSheetSet
```

objects.

---

### Manual Sheet Selection

Users can manually select sheets using checkboxes.

Example:

```text
☑ S101 Structural General Arrangement
☑ S102 Footings Plan
☐ S201 Steel Framing Plan
☑ S301 Connections
```

---

### Sheet Search / Filter

Filter sheets by:

- Sheet Number
- Sheet Name

Example:

```text
Search: S10
```

Results:

```text
S101 Structural General Arrangement
S102 Footings Plan
S103 Steel Layout
```

---

### Bulk Selection Tools

The interface includes:

```text
Select All
Select None
```

for faster manual selection.

---

### Revit 2024 Integration

Built using:

```text
Revit API 2024
.NET Framework 4.8
```

---

### User Dictionary Service Framework

The dictionary service has been implemented to support future custom terminology management.

Future examples:

```text
MEP
RHS
SHS
LVL
FFL
RL
CHS
UB
UC
```

These entries will be excluded from spell-check results once added to the dictionary.

---

# Planned Features

## Spell Checking Engine

Australian English spell checking using Hunspell.

Dictionary files:

```text
en_AU.aff
en_AU.dic
```

---

## Acronym Management Window

Before reporting spelling issues, users will be able to identify valid acronyms and add them to a persistent dictionary.

Example:

```text
Unknown Words Found

☑ MEP
☑ SHS
☐ Bracng
☐ Conncetion
```

Selected entries will be added to the user dictionary.

---

## Persistent Dictionary

Stores user-defined words in:

```text
%APPDATA%\RevitSpellChecker\
```

Example:

```json
[
  "MEP",
  "RHS",
  "SHS",
  "LVL",
  "FFL"
]
```

Dictionary persists between:

- Revit sessions
- Project changes
- Computer restarts

---

## Text Extraction

The spell checker will eventually scan:

```text
Text Notes

View Titles

Sheet Titles

Generic Annotations

Tags

Callouts

Section References

Keynotes

Dimension Prefix Text

Dimension Suffix Text
```

---

## Results Grid

Will display:

```text
Misspelled Word

Suggested Correction

Sheet Number

Sheet Name

View Name

Context
```

Example:

```text
Bracng

Bracing

S101

Structural General Arrangement

Level 01
```

---

## Click-to-Locate

Double-clicking a result will:

- Open the corresponding view
- Zoom to the source element
- Highlight the annotation
- Focus the view around the misspelled item

Example:

```text
Bracng → S101 → Structural General Arrangement
```

---

# Project Structure

Current Phase 3 solution structure:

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
│   ├── SheetCollectorService.cs
│   ├── SheetSetService.cs
│   └── DictionaryService.cs
│
├── Models
│   ├── SheetSelectionModel.cs
│   └── SheetSetModel.cs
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

---

# Future Deployment Structure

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
        └── WeCantSpell.Hunspell.dll
```

---

# User Dictionary Location

Custom dictionary entries are planned to be stored in:

```text
%APPDATA%\RevitSpellChecker\
```

Example:

```text
C:\Users\<Username>\AppData\Roaming\RevitSpellChecker\
```

Contents:

```text
UserDictionary.json
```

Example:

```json
[
  "MEP",
  "RHS",
  "SHS",
  "LVL",
  "FFL"
]
```

---

# Installation

## 1. Open the Solution

Open:

```text
RevitSpellChecker.sln
```

using Visual Studio 2022.

---

## 2. Build the Solution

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

---

## 3. Copy the DLL

Copy:

```text
RevitSpellChecker.dll
```

to:

```text
C:\ProgramData\Autodesk\Revit\Addins\2024\RevitSpellChecker\
```

---

## 4. Create the Add-In Manifest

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

---

## 5. Launch Revit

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

to launch the Sheet Selection Window.

---

# Development Requirements

## Software

```text
Revit 2024

Visual Studio 2022

.NET Framework 4.8
```

---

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

---

## WPF References

Required assemblies:

```text
PresentationCore

PresentationFramework

WindowsBase

System.Xaml
```

---

## NuGet Packages

Current:

```text
Newtonsoft.Json
```

Planned:

```text
WeCantSpell.Hunspell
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

---

## Create Project Folders

```text
Ribbon

Commands

Services

Models

UI

Resources
```

---

## Remove Default Class

Delete:

```text
Class1.cs
```

and replace it with the project files listed above.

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

Choose:

  • All Sheets
  • Sheet Set
  • Manual Selection

        ↓

Optional Search

        ↓

Select Sheets

        ↓

OK

        ↓

Selected Sheet Count Displayed
```

---

# Roadmap

## Phase 4

- Hunspell Integration
- Australian English Dictionary
- Dictionary Loading
- Dictionary Validation
- User Dictionary Integration

## Phase 5

- Text Extraction Engine
- Text Note Scanning
- Generic Annotation Scanning
- Tag Scanning
- View Title Scanning
- Sheet Title Scanning

## Phase 6

- Acronym Management Window
- Ignore List Management
- Dictionary Editing

## Phase 7

- Results Grid
- Suggested Corrections
- Click-to-Locate Navigation

## Phase 8

- Excel Export
- CSV Export
- PDF Reports
- Batch Replace Functionality
- Project-Specific Dictionaries

---

# Troubleshooting

## Add-In Does Not Load

Verify:

```text
C:\ProgramData\Autodesk\Revit\Addins\2024\
```

contains:

```text
RevitSpellChecker.addin
```

and that the path inside the manifest points to the correct DLL.

---

## "Assembly Does Not Exist"

Check:

```text
C:\ProgramData\Autodesk\Revit\Addins\2024\RevitSpellChecker\
```

contains:

```text
RevitSpellChecker.dll
```

and that the `.addin` file points to that exact location.

---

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

This project is currently under active development and intended for internal Revit QA, documentation review, and drawing quality-control workflows.
