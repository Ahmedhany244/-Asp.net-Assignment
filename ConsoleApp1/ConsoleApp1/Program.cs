using ConsoleApp1;
using System;
using System.Net.Sockets;
/*
 * Q1
a) Problems with the design

Owner and Balance are public, so they can be modified directly without control.

Withdraw does not validate the amount (can withdraw negative or more than the balance).

b) How to fix it

Make fields private.

Use properties to control access.

Add validation inside methods like Withdraw.

Allow balance changes only through methods (e.g., Withdraw, Deposit).

c) Why public fields are bad in OOP

They break encapsulation.

They allow invalid data.

They make the class hard to maintain and unsafe.
Q2
Field: a variable declared inside a class. Stores data directly.

Property: exposes a field with get/set accessors, can include logic for validation or calculation.

Can a property contain logic?

Yes, you can add logic in get or set (e.g., validation, calculation).
Q3-
a) What is this[int index] called?

It is an indexer.

Purpose: Allows objects of the class to be accessed like an array using square brackets ([]).
b) What happens if register[10] = "Ali"; is executed?

It will throw a IndexOutOfRangeException because 10 is outside the array bounds.

Safer version: Add range check inside the getter and setter:
c) Can a class have more than one indexer?

 Yes, a class can have multiple indexers with different parameter types.

Example: Access students by index or name:
Q4-
a) Meaning of static on TotalOrders

static means the field belongs to the class itself, not to any instance.

All Order objects share one TotalOrders, while Item is unique to each instance.
b) Can a static method access Item directly?

 No.

Reason: Item belongs to an instance, and static methods do not have a reference to any particular object.

Static methods can only access other static members directly.
 */

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        { Cinema cinema = new Cinema();

            
            for (int i = 0; i< 3; i++)
            {
                Console.WriteLine($"Enter data for Ticket {i + 1}:");

                Console.Write("Movie Name: ");
                string movieName = Console.ReadLine();

        Console.Write("Ticket Type (0=Standard, 1=VIP, 2=IMAX): ");
                System.Type type = (System.Type)int.Parse(Console.ReadLine());

        Console.Write("Seat Row (A-Z): ");
                char row = char.Parse(Console.ReadLine().ToUpper());

        Console.Write("Seat Number: ");
                int number = int.Parse(Console.ReadLine());

        Console.Write("Price: ");
                decimal price = decimal.Parse(Console.ReadLine());

        Seat seat = new Seat(row, number);
        Ticket ticket = new Ticket(movieName, type, seat, price);

        cinema.AddTicket(ticket);
                Console.WriteLine();
            }

    
    Console.WriteLine("*==== All Tickets ====");
            for (int i = 0; i< 3; i++)
            {
                Ticket t = cinema[i];
                if (t != null)
                {
                    Console.WriteLine($"Ticket #{i + 1}");
                    Console.WriteLine($"{t.MovieName} | {t.TicketType} | Seat: {t.Seat.Row}-{t.Seat.Number} | Price: {t.Price} EGP | After Tax: {t.PriceAfterTax} EGP");
                    Console.WriteLine();
                }
            }

            Console.WriteLine("Search by Movie ====");
Console.Write("Enter movie name to search: ");
string searchName = Console.ReadLine();

Ticket found = cinema.GetTicketByMovieName(searchName);
if (found != null)
{
    Console.WriteLine($"Found: {found.MovieName} | {found.TicketType} | Seat: {found.Seat.Row}-{found.Seat.Number} | Price: {found.Price} EGP");
}
else
{
    Console.WriteLine("Movie not found");
}


Console.WriteLine("==== Statistics ====");
Console.WriteLine($"Total Tickets Sold: {Ticket.GetTotalTicketsSold()}");


Console.WriteLine($"Booking Reference 1: {BookingHelper.GenerateBookingReference()}");
Console.WriteLine($"Booking Reference 2: {BookingHelper.GenerateBookingReference()}");

double discountedPrice = BookingHelper.CalcGroupDiscount(5, 80);
Console.WriteLine($"Group Discount (5 tickets x 80 EGP): {discountedPrice} EGP (10% off applied)");

Console.ReadLine();
        }
           
    }
}