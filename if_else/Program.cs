using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace if_else
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int time = 22;
            //if (time < 10)
            //{
            //    Console.WriteLine("Good morning");
            //}

            //else if (time < 20)
            //{
            //    Console.WriteLine("Good Afternoon");
            //}

            //else { Console.WriteLine("good evening"); }




            //if (age < 18)
            //{
            //    Console.WriteLine("you are not eligible to vote");
            //}

            //else { Console.WriteLine("You are not allowed to vote"); }

            //Console.WriteLine(" How are old are you?");
            //int age = Convert.ToInt32(Console.ReadLine());

            //string message = (age < 18) ? "You are eligible to vote" : "You are not eligible to vote.";


            //Console.WriteLine(message);

            //Console.WriteLine(" How old are you?");
            //int age = Convert.ToInt32(Console.ReadLine());

            //string output = (age > 15) ? "You are eligble to enter secondary school" : " You are not eligible to enter secondary school";
            //Console.WriteLine(output);

            //Console.WriteLine("Please enter your grade");
            //int score = Convert.ToInt32(Console.ReadLine());

            //string scoreCard = (score >= 90) ? "A" :
            //    (score >= 80) ? "B" :
            //    (score >= 70) ? "C" :
            //    (score >= 60) ? "D" :
            //    (score >= 50) ? "E" :
            //    "f";
            //Console.WriteLine(scoreCard);

            //Console.WriteLine("What is your Physics score?");
            //int grade = Convert.ToInt32(Console.ReadLine());

            //string gradeScore = (grade >= 90) ? "A" :
            //    (grade >= 80) ? "B" :
            //    (grade >= 70) ? "C" :
            //    (grade >= 60) ? "D" :
            //    (grade >= 50) ? "E" :
            //    "F";
            //Console.WriteLine(gradeScore);

            Console.WriteLine("How old are you");
            int Age = Convert.ToInt32(Console.ReadLine());

            String Agegroup = (Age <= 5) ? "you are a infant" :
                (Age <= 10) ? "you are a child" :
                (Age <= 15) ? " You are approaching Adulthood" :
                "You are an adult";
            Console.WriteLine(Agegroup);


        }
    }
}
