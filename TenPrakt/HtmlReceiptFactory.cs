using System;
using System.Collections.Generic;
using System.Text;

namespace TenPrakt
{
    public class HtmlReceiptFactory : IReceiptFactory
    {
        public IHeader CreateHeader() { return new HtmlHeader(); }
        public ISpisok CreateSpisok() { return new HtmlSpisok(); }
        public ITotal CreateTotal() { return new HtmlTotal(); }
    }
}
