using System;
using System.Collections.Generic;
using System.Text;

namespace TenPrakt
{
    public class Director
    {
        IBuilder builder;
        public  Director(IBuilder builder)
        {
            this.builder = builder;
        }
        public void ChangeBuilder (IBuilder builder)
        {
            this.builder = builder;
        }
        public void make()
        {
            builder.reset();
            builder.info();
            builder.spisok();
        }
    }
}
