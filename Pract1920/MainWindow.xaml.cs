using Microsoft.EntityFrameworkCore;
using Pract1920.ModelsBD;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Pract1920
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadBDInDataGrid();
        }

        void LoadBDInDataGrid()
        {
            using (BildingCompContext _db = new BildingCompContext()) 
            {
                int selectedIndex = dgBild.SelectedIndex;
                _db.AmountWorks.Load();
                _db.FinishBildings.Load();
                _db.PricingWorks.Load();
                _db.TypeWorks.Load();
                dgBild.ItemsSource = _db.Bildings.ToList();
                if (selectedIndex !=-1)
                {
                    if (selectedIndex >= dgBild.Items.Count) selectedIndex = dgBild.Items.Count - 1;
                    dgBild.SelectedIndex = selectedIndex;
                    dgBild.ScrollIntoView(dgBild.SelectedItem);
                }

            }
            dgBild.Focus();
        }

        private void dgBild_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
        {
            if (dgBild.SelectedItem != null) 
                dgWork.ItemsSource = ((Bilding)dgBild.SelectedItem).AmountWorks.ToList();
        }
    }
}