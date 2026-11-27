using System;
using System.Collections.Generic;
using System.Text;

namespace ZakladInterface
{
    public interface IOvladatelne
    {
        public bool JeZapnuto { get; set; }

        public void Zapni()
        {
            JeZapnuto = true;
        }

        public void Vypni()
        {
            JeZapnuto = false;
        }
    }
}
