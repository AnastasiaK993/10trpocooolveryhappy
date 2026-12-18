using System;
using System.Collections.Generic;
using System.Text;

namespace TenPrakt
{
    public class HtmlSpisok : ISpisok
    {
        public string Build(Receipt r)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<h2>товары</h2>");
            sb.AppendLine("<ul>");
            foreach (TovarbI t in Cart.Items)
            {
                sb.AppendLine("<li>" + t.name + " — " + t.price + "</li>");
            }
            sb.AppendLine("</ul>");
            return sb.ToString();
        }
    }
}
