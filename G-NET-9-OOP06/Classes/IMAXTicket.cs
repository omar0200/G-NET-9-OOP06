using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_OOP06.Classes
{
    public class IMAXTicket:Ticket
    {
        public bool Is3D { get; set; }

        public decimal ThreeDPrice { get; set; }


        public IMAXTicket(
            string movieName,
            bool is3D,
            decimal threeDPrice,
            decimal price)
            : base(movieName, price)
        {
            Is3D = is3D;

            ThreeDPrice = threeDPrice;
        }


        public override decimal CalculateFinalPrice()
        {
            if (Is3D)
            {
                return Price + ThreeDPrice;
            }

            return Price;
        }


        public override void Print()
        {
            Console.WriteLine(
                $"[IMAX] " +
                $"Ticket #{Id} | " +
                $"Movie: {MovieName} | " +
                $"3D: {(Is3D ? "Yes" : "No")} | " +
                $"Final Price: {CalculateFinalPrice():C} | " +
                $"Booked: {(IsBooked ? "Yes" : "No")}"
            );
        }
    }
}
