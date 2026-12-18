using System;
using System.Collections.Generic;
using System.Text;

namespace TenPrakt
{
    public interface ITotal
    {
        string Build(Receipt receipt);
    }
}
