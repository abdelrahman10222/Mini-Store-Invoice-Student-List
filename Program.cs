using System;
using System.Reflection.Metadata;

namespace Task2;

internal class Program
{
    static void Main(string[] args)
    {
        #region Part 1: Store Invoice (Variables, const, Input/Output & Numeric Formatting)
         const decimal SmallItemPrice = 25m;
             const decimal LargeItemPrice = 35m;
             const decimal TaxRate        = 0.14m;

         Console.WriteLine("inter your name:");
      string Costumer_Name = Console.ReadLine();

         Console.WriteLine("inter num of small items:");

         string small = Console.ReadLine();

         if (int.TryParse(small, out int Num_Of_Small_Items) && Num_Of_Small_Items>=0)
         {

             Console.WriteLine("num of small items is:" + Num_Of_Small_Items);


         }
         else { Console.WriteLine("invalid value"); return; }

         Console.WriteLine("inter num of large items:");
         string large = Console.ReadLine();
         if (int.TryParse(large, out int Num_Of_Large_Items) && Num_Of_Small_Items >= 0)
         {

             Console.WriteLine($"num of large items is:{Num_Of_Large_Items}");

         }
         else { Console.WriteLine("invalid value"); return; }

         decimal SubTotal = SmallItemPrice * Num_Of_Small_Items + LargeItemPrice * Num_Of_Large_Items;
         decimal ApplyTax = SubTotal * TaxRate;
         decimal FinalTotal = SubTotal + ApplyTax;
         Console.WriteLine("hello" +" "+ Costumer_Name);
        Console.WriteLine($"your sub total is:{SubTotal:C2}");
         Console.WriteLine($"Applying taxes:{ApplyTax:C2}");
        Console.WriteLine($"The final total is:{FinalTotal:C2}"); 
        Console.WriteLine("---------------------------------------------------------------------------");
        #endregion

        #region Part 2: Student List (List<T> Methods)
        List <string> student = new List<string> (); // or new()
        student.Add("Abdo");
        student.Add("Hisham");
        student.Add("Ali");

        student.Insert(1, "Ahmed");

        student.Remove("Ali");
        student.Sort();
        string result = String.Join(" ", student);
        Console.WriteLine(result);
        Console.WriteLine(student.Count());
        Console.WriteLine("-----------------------------------------------------------");
        #endregion

        #region Optional Bonus (Dictionary)
        Dictionary<int , string> StudentInfo = new Dictionary<int , string>();
        StudentInfo.Add(101, "Ali");
        StudentInfo.Add(102, "Abdo");
        StudentInfo.Add(103, "Ahmed");
        Console.WriteLine("inter the student ID:");
        int ID = int.Parse(Console.ReadLine());
        if (StudentInfo.ContainsKey(ID))
        {

            Console.WriteLine($"The name of the student is {StudentInfo[ID]}");

        }
        else { Console.WriteLine("there is no student with this ID"); }

        #endregion 

    }
}
