using System;
using System.Collections.Generic;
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

namespace TenPrakt
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public static MainPage Current;
        public MainPage()
        {
            InitializeComponent();
            Current = this;
            Cart.Items.CollectionChanged += CartChanged; 
            UpdateTotal();
        }
        private void CartChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            TotalRun.Text = Cart.Total.ToString();
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;      
            TovarbI tovar = btn.Tag as TovarbI;

            if (tovar != null)
            {
                Cart.Items.Add(tovar);
            }

            UpdateTotal();
        }

        private void RemoveFromCart_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            TovarbI tovar = btn.Tag as TovarbI;

            if (tovar != null)
            {
                Cart.Items.Remove(tovar);
            }

            UpdateTotal();
        }


        private void CreateButton(object sender, RoutedEventArgs e)
        {
            int number;
            if (int.TryParse(MainPage.Current.NumberScore.Text, out number))
            {
                  if (string.IsNullOrWhiteSpace(NumberScore.Text) || SelectedDateR.SelectedDate == null || string.IsNullOrWhiteSpace(FIO.Text))
            {
                MessageBox.Show("заполните все поля перед созданием чека");
                return;
            }
            else
            { 
                if (Cart.Items.Count == 0)
                {
                    MessageBox.Show("Корзина пуста");
                    return;
                }
                else
                {
    IBuilder builder = new BuilderReceipt1();
            Director director = new Director(builder);
            director.make();
            Receipt receipt = builder.result();

            string ext = receipt.FinalCostObject; 
            string path = "receipt_" + receipt.NumberScoreC + "." + ext;

            System.IO.File.WriteAllText(path, receipt.TXTOrHTML);

            MessageBox.Show("Сохранено в файл: " + path);
                }
            }
            }
            else
            {
                MessageBox.Show("Введите число в номер счёта!");
            }
          
        
        }
    }
}
