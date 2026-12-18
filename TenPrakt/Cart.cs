using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
namespace TenPrakt
{
    public static class Cart
    {
        public static ObservableCollection<TovarbI> Items { get; } = new ObservableCollection<TovarbI>();

        public static int Total => Items.Sum(t => t.price);
    }
}