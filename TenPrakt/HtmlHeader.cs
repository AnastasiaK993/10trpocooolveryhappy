using System;
using System.Collections.Generic;
using System.Text;
namespace TenPrakt
{
    public class HtmlHeader : IHeader
    {
        public string Build(Receipt r)
        {
            return "<h1>счет " + r.NumberScoreC + "</h1>" +
                   "<p>дата: " + r.SelectedDateRC + "</p>" +
                   "<p>покупатель: " + r.FIO + "</p>";
        }
    }
}