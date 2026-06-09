using System;
using System.Collections.Generic;
using System.Text;
using static Program;

namespace Madu
{
    public class Toit
    {
        private Random rnd = new Random();

        private int laius;
        private int kõrgus;

        public Punkt Asukoht { get; private set; }

        public Toit(int laius, int kõrgus)
        {
            this.laius = laius;
            this.kõrgus = kõrgus;

            LooUusToit();
        }

        public void LooUusToit()
        {
            int x = rnd.Next(1, laius - 1);
            int y = rnd.Next(1, kõrgus - 1);

            Asukoht = new Punkt(x, y, '@', Värvid.ToiduVärv);

            Asukoht.Joonista();
        }
    }
}
