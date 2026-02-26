using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{

    internal class Ticket
    {
        private static int ticketCounter = 0;
        private string movieName;
        private decimal price;
        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }
        public int TicketId { get; private set; }

        public string MovieName
        {
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    movieName = value;
                }
            }
            get
            {
                return movieName;
            }
        }
        public Type TicketType { get; set; }
        public Seat Seat { get; set; }
        public decimal Price
        {
            get
            {
                return price;
            }
            set
            {
                if (value > 0)
                {
                    price = value;
                }

            }
        }
        public decimal PriceAfterTax
        {
            get
            {
                decimal tax = Price * (decimal)0.14;
                return tax + Price;

            }
        }

        public Ticket(string movieName, Type type, Seat seat, decimal price)
        {
            MovieName = movieName;
            TicketType = type;
            Seat = seat;
            Price = price;
            TicketId = ++ticketCounter;



        }

        public Ticket(string movieName) : this(movieName, Type.Standard, new Seat('A', 1), 50)
        {

        }
        public decimal CalcTotal(double taxPercent)
        {
            return Price + (Price * (decimal)taxPercent / 100);
        }
        public void ApplyDiscount(ref double discountAmount)
        {
            if (discountAmount > 0 && (decimal)discountAmount <= Price)
            {
                Price -= (decimal)discountAmount;
                discountAmount = 0;
            }
        }
        public void PrintTicket(double taxPercent, double discountBefore, double discountAfter)
        {

            Console.WriteLine("Ticket Info");
            Console.WriteLine();
            Console.WriteLine("=");
            Console.WriteLine();
            Console.WriteLine($"Movie : {MovieName}");
            Console.WriteLine();
            Console.WriteLine($"Type : {TicketType}");
            Console.WriteLine();
            Console.WriteLine($"Seat : {Seat.Row}{Seat.Number}");
            Console.WriteLine();
            Console.WriteLine($"Price : {Price:0.00}");
            Console.WriteLine();
            Console.WriteLine($"Total ({taxPercent}% tax): {CalcTotal(taxPercent):0.00}");
            Console.WriteLine();
            Console.WriteLine("=");
            Console.WriteLine();

            Console.WriteLine("After Discount");
            ApplyDiscount(ref discountAfter);
            Console.WriteLine();
            Console.WriteLine($"Discount Before: {discountBefore:0.00}");
            Console.WriteLine();
            Console.WriteLine($"Discount After : {discountAfter:0.00}");
            Console.WriteLine();
            Console.WriteLine($"Movie : {MovieName}");
            Console.WriteLine();
            Console.WriteLine($"Type : {TicketType}");
            Console.WriteLine();
            Console.WriteLine($"Seat : {Seat.Row}{Seat.Number}");
            Console.WriteLine();
            Console.WriteLine($"Price : {Price:0.00}");
            Console.WriteLine();
            Console.WriteLine($"Total ({taxPercent}% tax): {(CalcTotal(taxPercent)):0.00}");
        }
    }
}
