using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_OOP06.Part02.Extenstion
{
    internal static class TicketExtention
    {
        public static string GetReceipt(this Ticket ticket)
        {
            return $@" ========== RECEIPT ==========
  Movie    : {ticket.MovieName}
  Type     : {ticket.GetType().Name}
  Price    : {ticket.Price}
  Final    : {ticket.PriceAfterTax():F2}
  Status   : {(ticket.IsBooked ? "Booked" : "Not Booked")}
  =============================";
        }
        public static decimal CalculateTotalRevenue(this Ticket[] tickets)
        {
            decimal totalRevenue = 0;
            foreach(var t in tickets)
            {
                if (t.IsBooked)
                    totalRevenue += t.PriceAfterTax();
            }
            return totalRevenue;
        }

    }
}
