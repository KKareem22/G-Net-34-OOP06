using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_OOP06.Part02
{
    internal class VIPTicket:Ticket
    {
        public bool LoungeAccess { get; set; }
        public VIPTicket(string movieName, decimal price, bool loungeAccess) : base(movieName, price)
        {
            LoungeAccess = loungeAccess;
        }
        public decimal ServiceFee = 50m;
         
        public override string ToString()
        {
            return $"[Ticket #{TicketID}] {MovieName} | {this.GetType().Name} | Lounge Access : {(LoungeAccess ? "Yes" : "No")} | ServiceFee :{ServiceFee:F2} EGP |Price :{Price} EGP | Final:{PriceAfterTax()} EGP";
        }

        public override decimal PriceAfterTax() =>LoungeAccess? (Price+50m) * 1.14m:Price*1.14m;


        public override void PrintInfo()
        {
            string status = IsBooked ? "Yes" : "No";
            Console.WriteLine($@"{ToString()} |
Booked : {status}");
        }
        
    }
}
