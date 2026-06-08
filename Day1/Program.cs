// Console.WriteLine("Hello, World!");

// WAP to check the number is even or odd 
using System;
using System.Collections.Generic;

// class EvenOdd
// {
//     public static void Main()
//     {
//         Console.Write($"Enter the number: ");
//         int num=Convert.ToInt32(Console.ReadLine());
//         if (num % 2 == 0)
//         {
//             Console.WriteLine($"{num} is even");
//         }
//         else
//         {
//             Console.WriteLine($"{num} is odd");
//         }
//     }
// }
class Listwork
{
    public static void Main()
    {
        List<string> strlist=new List<string> {"hi","how","are","you"};
        // Console.WriteLine(strlist);
        Console.WriteLine(String.Join(" ", strlist));
        foreach(string item in strlist)
        {
           
            Console.Write(item +" ");
        }
    }
}



