using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace TenPrakt
{
    public class TovarbI
    {
        public string name{ get; set; }
        public string opisanie { get; set; }
        public int price { get; set; }
        public static ObservableCollection<TovarbI> Product = new ObservableCollection<TovarbI>
        { new TovarbI { name="apple", opisanie="cool apple on the table", price=600},
            new TovarbI {name="watermelon", opisanie="cool apple on the table", price=300},
            new TovarbI {name="ОгурецВеселый", opisanie="Он не веселый", price=125},
            new TovarbI {name="СокЗлой", opisanie="Конкурент сока Добрый", price=140},
            new TovarbI {name="Картошка", opisanie="в мешке, как кот в мешке", price=120}};
    }
}
