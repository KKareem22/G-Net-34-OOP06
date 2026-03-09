using G_Net_34_OOP06.Part02;
using G_Net_34_OOP06.Part02.Extenstion;

namespace G_Net_34_OOP06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01
            #region Q01
            //What is abstraction in OOP?
            //Abstraction is the process of exposing only what the user needs and hiding how it is implemented.

            //How is it different from encapsulation?
            //1)Main Focus   :Abstraction->What an object does  | Encapsulation->	How data is protected.
            //2)Hides     :Abstraction->Implementation complexity | Encapsulation->  Internal state / data.
            //3)Tools   :Abstraction->Interface, Abstract class   | Encapsulation->  Access modifiers, Properties.
            //4)Level   :Abstraction->Design level   | Encapsulation->Implementation level.

            //Give a real-world example (not from the session) that shows the difference between the two?

            //Example:When you stand in front of the coffee machine, you find in front of you one 'button' labeled 'Espresso'. that is Abstraction

            //The machine has a sturdy outer cover. You cannot touch it or the heater with your hand directly while it is operating. that is Encapsulation


            //The difference between them in the example:

            //Encapsulation->If the machine breaks down and the technician repairs it, he deals with Encapsulation (opens the cover, checks the wires, changes the internal parts).

            //Abstraction ->As for you, as a user requesting morning coffee, you are dealing with Abstraction (you press a button, you receive your cup).
            #endregion
            #region Q02
            //What is the difference between an abstract class and an interface? Give at least four differences. When would you choose one over the other?
            /*
             * 
             * 1)Interface:Defines roles and capabilities |Abstract class:  Defines identity & shared behavior
             *2) Fields/Variables
             *Interface : Cannot contain instance fields (state); usually only constants or static properties. 
             *|Abstract class :Can contain fields (state), constants, and constructors.
             * 3)Access Modifiers
             * Interdace:Members are typically public by default
             * |Abstract class:Can have private, protected, internal
             * 4)Relationship
             * Interface:Represents a "can-do" or "has-a capability" relationship.
             * |Abstract class:Represents an "is-a" relationship (e.g., a Dog is an Animal).
             */
            /*
             *1)Multiple inheritance needed :Using Interface.
             *2)Loose coupling / extensibility :Using Interface.
             *3)Represents a capability :Using Interface.
             *4)Has constructors / fields :Using Abstract class.
             *Shared implementation required :Using Abstract class.
             *Represents an "is-a" hierarchy :Using Abstract class.
             */
            #endregion
            #region Q03
            #region a
            //a) Can you write: Appliance a = new Appliance("LG"); ? Why or why not?
            //No because is abstract class.
            #endregion
            #region b
            //b) What is the difference between the three methods: PowerConsumption(), Status(), and Label()? Why did the designer make each one abstract, virtual, or concrete?
            //PowerConsumption():Is abstract Method  |Because he does not care about the body and wants the child to write the body himself, and it's mandatory.
            //Status():Is a virtual Method:He made it optional so that if any child wants to override it, it would be optional.
            //Lable() :Is concrete Method :Because he don't want child to override or implentation it because it Normal method.
            #endregion
            #region c
            //c) If you call Status() on a Toaster object, what will it return? Why ?
            //"Standby" :Because he didn't do an override on the status function in what will be returned from the parent
            #endregion
            #endregion
            #region Q04
            #region a
            //a) What is a partial class? Why would a developer split Calculator into two files?
            //A partial class allows you to split a single class definition across multiple files — the compiler merges them into one class.
            //Organize and Split properties, methods, events into separate files

            #endregion
            #region b
            //b) What is a partial method? What happens if the OnCalculated() implementation in Calculator.Logging.cs is deleted — will the code still compile? Why?
            //Answer:
            //A partial method is declared in one part of a partial class and optionally implemented in another part.
            //Yes will the code still compileوIf you don't implement the partial method, the compiler removes the call entirely — no error, no overhead

            #endregion
            #region c
            //c) What is an extension method? What are the three rules for writing one?
            //Answer:
            //An extension method lets you add new methods to an existing type without modifying its source code, without inheritance, and without recompiling.
            //[1] Static Class   [2]Static Method     [3]:this on 1st param.
            #endregion
            #region d
            //d) What will the following code print?
            //"$20.00"
            #endregion
            #endregion
            #endregion
            #region Part02
            //Ticket[] tickets =
            //{
            //    new StandardTicket("Inception",80m,"A5"),
            //    new VIPTicket("Avengers",200m,true),
            //    new IMAXTicket("Dune",100m,true)            
            //};


            //foreach (var ticket in tickets)
            //{
            //    ticket.BookTicket();
            //}

            //Cinema cinema = new Cinema();
            //cinema.OpenCinema();
            

            //foreach (var ticket1 in tickets)
            //{
            //    cinema.AddTicket(ticket1);
            //}
            //Console.WriteLine("\n");
            //cinema.PrintAll();
            //Console.WriteLine("\n");

            //cinema.ShowingStatistics();
            //Console.WriteLine();
            //Console.WriteLine("=======Extension Method: Receipt =======");
            //Console.WriteLine($"{tickets[1].GetReceipt()}");
            //Console.WriteLine();
            //Console.WriteLine("=======Extension Method: Total Revenue=======");
            //Console.WriteLine($" Total Revenue ={tickets.CalculateTotalRevenue()}");
            //Console.WriteLine();
            //cinema.ClosedCinema();
            //Console.ReadLine();
            #endregion
        }
    }
}
