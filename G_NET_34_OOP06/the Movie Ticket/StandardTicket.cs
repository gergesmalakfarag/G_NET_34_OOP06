using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_34_OOP06.the_Movie_Ticket
{
    public class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }
        public StandardTicket(string movie, double price, string seat) : base(movie, price) => SeatNumber = seat;

        public override double CalculateFinalPrice() => BasePrice * 1.14; 
    }

    public class VIPTicket : Ticket
    {
        public double ServiceFee { get; set; } = 50;
        public VIPTicket(string movie, double price) : base(movie, price) { }

        public override double CalculateFinalPrice() => (BasePrice + ServiceFee) * 1.14;
    }

    public class IMAXTicket : Ticket
    {
        public IMAXTicket(string movie, double price) : base(movie, price) { }

        public override double CalculateFinalPrice() => (BasePrice * 1.20) * 1.14; 
    }
}
