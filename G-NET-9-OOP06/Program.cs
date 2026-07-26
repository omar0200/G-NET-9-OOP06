using G_NET_9_OOP06.Classes;
using G_NET_9_OOP06.PartialClasses;

namespace G_NET_9_OOP06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 
            //Abstraction is hiding the implementation details and showing only the functionality to the user.
            //encapsulation is wrapping variables and data , meanwhile abstraction is hiding the implementation details and showing only the functionality to the user.

            //when i do {private int x} it means that the variable x is only accessible within the class it is defined in
            //when i do abstract class and do some methods and implement it and there are childern of this class, then i can use the methods of the abstract class in the children classes, but i cannot create an object of the abstract class itself.

            #endregion

            #region Q2
            //Interface Slogan is what do you do meanwhile abstract class is what you are.
            //1) if i need loose coupling and i want to implement multiple inheritance then i will use interface.
            //2)if i need constractor and fields i will use abstract class.
            //3)if multiple inheritance is not needed and i want to implement some methods then i will use Interface.
            //4)if Shared implementation is needed then i will use abstract class.
            #endregion

            #region Q3
            //A)No because Abstract class cannot be instantiated 

            //B)PowerConsumtuion is abstract method which needs to be implemented in child class
            //Status is virtual method which can be overridden in child class but it is not mandatory to override it.
            //Label is normal method which can be used in child class without overriding it.

            //C) It will Return StandBy because the method is virtual and it is not overridden in the child class.
            #endregion


            #region Q4 

            //A)Partial class is class which is splited into multiple files
            //it is used to organize code and make it more readable and maintainable. It is used when the class is too big and it is hard to manage it in a single file.

            //B)Partial Method is method which is splited into multiple files
            // if  Calculator.Logging.cs is deleted it will compile because the compiler will remove it

            //C)Extension Method is a special method that allows you to add new methods to an existing type
            //static method , static class , this before first parameter

            //D) $20
            #endregion

            #region Practical 
            Cinema cinema =new Cinema("Cinema 1",10 );


            cinema.Open();


            StandardTicket standardTicket =
                new StandardTicket("Inception","A5",100 );


            VIPTicket vipTicket =
                new VIPTicket( "Avengers",  true, 50, 200);


            IMAXTicket imaxTicket =
                new IMAXTicket( "Dune",true, 30,150);



            standardTicket.Book();

            vipTicket.Book();

            imaxTicket.Book();



            cinema.AddTicket(
                standardTicket
            );

            cinema.AddTicket(
                vipTicket
            );

            cinema.AddTicket(
                imaxTicket
            );


            cinema.PrintAllTickets();


            Ticket[] tickets =
            {
                standardTicket,
                vipTicket,
                imaxTicket
            };


            Console.WriteLine();



            foreach (Ticket ticket in tickets)
            {
                Console.WriteLine(
                    $"{ticket.GetType().Name} " +
                    $"Final Price = " +
                    $"{ticket.CalculateFinalPrice():C}"
                );
            }



            Console.WriteLine();

            Console.WriteLine(
                standardTicket.GenerateReceipt()
            );

            decimal totalRevenue =
                tickets.CalculateTotalRevenue();


            Console.WriteLine();

            Console.WriteLine(
                $"Total Revenue: {totalRevenue:C}"
            );



            cinema.Close();
        }

        #endregion
    }
}
}
