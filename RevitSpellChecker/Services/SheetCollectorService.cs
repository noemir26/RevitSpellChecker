using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace RevitSpellChecker.Services
{
    public class SheetCollectorService
    {
        public List<ViewSheet> GetAllSheets(Document doc)
        {
            return new FilteredElementCollector(doc)
                .OfClass(typeof(ViewSheet))
                .Cast<ViewSheet>()
                .Where(x => !x.IsPlaceholder)
                .OrderBy(x => x.SheetNumber)
                .ToList();
        }
    }
}