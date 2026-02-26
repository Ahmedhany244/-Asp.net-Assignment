using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    static class BookingHelper
    {
        private static int counter = 1;
        static public double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
            double totalprice = numberOfTickets * pricePerTicket;
            if (numberOfTickets >= 5)
            {
                return (totalprice * (0.9));
            }
            return totalprice;
        }
        static public string GenerateBookingReference()
        {
            return $"BK-{counter++}";
        }
    }
}
