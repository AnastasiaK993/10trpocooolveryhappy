using System;
using System.Collections.Generic;
using System.Text;

namespace TenPrakt
{
    public interface IHeader
    {
        string Build(Receipt receipt);
    }
}
