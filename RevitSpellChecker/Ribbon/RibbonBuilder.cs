using Autodesk.Revit.UI;
using System.Reflection;

namespace RevitSpellChecker.Ribbon
{
    public static class RibbonBuilder
    {
        private const string TabName = "QA Tools";

        public static void CreateRibbon(
            UIControlledApplication application)
        {
            try
            {
                application.CreateRibbonTab(TabName);
            }
            catch
            {
                // Tab already exists
            }

            RibbonPanel panel =
                application.CreateRibbonPanel(
                    TabName,
                    "Spell Check");

            string assemblyPath =
                Assembly.GetExecutingAssembly().Location;

            PushButtonData buttonData =
                new PushButtonData(
                    "SpellCheckButton",
                    "Sheet\nSpell Check",
                    assemblyPath,
                    "RevitSpellChecker.Commands.SpellCheckCommand");

            PushButton button =
                panel.AddItem(buttonData)
                as PushButton;

            button.ToolTip =
                "Check spelling on selected sheets.";
        }
    }
}