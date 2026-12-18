using System;
using System.Collections.Generic;
using System.Text;
namespace TenPrakt
{
    public interface IReceiptFactory
    {
        IHeader CreateHeader();
        ISpisok CreateSpisok();
        ITotal CreateTotal();
    }
}