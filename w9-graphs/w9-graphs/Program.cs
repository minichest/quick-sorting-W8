using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static w9_graphs.exercises;
using static w9_graphs.largestNumbers;

namespace w9_graphs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] credits = new int[] { 50, 25, 10, 5, 1 };
            
            int number = exercises.MinExercises(42, credits);
            Console.WriteLine("Number selected: " + number);

            int number2 = exercises.MinExercises(65, credits);
            Console.WriteLine("Number selected: " + number2);

            int number3 = exercises.MinExercises(30, credits);
            Console.WriteLine("Number selected: " + number3);

            int number4 = exercises.MinExercises(0, credits);
            Console.WriteLine("Number selected: " + number4);

            // largest possible number
            int[] numeros = new int[] { 0, 1, 4, 5, 8, 6, 5, 0, 5, 1 };
            long number5 = largestNumbers.LargestNumber(numeros);
            Console.WriteLine("\nLargest number: " + number5);

            // graphs

            var home = new GraphNode<string>("Home");
            var busStop = new GraphNode<string>("BusStop");

            home.AddEdge(busStop);

            Console.WriteLine("Route from Home to School: " + string.Join(" ", home.GetAdjList()));

            // graph part 2
            Graph<string> map = new Graph<string>();
            map.AddNode("Home");
            map.GetNodeByID("Home");
            map.GetNodeByID("Library");
        }
    }
}
