using Pract1920.ModelsDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Pract1920
{
    /// <summary>
    /// Логика взаимодействия для WinEdit.xaml
    /// </summary>
    public partial class WinEdit : Window
    {
        public WinEdit()
        {
            InitializeComponent();
        }
        BildingCompContext _db = new BildingCompContext();
        AmountWork _bilding;
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            cbBild.ItemsSource = _db.Bildings.ToList();
            cbBild.DisplayMemberPath = "NameBild";
            cbNameWork.ItemsSource = _db.PricingWorks.ToList();
            cbNameWork.DisplayMemberPath = "NameWork";
            cbPrice.ItemsSource = _db.PricingWorks.ToList();
            cbPrice.DisplayMemberPath = "Price";

            if (Data.newBilding == null)
            {
                WinAddEdit.Title = "Добавление записи";
                btnEdit.Content = "Добавить";
                _bilding = new AmountWork ();
                
            }
            else
            {
                WinAddEdit.Title = "Изменение записи";
                btnEdit.Content = "Изменить";
                _bilding = _db.AmountWorks.Find(Data.newBilding.IdAmount);
            }
            WinAddEdit.DataContext = _bilding;
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder err = new StringBuilder();
            if (cbBild.SelectedItem == null) err.Append("Введите название объекта");
            if (decimal.TryParse(tbAmount.Text, out decimal amount) == false && amount<0) err.Append("Введите объем работ");
            if (cbNameWork.SelectedItem == null) err.Append("Выберите название работ");
            if (cbPrice.SelectedItem == null) err.Append("Выберите цену");

            if (err.Length>0) 
            {
                MessageBox.Show(err.ToString());
                return;
            }
            try
            {
                if (Data.newBilding == null)
                {
                    _db.AmountWorks.Add(_bilding);
                    _db.SaveChanges();
                }
                else
                {
                    _db.SaveChanges();
                }
                MessageBox.Show("Информация сохранена!");
                this.Close();
            }
            catch (Exception  ex) 
            {
                _db.AmountWorks.Remove(_bilding);
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
