using System.Collections.Generic;
using System.Linq;

using Autodesk.Revit.DB;

namespace RevitSpellChecker.Services
{
    public class SheetSetService
    {
        public List<ViewSheetSet> GetSheetSets(Document doc)
        {
            return new FilteredElementCollector(doc)
                .OfClass(typeof(ViewSheetSet))
                .Cast<ViewSheetSet>()
                .OrderBy(x => x.Name)
                .ToList();
        }
    }
}