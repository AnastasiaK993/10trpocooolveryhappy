using System;
using System.Collections.Generic;
using System.Text;

namespace TenPrakt
{
    public class HtmlTotal : ITotal
    {
        public string Build(Receipt r)
        {
            return "<h2>итого: " + Cart.Total + "</h2>";
        }
    }
}