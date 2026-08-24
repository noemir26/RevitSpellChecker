using Autodesk.Revit.UI;

namespace RevitSpellChecker
{
    public class App : IExternalApplication
    {
        public Result OnStartup(
            UIControlledApplication application)
        {
            Ribbon.RibbonBuilder.CreateRibbon(application);

            return Result.Succeeded;
        }

        public Result OnShutdown(
            UIControlledApplication application)
        {
            return Result.Succeeded;
        }
    }
}