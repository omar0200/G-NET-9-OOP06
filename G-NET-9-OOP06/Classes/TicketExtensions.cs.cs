using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_OOP06.Classes
{
    public static class TicketExtensions
    {

        public static string GenerateReceipt( this Ticket ticket)
        {
            return
                $"===== RECEIPT =====\n" +
                $"Ticket ID: {ticket.Id}\n" +
                $"Movie: {ticket.MovieName}\n" +
                $"Type: {ticket.GetType().Name}\n" +
                $"Price: {ticket.Price:C}\n" +
                $"Final Price: {ticket.CalculateFinalPrice():C}\n" +
                $"Status: {(ticket.IsBooked ? "Booked" : "Not Booked")}\n" +
                $"===================";
        }

        public static decimal CalculateTotalRevenue(
            this Ticket[] tickets)
        {
            decimal totalRevenue = 0;


            foreach (Ticket ticket in tickets)
            {
                if (ticket != null && ticket.IsBooked)
                {
                    totalRevenue +=
                        ticket.CalculateFinalPrice();
                }
            }


            return totalRevenue;
        }
    }
}
