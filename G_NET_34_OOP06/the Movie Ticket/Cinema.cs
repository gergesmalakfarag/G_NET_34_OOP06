using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_34_OOP06.the_Movie_Ticket
{
    public partial class Cinema
    {
        private List<Ticket> _tickets = new List<Ticket>();

        public void AddTicket(Ticket ticket) => _tickets.Add(ticket);

        public void Open() => Console.WriteLine("=== Cinema Opened ===");
        public void Close() => Console.WriteLine("=== Cinema Closed ===");
    }

    public partial class Cinema
    {
        public void PrintAllTickets()
        {
            Console.WriteLine("\n--- All Tickets (from Cinema.Reporting) ---");
            foreach (var t in _tickets)
            {
                Console.WriteLine($"[{t.GetType().Name}] {t.MovieTitle} | Price: {t.BasePrice} | Final: {t.CalculateFinalPrice():F2} | Status: {t.GetStatus()}");
            }
        }

        public Ticket[] GetTicketArray() => _tickets.ToArray();
    }
}
