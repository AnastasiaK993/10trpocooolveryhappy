using System;
using System.Collections.Generic;
using System.Text;

namespace TenPrakt
{
    public interface IBuilder
    {
        void reset();
        void info();
        void spisok();
        Receipt result();
    }
}
