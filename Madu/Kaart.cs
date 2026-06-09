using System;
using System.Collections.Generic;
using System.Text;
using static Program;

namespace Madu
{
    public class Kaart
    {
        public List<Punkt> Takistused { get; private set; }

        public Kaart(int laius, int kõrgus)
        {
            Takistused = new List<Punkt>();

            for (int x = 0; x < laius; x++)
            {
                Takistused.Add(
                    new Punkt(
                        x,
                        0,
                        '#',
                        Värvid.SeinaVärv));

                Takistused.Add(
                    new Punkt(
                        x,
                        kõrgus - 1,
                        '#',
                        Värvid.SeinaVärv));
            }

            for (int y = 0; y < kõrgus; y++)
            {
                Takistused.Add(
                    new Punkt(
                        0,
                        y,
                        '#',
                        Värvid.SeinaVärv));

                Takistused.Add(
                    new Punkt(
                        laius - 1,
                        y,
                        '#',
                        Värvid.SeinaVärv));
            }
        }

        public void Joonista()
        {
            foreach (var p in Takistused)
            {
                p.Joonista();
            }
        }
    }
}
