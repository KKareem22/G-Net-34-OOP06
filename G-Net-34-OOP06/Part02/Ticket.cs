using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_OOP06.Part02
{
    internal abstract class Ticket
    {
        private string _movieName;
        private decimal _price;
        public int TicketID { get; }
        private static int _ticketCounter = 0;

        protected Ticket(string movieName, decimal price)
        {
            MovieName = movieName;
            Price = price;
            _ticketCounter++;
            TicketID = _ticketCounter;
        }

        public string MovieName
        {
            get { return _movieName; }
            set
            {
                if(!string.IsNullOrWhiteSpace(value))
                    _movieName = value;
            }
        }
        public decimal Price
        {
            get { return _price; }
            set
            {
                if(value>=0)
                    _price = value;
            }
        }
        public abstract decimal PriceAfterTax();
        public bool IsBooked { get; private set; }
        public void BookTicket()
        {
            if (IsBooked)
                return;
            else
                IsBooked = true;
        }
        public void CancleBookTicket()
        {
            if (!IsBooked)
                return;
            else
                IsBooked= false;
        }
        public override string ToString()
        {
            return  $"[Ticket #{TicketID}]|Movie: {MovieName}| Price: {Price:F2} EGP| Final: {PriceAfterTax():F2} EGP";
        }
        public virtual void PrintInfo()//virtual method
        {
            string status = IsBooked ? "Yes" : "No";
            Console.WriteLine($"{ToString()} |Booked : {status}");
        }

    }
}
