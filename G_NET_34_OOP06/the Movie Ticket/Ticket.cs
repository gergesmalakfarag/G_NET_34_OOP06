using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_34_OOP06.the_Movie_Ticket
{
    public abstract class Ticket
    {
        public string MovieTitle { get; set; }
        public double BasePrice { get; set; }
        public bool IsBooked { get; protected set; }

        protected Ticket(string movieTitle, double basePrice)
        {
            MovieTitle = movieTitle;
            BasePrice = basePrice;
        }

        public abstract double CalculateFinalPrice();

        public virtual void Book()
        {
            IsBooked = true;
            Console.WriteLine($"Ticket for '{MovieTitle}' has been booked.");
        }

        public string GetStatus() => IsBooked ? "Booked" : "Available";
    }
}
