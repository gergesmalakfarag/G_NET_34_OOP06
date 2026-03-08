using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_34_OOP06.the_Movie_Ticket
{
    public static class TicketExtensions
    {
        public static string GenerateReceipt(this Ticket ticket)
        {
            return $"========== RECEIPT ==========\n" +
                   $"  Movie    : {ticket.MovieTitle}\n" +
                   $"  Type     : {ticket.GetType().Name}\n" +
                   $"  Final    : {ticket.CalculateFinalPrice():F2}\n" +
                   $"  Status   : {ticket.GetStatus()}\n" +
                   $"=============================";
        }

        public static double TotalRevenue(this Ticket[] tickets)
        {
            double total = 0;
            foreach (var t in tickets)
                if (t.IsBooked) total += t.CalculateFinalPrice();
            return total;
        }
    }
}
