using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_OOP06.PartialClasses
{
    public partial class Cinema
    {
        public void PrintAllTickets()
        {
            Console.WriteLine();

            Console.WriteLine(
                $"===== Cinema: {Name} ====="
            );

            for (int i = 0; i < _ticketCount; i++)
            {
                _tickets[i].Print();
            }

            Console.WriteLine(
                "=========================="
            );
        }
        public void ShowStatistics()
        {
            int bookedTickets = 0;

            decimal totalRevenue = 0;


            for (int i = 0; i < _ticketCount; i++)
            {
                if (_tickets[i].IsBooked)
                {
                    bookedTickets++;

                    totalRevenue +=
                        _tickets[i].CalculateFinalPrice();
                }
            }


            Console.WriteLine();

            Console.WriteLine(
                $"Total Tickets: {_ticketCount}"
            );

            Console.WriteLine(
                $"Booked Tickets: {bookedTickets}"
            );

            Console.WriteLine(
                $"Total Revenue: {totalRevenue:C}"
            );
        }
    }
}
