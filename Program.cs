using System;
using System.IO; // Required for file I/O

namespace FileHandlingDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            string filePath = "MyDetails.txt";

            // Step 1: Write text to file
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine("Name: John Doe");
                writer.WriteLine("Age: 25");
                writer.WriteLine("Address: 123 Main Street, Seattle, 98544");
            }

            Console.WriteLine("Details written to file successfully.\n");

            Console.ReadKey(); //keep console open

            // Step 2: Read details from file
            Console.WriteLine("Reading details from file...\n");
            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }

            Console.WriteLine("\nFile reading completed!");
        }
    }
}