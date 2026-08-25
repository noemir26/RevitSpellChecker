# Revit Sheet Spell Checker

A Revit 2024 add-in for performing spell checking across drawing sheets, annotations, and views. The tool provides flexible sheet selection, Australian English spell checking, acronym management, persistent custom dictionaries, detailed error reporting, and direct navigation to misspelled annotations.

> **Current Status:** Phase 7 Complete
>
> ✅ Ribbon Integration  
> ✅ Sheet Selection Window  
> ✅ All Sheets Selection  
> ✅ Manual Sheet Selection (Checkbox-Based)  
> ✅ Sheet Set Selection  
> ✅ Sheet Search / Filter  
> ✅ Select All / Select None  
> ✅ Australian Dictionary Integration  
> ✅ Hunspell Spell Checking Engine  
> ✅ Persistent User Dictionary  
> ✅ Acronym Management Window  
> ✅ Text Note Extraction  
> ✅ Generic Annotation Extraction  
> ✅ Error Metadata Tracking  
> ✅ Results Grid  
> ✅ Click-to-Locate Navigation  
> ⏳ Suggested Corrections  
> ⏳ Export Functionality  
> ⏳ Batch Replacement Tools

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

### Australian English Spell Checking

The add-in uses Hunspell and Australian English dictionaries:

```text
en_AU.aff
en_AU.dic
```

Words are validated against Australian spelling conventions before being reported as potential errors.

---

### Persistent User Dictionary

The add-in supports a persistent custom dictionary stored locally for each user.

Location:

```text
%APPDATA%\RevitSpellChecker\
```

Example dictionary:

```json
[
  "MEP",
  "RHS",
  "SHS",
  "LVL",
  "FFL",
  "RL"
]
```

Dictionary entries persist between:

- Revit sessions
- Project changes
- Windows restarts

---

### Acronym Management Window

Before displaying results, users can review unknown words and add valid industry terminology to the custom dictionary.

Example:

```text
☑ RHS
☑ SHS
☑ CHS
☑ FFL
☑ RL
☑ UC
☑ UB
```

Selected acronyms are permanently stored and excluded from future checks.

---

### Text Extraction

The spell checker currently scans:

```text
Text Notes

Generic Annotations
```

from all selected sheets and placed views.

---

### Metadata Tracking

Every identified spelling error stores:

```text
Word
Context
Sheet Number
Sheet Name
View Name
ElementId
ViewId
SheetId
```

This metadata enables navigation directly to the source annotation.

---

### Results Grid

Spelling errors are displayed in a dedicated results window.

Displayed information:

```text
Word
Sheet Number
Sheet Name
View Name
Context
```

Example:

```text
Word: BRACNG
Sheet: S101
View: Steel Framing Plan
Context: FOUNDATION BRACNG REQUIRED
```

---

### Click-to-Locate Navigation

Users can double-click a result to:

- Open the source view
- Select the source element
- Zoom to the annotation
- Focus on the issue location

Example:

```text
BRACNG
     ↓
Open View
     ↓
Zoom To Annotation
     ↓
Select Element
```

---

# Development Status

**Current Phase:** Phase 7

### Completed Milestones

#### Phase 1

- Ribbon Integration
- Revit Startup Loading
- Command Registration

#### Phase 2

- Sheet Selection Window
- All Sheets Selection
- Manual Sheet Selection

#### Phase 3

- Sheet Set Support
- Sheet Search
- Select All / Select None
- Dictionary Framework

#### Phase 4

- Hunspell Integration
- Australian Dictionary Support
- Basic Spell Checking

#### Phase 5

- Text Note Extraction
- Generic Annotation Extraction
- Metadata Tracking
- Error Collection

#### Phase 6

- Acronym Review Window
- Persistent Dictionary Updates
- Ignore Workflow

#### Phase 7

- Results Grid
- Error Display
- Navigation Service
- Click-to-Locate Functionality

---

# Project Structure

Current Phase 7 solution structure:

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
│   ├── DictionaryService.cs
│   ├── NavigationService.cs
│   ├── SheetCollectorService.cs
│   ├── SheetSetService.cs
│   ├── SpellCheckerService.cs
│   └── TextExtractionService.cs
│
├── Models
│   ├── AcronymCandidate.cs
│   ├── ExtractedTextItem.cs
│   ├── SheetSelectionModel.cs
│   ├── SheetSetModel.cs
│   └── SpellingError.cs
│
├── UI
│   ├── AcronymWindow.xaml
│   ├── AcronymWindow.xaml.cs
│   ├── ResultsWindow.xaml
│   ├── ResultsWindow.xaml.cs
│   ├── SheetSelectionWindow.xaml
│   └── SheetSelectionWindow.xaml.cs
│
├── Resources
│   └── Dictionaries
│       ├── en_AU.aff
│       └── en_AU.dic
│
├── App.cs
│
├── bin
└── obj
```

---

# Deployment Structure

```text
C:\ProgramData\Autodesk\Revit\Addins\2024\
│
├── RevitSpellChecker.addin
│
└── RevitSpellChecker\
    ├── RevitSpellChecker.dll
    │
    └── Resources
        └── Dictionaries
            ├── en_AU.aff
            └── en_AU.dic
```

---

# User Dictionary Location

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

## 3. Deploy Files

Copy:

```text
RevitSpellChecker.dll

Resources\Dictionaries\en_AU.aff

Resources\Dictionaries\en_AU.dic
```

to:

```text
C:\ProgramData\Autodesk\Revit\Addins\2024\RevitSpellChecker\
```

maintaining folder structure.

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

and point it to:

```text
C:\ProgramData\Autodesk\Revit\Addins\2024\RevitSpellChecker\RevitSpellChecker.dll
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

to launch the workflow.

---

# Current Workflow

```text
Open Revit
        ↓

QA Tools
        ↓

Sheet Spell Check
        ↓

Sheet Selection Window
        ↓

Select Sheets
        ↓

Extract Text
        ↓

Spell Check
        ↓

Acronym Review
        ↓

Update Dictionary
        ↓

Filter Approved Terms
        ↓

Results Grid
        ↓

Double Click Result
        ↓

Open View
        ↓

Zoom To Element
```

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

Required:

```text
RevitAPI.dll
RevitAPIUI.dll
```

From:

```text
C:\Program Files\Autodesk\Revit 2024\
```

Set:

```text
Copy Local = False
```

for both references.

---

## WPF References

```text
PresentationCore
PresentationFramework
WindowsBase
System.Xaml
```

---

## NuGet Packages

```text
Newtonsoft.Json

WeCantSpell.Hunspell
```

---

# Known Limitations

Current limitations:

- Only Text Notes and Generic Annotations are scanned.
- Suggested corrections are not yet displayed.
- Tags are not yet scanned.
- Keynotes are not yet scanned.
- View Titles are not yet scanned.
- Sheet Titles are not yet scanned.
- Batch correction tools are not yet available.
- Export functionality has not yet been implemented.

---

# Roadmap

## Phase 8

- Suggested Corrections
- Hunspell Suggestions
- Export to Excel
- Export to CSV
- Export to PDF
- Batch Replace Functionality
- Project-Specific Dictionaries

## Future Enhancements

- Tag Extraction
- Keynote Extraction
- View Title Scanning
- Sheet Title Scanning
- Severity Classification
- Corporate Dictionary Support
- Multi-Language Dictionaries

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

and that the manifest points to the correct DLL.

---

## Dictionary Files Not Found

Verify:

```text
RevitSpellChecker\
└── Resources
    └── Dictionaries
        ├── en_AU.aff
        └── en_AU.dic
```

exists beside the deployed DLL.

---

## Revit Namespaces Not Found

Ensure references have been added:

```text
RevitAPI.dll
RevitAPIUI.dll
```

and that the project targets:

```text
x64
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
