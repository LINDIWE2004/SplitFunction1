using System;
using static System.Console;

namespace SplitFunction1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] keywords = { "software", "web", "array", "oop", "debugging" };

            string[] response = {"Software development is the process of designing, building, testing, and maintaining software applications.",
                "Web development focuses on building websites and web applications using technologies like HTML, CSS, JavaScript, and backend languages.",
                "An array is a data structure that stores multiple values of the same type in a single variable.",
                "OOP stands for Object-Oriented Programming. It uses concepts like classes, objects, inheritance, polymorphism, abstraction, and encapsulation.",
                "Debugging is the process of identifying and fixing errors or bugs in a program."};

            while (true)
            {

                WriteLine("Ask any question related to Software Development");
                Write("User: ");
                string questions = ReadLine().ToLower();

                if (questions == "exit")
                {
                    WriteLine("Goodbyes");
                    break;
                }

                string[] splitted = questions.Split(',');

                bool found = false;

                foreach (string s in splitted)
                {
                    for (int i = 0; i < keywords.Length; i++)
                    {
                        if (s == keywords[i]) 
                        {
                            WriteLine($"ChatBot: {response[i]}");
                        }
                    }
                }


                if (!found)
                {
                    WriteLine("Rephrase or ask any software development question");
                }
            }
        }
    }
}