using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_OOP06.Classes
{
    public class StandardTicket:Ticket
    {
        public string seat { get; set; }
        public StandardTicket(string seat,string moviename , decimal price):base(moviename , price)
        {
            seat = seat;
        }
        public override decimal CalculateFinalPrice()
        {
            return Price;
        }


        public override void Print()
        {
            Console.WriteLine(
                $"[Standard] " +
                $"Ticket #{Id} | " +
                $"Movie: {MovieName} | " +
                $"Seat: {seat} | " +
                $"Final Price: {CalculateFinalPrice():C} | " +
                $"Booked: {(IsBooked ? "Yes" : "No")}"
            );
        }

    }
}
