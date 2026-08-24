using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

using RevitSpellChecker.UI;

namespace RevitSpellChecker.Commands
{
    [Transaction(TransactionMode.Manual)]
    public class SpellCheckCommand : IExternalCommand
    {
        public Result Execute(
            ExternalCommandData commandData,
            ref string message,
            ElementSet elements)
        {
            UIDocument uidoc =
                commandData.Application.ActiveUIDocument;

            Document doc =
                uidoc.Document;

            SheetSelectionWindow window =
                new SheetSelectionWindow(doc);

            bool? result =
                window.ShowDialog();

            if (result != true)
                return Result.Cancelled;

            TaskDialog.Show(
                "Phase 3",
                $"Selected Sheets: {window.SelectedSheets.Count}");

            return Result.Succeeded;
        }
    }
}