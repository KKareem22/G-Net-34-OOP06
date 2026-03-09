using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_OOP06.Part02
{
    internal class StandardTicket:Ticket
    {
        public StandardTicket(string movieName, decimal price,string seat) : base(movieName, price)
        {
            Seat = seat;
        }

        public string Seat { get; set; }

        public override decimal PriceAfterTax() => Price * 1.14m;
        public override string ToString()
        {
            return $"[Ticket #{TicketID}] {MovieName} | {this.GetType().Name} | Seat:{Seat} | Price:{Price:F2} EGP | Final:{PriceAfterTax():F2} EGP ";
        }
        
    }
}
