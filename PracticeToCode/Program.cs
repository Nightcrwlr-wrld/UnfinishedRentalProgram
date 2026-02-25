/*
 * Patrick Mlambo
 * 2028228480
 * 25 Feb 2026
 * EmailAddressGenerator
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeToCode
{
    class Program
    {
        static void Main(string[] args)
        {
            //Display welcome msg + price list to user
            Console.WriteLine("--- WELCOME TO NORTH RENTAL CARS---");
            Console.WriteLine("Below is the tier list of cars and rental price");
            Console.WriteLine("Economy - $39    Intermediate - $49     Full Size - $59      Sport - $69"   );

            //Line Break
            Console.WriteLine();

            //Allow user to pick car class(tier)
            Console.Write("Please pick car class (enter as amount only no symbols): ");
            string tier = Console.ReadLine();
            int carClass = int.Parse(tier);

            //Line Break
            Console.WriteLine();

            //nightcrw!r

            //Prompt user for rental period
            Console.Write("Enter number of rental days: ");
            string rentalDays = Console.ReadLine();
            int period = int.Parse(rentalDays);

            //Line Break
            Console.WriteLine();

            //Multiply tier by rentalDays to get amount due
            Console.WriteLine("Total amount due by you is: " + "$"  + carClass * period);

            //Line Break
            Console.WriteLine();

            //End program
            Console.WriteLine("Enter any key to exit...");
            Console.ReadKey();


            /*Console.WriteLine("Press any key to see amount due : ");
            string amountDue = Console.ReadLine();
            int amountDueNow = int.Parse(amountDue);*/
            
            


        }
    }
}
