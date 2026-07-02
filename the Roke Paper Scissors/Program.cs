using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace the_Roke_Paper_Scissors
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int number2 = 0; int x = 0; int y = 0;
            Random rnd = new Random();
            Console.WriteLine("welcome to ROKE PAPER SCISSORS game  ");

            while (y == 0)
            {
                Console.WriteLine("pleese enter a number frome 1 to 3");
                Console.WriteLine("1 -Roke");
                Console.WriteLine("2 -paper");
                Console.WriteLine("3 -scissors");
                string number1 = (Console.ReadLine());
                bool ok1 = int.TryParse(number1, out number2);
                if (ok1 == false)
                {
                    Console.WriteLine("Unavailable answer");
                    continue;
                }

                if (number2 != 1 && number2 != 2 && number2 != 3)
                {
                    Console.WriteLine("Unavailable answer");
                    continue;
                }
                x = rnd.Next(1, 4);



                if (number2 == 1 && x == 2)// בדיקה במידה והמשתמש בחר אבן  
                {
                    Console.WriteLine("The computer won");
                    Console.WriteLine("The computer choce is: paper");

                }
                else if (number2 == 1 && x == 3)
                {
                    Console.WriteLine("you won");
                    Console.WriteLine("The computer choce is:scissors ");

                }
                else if (number2 == 1 && x == 1)
                {
                    Console.WriteLine("its a tie");
                    Console.WriteLine("The computer choce is:roke ");

                }


                else if (number2 == 2 && x == 1)// בדיקה במקרה והמשתמש בחר נייר 
                {
                    Console.WriteLine("you won");
                    Console.WriteLine("The computer choce is:roke ");

                }
                else if (number2 == 2 && x == 2)
                {
                    Console.WriteLine("its a tie");
                    Console.WriteLine("The computer choce is: paper");

                }
                else if (number2 == 2 && x == 3)
                {
                    Console.WriteLine("The computer won");
                    Console.WriteLine("The computer choce is:scissors ");

                }



                else if (number2 == 3 && x == 1)// בדיקה במידה והמשתמש בחר מספריים 
                {
                    Console.WriteLine("The computer won");
                    Console.WriteLine("The computer choce is:roke ");

                }
                else if (number2 == 3 && x == 2)
                {
                    Console.WriteLine("you won");
                    Console.WriteLine("The computer choce is: paper");
                    ;
                }
                else //(number2 == 3 && x == 3)
                {
                    Console.WriteLine("its a tie");
                    Console.WriteLine("The computer choce is:scissors ");

                }
                Console.WriteLine("Play again? Enter 0  ");
                y = int.Parse(Console.ReadLine());
            }
        }
    }

}

