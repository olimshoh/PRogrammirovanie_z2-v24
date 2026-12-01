using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp8
{
    public class TVstrechi
    {
        public string nazvanie;
        public int vremya;   // теперь целое число

        public override string ToString()
        {
            return nazvanie + '_' + vremya;   // формат «<строка>_<число>»
        }
    }
}
