using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_OOP06.Part02
{
    internal partial class Cinema
    {
        public void PrintAll()
        {
            Console.WriteLine("=======Print All (from Cinema.Reporting)=======");
            foreach(var t in _tickets)
            {
                t.PrintInfo();
            }
        }
        public void ShowingStatistics()
        {
            Console.WriteLine("=======Polymorphism: Final Price per Ticket =======");
            foreach (var t in _tickets)
            {
                Console.WriteLine($"{t.GetType().Name} => Final Price:{t.PriceAfterTax()}");
            }
        }
    }
}
