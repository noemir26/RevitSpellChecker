using Autodesk.Revit.DB;

using RevitSpellChecker.Models;
using RevitSpellChecker.Services;

using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace RevitSpellChecker.UI
{
    public partial class SheetSelectionWindow : Window
    {
        private List<ViewSheet> _allSheets;

        private List<SheetSelectionModel> _sheetModels;

        private readonly Document _doc;

        public List<ViewSheet> SelectedSheets { get; private set; }

        public SheetSelectionWindow(Document doc)
        {
            InitializeComponent();

            _doc = doc;

            LoadSheetSets();

            LoadSheets();

            rbAllSheets.IsChecked = true;
        }

        private void LoadSheetSets()
        {
            SheetSetService service =
                new SheetSetService();

            cmbSheetSets.ItemsSource =
                service.GetSheetSets(_doc);

            cmbSheetSets.DisplayMemberPath =
                "Name";
        }

        private void LoadSheets()
        {
            SheetCollectorService service =
                new SheetCollectorService();

            _allSheets =
                service.GetAllSheets(_doc);

            _sheetModels =
                _allSheets.Select(
                    x => new SheetSelectionModel
                    {
                        SheetNumber = x.SheetNumber,
                        SheetName = x.Name
                    })
                .ToList();

            lstSheets.ItemsSource =
                _sheetModels;
        }

        private void TxtSearch_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            string filter =
                txtSearch.Text.ToLower();

            lstSheets.ItemsSource =
                _sheetModels.Where(x =>
                    x.SheetNumber.ToLower().Contains(filter)
                    ||
                    x.SheetName.ToLower().Contains(filter))
                .ToList();
        }

        private void SelectAll_Click(
            object sender,
            RoutedEventArgs e)
        {
            foreach (var sheet in _sheetModels)
            {
                sheet.IsSelected = true;
            }

            lstSheets.Items.Refresh();
        }

        private void SelectNone_Click(
            object sender,
            RoutedEventArgs e)
        {
            foreach (var sheet in _sheetModels)
            {
                sheet.IsSelected = false;
            }

            lstSheets.Items.Refresh();
        }

        private void BtnOK_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (rbAllSheets.IsChecked == true)
            {
                SelectedSheets =
                    _allSheets;
            }
            else if (rbSheetSet.IsChecked == true)
            {
                ViewSheetSet set =
                    cmbSheetSets.SelectedItem
                    as ViewSheetSet;

                if (set == null)
                {
                    MessageBox.Show(
                        "Select a sheet set.");

                    return;
                }

                SelectedSheets =
                    set.Views
                       .Cast<ViewSheet>()
                       .ToList();
            }
            else
            {
                SelectedSheets =
                    _allSheets
                    .Where(sheet =>
                        _sheetModels.Any(m =>
                            m.IsSelected
                            &&
                            m.SheetNumber ==
                            sheet.SheetNumber))
                    .ToList();
            }

            DialogResult = true;

            Close();
        }

        private void BtnCancel_Click(
            object sender,
            RoutedEventArgs e)
        {
            DialogResult = false;

            Close();
        }
    }
}