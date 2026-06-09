using System;
using System.Collections.Generic;
using System.Text;

namespace Madu
{
    public class Punkt
    {
        public int X { get; set; }
        public int Y { get; set; }
        public char Sümbol { get; set; }

        public Punkt(int x, int y, char sümbol)
        {
            X = x;
            Y = y;
            Sümbol = sümbol;
        }

        public ConsoleColor Värv { get; set; }

        public Punkt(int x, int y, char sümbol, ConsoleColor värv)
        {
            X = x;
            Y = y;
            Sümbol = sümbol;
            Värv = värv;
        }

        public void Joonista()
        {
            Console.ForegroundColor = Värv;
            Console.SetCursorPosition(X, Y);
            Console.Write(Sümbol);
            Console.ResetColor();
        }

        public void Kustuta()
        {
            Console.SetCursorPosition(X, Y);
            Console.Write(' ');
        }
    }
}