using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using TenPrakt;

namespace TenPrakt
{
    public class TxtReceiptFactory : IReceiptFactory
{
    public IHeader CreateHeader() { return new TxtHeader(); }
    public ISpisok CreateSpisok() { return new TxtSpisok(); }
    public ITotal CreateTotal() { return new TxtTotal(); }
}
}