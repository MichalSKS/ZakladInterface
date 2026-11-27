using System;
using System.Collections.Generic;
using System.Text;

namespace ZakladInterface.Tridy
{
    public interface IOvladatelne
    {
        bool JeZapnuto { get; set; }
        void Zapni();
        void Vypni();
    }
}
