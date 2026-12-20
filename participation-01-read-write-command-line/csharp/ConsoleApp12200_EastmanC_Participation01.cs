using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace ConsoleApp12200_EastmanC_Participation01
{
    internal class Program
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Cayden's State Capital Lookup App");// Title text
            Console.WriteLine();//Spacing

            Console.Write("Please enter a state and I will return the capital (x to exit): ");//Writes to the user
            string userinput = Console.ReadLine();//user input


            Dictionary<string, string> stateCapDict = new Dictionary<string, string>();//creates a dictionary
            
            StreamReader reader = new StreamReader("statecaps.txt");//finds the file to read
            //
            while (!reader.EndOfStream)//loop to go line by line reading, end of stream is the end of the line
            {
                string line = reader.ReadLine();//reads the current line
                string[] tempstatecaps = line.Split(',');//gets rid of extra spacing
                string state = tempstatecaps[0];//takes the first word, our key pair
                string captical = tempstatecaps[1];//take our second word, our value pair
                stateCapDict.Add(state.ToUpper(), captical.ToUpper());//this adds our key value pair and capatilizes them
            }

            //
            reader.Close();//closes reader
            while (userinput.ToLower() != "x")//loop while the user input isn't "x" it writes out our key value pair
            {
                if (stateCapDict.TryGetValue(userinput.ToUpper(), out string cap))//if the user input matches the txt file it writes out the state and capital
                {
                    Console.WriteLine();//blank spacing
                    Console.WriteLine($"State: {userinput}");//writes user input
                    Console.WriteLine($"Capital: {cap}");//grabs matching value pair capital and writes it
                    Console.WriteLine();//blank spacing
                }
                else//what happens when the user input doesn't match the database
                {
                    Console.WriteLine($"Could not find {userinput} in the database");//error message
                    Console.WriteLine();//blank spacing
                }

                Console.Write("Please enter a state and I will return the capital (x to exit): ");//starts the next loop input
                userinput = Console.ReadLine();//user input
            }
        }
    }
}
