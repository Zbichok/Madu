using System;
using System.Collections.Generic;
using System.Text;

namespace Madu
{
    public class ManguSeaded
    {
        public int Laius { get; set; }
        public int Kõrgus { get; set; }
        public int Kiirus { get; set; }

        public ManguSeaded(int tase)
        {
            switch (tase)
            {
                case 1:
                    Laius = 40;
                    Kõrgus = 20;
                    Kiirus = 200;
                    break;

                case 2:
                    Laius = 50;
                    Kõrgus = 25;
                    Kiirus = 120;
                    break;

                case 3:
                    Laius = 60;
                    Kõrgus = 30;
                    Kiirus = 70;
                    break;

                default:
                    Laius = 40;
                    Kõrgus = 20;
                    Kiirus = 150;
                    break;
            }
        }
    }
}
