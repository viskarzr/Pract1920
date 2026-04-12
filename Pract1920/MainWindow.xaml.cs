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
                var cityStats = _db.Bildings
                      .GroupBy(b => b.Locality)
                      .Select(g => new
                      {
                          Город = g.Key,
                          Количество = g.Count()
                      })
                      .OrderBy(x => x.Город)
                      .ToList();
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
                var workCosts = _db.TypeWorks
            .Join(_db.PricingWorks,
                 tw => tw.IdType,
                 pw => pw.TypeId,
                (tw, pw) => new { tw, pw })
            .Join(_db.AmountWorks,
                 tp => tp.pw.IdWork,
                 aw => aw.WorkId,
                 (tp, aw) => new { tp.tw, tp.pw, aw })
          .GroupBy(x => x.tw.NameType)
            .Select(g => new
             {
                 Наименование_вида_работ = g.Key,
                Итоговая_стоимость = g.Sum(x => x.aw.AmountWork1 * x.pw.Price)
             })
             .OrderBy(x => x.Наименование_вида_работ)
            .ToList();
             dgLinq.ItemsSource = workCosts;
            }
        }
    }
}