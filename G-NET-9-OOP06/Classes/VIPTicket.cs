using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_OOP06.Classes
{
    public  class VIPTicket :Ticket
    {

        public bool HasLounge { get; set; }

        public decimal VIPFee { get; set; }


        public VIPTicket(
            string movieName,
            bool hasLounge,
            decimal vipFee,
            decimal price)
            : base(movieName, price)
        {
            HasLounge = hasLounge;

            VIPFee = vipFee;
        }


        public override decimal CalculateFinalPrice()
        {
            return Price + VIPFee;
        }


        public override void Print()
        {
            Console.WriteLine(
                $"[VIP] " +
                $"Ticket #{Id} | " +
                $"Movie: {MovieName} | " +
                $"Lounge: {(HasLounge ? "Yes" : "No")} | " +
                $"Final Price: {CalculateFinalPrice():C} | " +
                $"Booked: {(IsBooked ? "Yes" : "No")}"
            );
        }
    }
}
