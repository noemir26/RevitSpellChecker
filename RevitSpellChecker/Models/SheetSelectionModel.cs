namespace RevitSpellChecker.Models
{
    public class SheetSelectionModel
    {
        public string SheetNumber { get; set; }

        public string SheetName { get; set; }

        public bool IsSelected { get; set; }

        public override string ToString()
        {
            return $"{SheetNumber} - {SheetName}";
        }
    }
}