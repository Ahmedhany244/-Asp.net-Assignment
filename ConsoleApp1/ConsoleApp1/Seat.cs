using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal struct Seat

    {
        public char Row { get; }
        public int Number { get; }
        public Seat(char row, int number)
        {
            Row = row;
            Number = number;

        }

    }

}
