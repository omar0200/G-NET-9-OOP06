using G_NET_9_OOP06.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_OOP06.PartialClasses
{
    public partial class Cinema
    {
        private readonly Ticket[] _tickets;

        private int _ticketCount;


        public string Name { get; set; }

        public bool IsOpen { get; private set; }


        public Cinema(string name, int capacity)
        {
            Name = name;

            _tickets = new Ticket[capacity];

            _ticketCount = 0;

            IsOpen = false;
        }

        public void Open()
        {
            IsOpen = true;

            Console.WriteLine(
                $"Cinema '{Name}' is now open."
            );
        }

        public void AddTicket(Ticket ticket)
        {
            if (_ticketCount >= _tickets.Length)
            {
                Console.WriteLine(
                    "Cinema is full."
                );

                return;
            }

            _tickets[_ticketCount] = ticket;

            _ticketCount++;

            Console.WriteLine(
                $"Ticket #{ticket.Id} added."
            );
        }

        public void BookTicket(Ticket ticket)
        {
            ticket.Book();
        }

        public void Close()
        {
            IsOpen = false;

            Console.WriteLine(
                $"Cinema '{Name}' is now closed."
            );
        }
    }
}
