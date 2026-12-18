using System;
using System.Collections.Generic;
using System.Text;
namespace TenPrakt
{
    public class TxtTotal : ITotal
    {
        public string Build(Receipt r)
        {
            return "итого: " + Cart.Total;
        }
    }
}