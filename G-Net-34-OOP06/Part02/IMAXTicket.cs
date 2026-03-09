using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_OOP06.Part02
{
    internal class IMAXTicket : Ticket
    {
        public IMAXTicket(string movieName, decimal price,bool is3d) : base(movieName, price)
        {
            IS3D = is3d;

        }

        public bool IS3D { get; set; }
        private const decimal Tax3D = 30m;
        public override decimal PriceAfterTax() =>IS3D? (Price + Tax3D) * 1.14m:Price*1.14m;
        
        public override string ToString()
        {
            return $"[Ticket #{TicketID}] {MovieName} | {this.GetType().Name} | IMAX 3D :{(IS3D ? "Yes" : "No")} | Price :{Price+Tax3D} | Final:{PriceAfterTax()} EGP";
        }

    }
}
