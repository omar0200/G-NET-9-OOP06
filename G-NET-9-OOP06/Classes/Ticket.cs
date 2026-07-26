using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_OOP06.Classes
{
    public abstract class Ticket
    {
        private static int _nextId = 1;


        public int Id { get; }

        public string MovieName { get; set; }

        public decimal Price { get; set; }

        public bool IsBooked { get; private set; }
        protected Ticket( string movieName, decimal price)
        {
            Id = _nextId++;
            MovieName = movieName;
            Price = price;
            IsBooked = false;
        }


        public void Book()
        {
            if (IsBooked)
            {
                Console.WriteLine(
                    $"Ticket #{Id} is already booked."
                );

                return;
            }

            IsBooked = true;

            Console.WriteLine(
                $"Ticket #{Id} booked successfully."
            );
        }

        public void Cancel()
        {
            if (!IsBooked)
            {
                Console.WriteLine(
                    $"Ticket #{Id} is not booked."
                );

                return;
            }

            IsBooked = false;

            Console.WriteLine(
                $"Ticket #{Id} cancelled."
            );
        }

        public abstract decimal CalculateFinalPrice();

        public virtual void Print()
        {
            Console.WriteLine(
                $"Ticket #{Id} | " +
                $"Movie: {MovieName} | " +
                $"Type: {GetType().Name} | " +
                $"Price: {Price:C} | " +
                $"Final Price: {CalculateFinalPrice():C} | " +
                $"Booked: {(IsBooked ? "Yes" : "No")}"
            );
        }
        }
}
