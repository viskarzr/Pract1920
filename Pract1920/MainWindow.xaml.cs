using Microsoft.EntityFrameworkCore;
using Pract1920.ModelsDB;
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
                int selectedIndex = dgAmount.SelectedIndex;
                _db.Bildings.Load();
                _db.FinishBildings.Load();
                _db.PricingWorks.Load();
                _db.TypeWorks.Load();
                dgAmount.ItemsSource = _db.AmountWorks.ToList();
                if (selectedIndex !=-1)
                {
                    if (selectedIndex >= dgAmount.Items.Count) selectedIndex = dgAmount.Items.Count - 1;
                    dgAmount.SelectedIndex = selectedIndex;
                    dgAmount.ScrollIntoView(dgAmount.SelectedItem);
                }

            }
            dgAmount.Focus();
        }


        private void btnLinq1_Click(object sender, RoutedEventArgs e)
        {
            using (BildingCompContext _db = new BildingCompContext())
            {
                var cityStats = _db.CityCounts.ToList();
                dgLinq.ItemsSource = cityStats;
            }
        }
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            Data.newBilding = null;
            WinEdit f = new WinEdit();
            f.Owner = this;
            f.ShowDialog();
            LoadBDInDataGrid();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgAmount.SelectedItem !=null)
            {
                Data.newBilding = (AmountWork)dgAmount.SelectedItem;
                WinEdit f = new WinEdit();
                f.Owner = this;
                f.ShowDialog();
                LoadBDInDataGrid();
            }
        }

        private void btnDel_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult MBres;
            MBres = MessageBox.Show("Подтвердите удаление", "Удаление записи", MessageBoxButton.YesNo);
            if (MBres == MessageBoxResult.Yes)
            {
                try
                {
                    AmountWork row = (AmountWork)dgAmount.SelectedItem;
                    if (row != null)
                    {
                        using (BildingCompContext _db = new BildingCompContext())
                        {
                            _db.AmountWorks.Remove(row);
                            _db.SaveChanges();
                        }
                        LoadBDInDataGrid();
                    }
                }
                catch
                {
                    MessageBox.Show("Ошибка удаления");
                }
            }
            else dgAmount.Focus();
        }

        private void btnLinq2_Click(object sender, RoutedEventArgs e)
        {
            using (BildingCompContext _db = new BildingCompContext())
            {
                var totalPrice = _db.TotalWorkPrices.ToList();
                dgLinq.ItemsSource = totalPrice;
            }
        }

        private void btnLinq4_Click(object sender, RoutedEventArgs e)
        {
            using (BildingCompContext _db = new BildingCompContext())
            {
                var oneType = _db.OneWorkTypeObjectsWiths.ToList();
                dgLinq.ItemsSource = oneType;
            }
        }

        private void btnLinq5_Click(object sender, RoutedEventArgs e)
        {
            using (BildingCompContext _db = new BildingCompContext())
            {
                var countMoth = _db.MonthsOfBilds.ToList();
                dgLinq.ItemsSource = countMoth;
            }
        }

        private void btnLinq6_Click(object sender, RoutedEventArgs e)
        {
            using (BildingCompContext _db = new BildingCompContext())
            {
                var f = _db.WorksQuarters.ToList();
                dgLinq.ItemsSource = f;
            }
        }

        private void btnLinq7_Click(object sender, RoutedEventArgs e)
        {
            using (BildingCompContext _db = new BildingCompContext())
            {
                var f = _db.MaxPriceWorks.ToList();
                dgLinq.ItemsSource = f;
            }
        }

        private void btnFind_Click(object sender, RoutedEventArgs e)
        {
            List<AmountWork> listItem = (List<AmountWork>)dgAmount.ItemsSource;
            var filtered = listItem.Where(p => p.Bild.NameBild.Contains(tbFind.Text));
            var item = filtered.First();
            dgAmount.SelectedItem = item;
            dgAmount.ScrollIntoView(item);
            dgAmount.Focus();
        }
    }
}