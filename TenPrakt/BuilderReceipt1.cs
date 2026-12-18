using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace TenPrakt
{
    public class BuilderReceipt1 : IBuilder
    {
        private Receipt receipt;

        public void reset()
        {
            this.receipt = new Receipt();
        }

        public void info()
        {
            this.receipt.NumberScoreC = int.Parse(MainPage.Current.NumberScore.Text);
            this.receipt.SelectedDateRC = MainPage.Current.SelectedDateR.SelectedDate;
            this.receipt.FIO = MainPage.Current.FIO.Text;
            this.receipt.FinalCostObject = Cart.Total.ToString();
        }

        public void spisok()
        {
            ComboBox combo = MainPage.Current.FileCombo;
            IReceiptFactory factory;

            if (combo.SelectedItem != null)
            {
                ComboBoxItem item = (ComboBoxItem)combo.SelectedItem;
                string tag = item.Tag.ToString();

                if (tag == "html_tip_file")
                    factory = new HtmlReceiptFactory();
                else
                    factory = new TxtReceiptFactory();
            }
            else
            {
                factory = new TxtReceiptFactory(); 
            }

            IHeader header = factory.CreateHeader();
            ISpisok spisok = factory.CreateSpisok();
            ITotal total = factory.CreateTotal();

            string doc = header.Build(receipt)
                       + spisok.Build(receipt)
                       + total.Build(receipt);

            this.receipt.TXTOrHTML = doc;

            if (factory is HtmlReceiptFactory)
                this.receipt.FinalCostObject = "html";
            else
                this.receipt.FinalCostObject = "txt";
        }

        public Receipt result()
        {
            return this.receipt;
        }
    }
}