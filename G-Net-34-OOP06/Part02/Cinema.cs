using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_OOP06.Part02
{
    internal partial class Cinema
    {
        private List<Ticket>_tickets = new List<Ticket>();
        private Projector projector=new Projector();
        public void AddTicket(Ticket ticket)
        {
            if (ticket != null)
                _tickets.Add(ticket);
        }
        public void BookTicketById(int id)
        {
            var ticket = _tickets.Find(t => t.TicketID == id);
            if (ticket != null)
                ticket.BookTicket();
            else
                Console.WriteLine($"[Ticket #{id}] not found !");
        }
        public void OpenCinema()
        {
            Console.WriteLine("=======Cinema Opened=======");
            projector.TurnON();
        }
        public void ClosedCinema()
        {
            Console.WriteLine("=======Cinema Closed=======");
            projector.TurnOOF();
        }
    }
}
