using System;
using System.Collections.Generic;
using System.Text;

namespace TenPrakt
{
    public class TxtSpisok : ISpisok
    {
        public string Build(Receipt r)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("товары:");
            foreach (TovarbI t in Cart.Items)
            {
                sb.AppendLine(t.name + " — " + t.price);
            }
            return sb.ToString();
        }
    }
}