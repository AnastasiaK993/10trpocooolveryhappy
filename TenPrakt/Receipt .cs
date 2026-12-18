using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace TenPrakt
{//Ввод номера счёта, даты и данных покупателя.
    //Добавление товаров с указанием цены и количества.
    //Отображение позиций счёта и автоматический расчёт итоговой суммы.
    //Выбор формата документа: TXT или HTML.
    //Формирование и сохранение счёта в файл выбранного формата.
    //Builder — пошаговое формирование объекта счёта и его позиций
    public class Receipt
    {
        public int NumberScoreC { get; set; }
        public DateTime? SelectedDateRC { get; set; }
        public string FIO { get; set; }
        public string NameObject { get; set; }
        public int CostObject { get; set; }
        public string FinalCostObject { get; set; }
        public string TXTOrHTML { get; set; }



    }
}
