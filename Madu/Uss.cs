using System;
using System.Collections.Generic;
using System.Text;
using static Program;

namespace Madu
{
    public class Uss
    {
        private List<Punkt> keha;

        private bool kasvab = false;

        public Suund PraeguneSuund { get; set; }

        public Uss(int x, int y, int pikkus)
        {
            keha = new List<Punkt>();

            PraeguneSuund = Suund.Paremale;

            for (int i = 0; i < pikkus; i++)
            {
                Punkt p = new Punkt(x - i,y, '●', Värvid.MaoVärv);

                keha.Add(p);

                p.Joonista();
            }
        }

        public void Liigu()
        {
            Punkt pea = keha.First();

            Punkt uusPea = new Punkt(
     pea.X,
     pea.Y,
     '●',
     Värvid.MaoVärv);

            switch (PraeguneSuund)
            {
                case Suund.Paremale:
                    uusPea.X++;
                    break;

                case Suund.Vasakule:
                    uusPea.X--;
                    break;

                case Suund.Üles:
                    uusPea.Y--;
                    break;

                case Suund.Alla:
                    uusPea.Y++;
                    break;
            }

            keha.Insert(0, uusPea);

            uusPea.Joonista();

            if (!kasvab)
            {
                Punkt saba = keha.Last();

                saba.Kustuta();

                keha.RemoveAt(keha.Count - 1);
            }

            kasvab = false;
        }

        public void Kasva()
        {
            kasvab = true;
        }

        public Punkt HangiPea()
        {
            return keha.First();
        }

        public bool HammustasEnnast()
        {
            Punkt pea = keha.First();

            return keha.Skip(1)
                       .Any(p => p.X == pea.X &&
                                 p.Y == pea.Y);
        }
    }
}
