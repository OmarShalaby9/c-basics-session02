using System.ComponentModel;
using System.Drawing;
using System.Dynamic;
using System.Numerics;
using System.Runtime.Intrinsics.X86;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GNet38_C_Basics01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            // Create a Book class with a Title (string) and Pages (int). Create a Book object and store it in a variable of type object.Print it.
            //Books b1 = new Books();
            //b1.Title = "The Great Gatsby";
            //b1.Pages = 180;
            //object book = b1;
            //Console.WriteLine();
            #endregion

            #region Q2
            //Using the Book class above, print the result of calling ToString(), Equals() (compare book with itself), GetHashCode(), and GetType() on book.
            //Books B1 = new Books();
            //B1.Title = "The Great Gatsby";
            //B1.Pages = 180;

            //Console.WriteLine(B1.ToString());
            //Console.WriteLine(B1.Equals(B1));
            //Console.WriteLine(B1.GetHashCode());
            //Console.WriteLine(B1.GetType());
            #endregion

            #region Q3
            //Look at the line below.Is it a compile - time error, a runtime error, or a logical error? Fix it. int pages = "464";
            // it's a compile-time error
            //int pages = 464;
            #endregion

            #region Q4
            //Write code that divides 10 by 0 inside a try block, catches the exception, prints "Cannot divide by zero", and then prints "Done" in a finally block.
            //try
            //{
            //    int x = 10;
            //    int y = 0;
            //    int result = x / y;
            //}
            //catch (DivideByZeroException)
            //{
            //    Console.WriteLine("Cannot divide by zero");
            //}
            //finally
            //{
            //    Console.WriteLine("Done");
            //}

            #endregion

            #region Q5
            //Declare an int pages = 300; then store it in a double variable without using a cast.
            //int pages = 300;
            //double pagesDouble = pages;
            //Console.WriteLine(pagesDouble);
            #endregion

            #region Q6
            //Declare a double price = 49.99; then convert it into an int using a cast.
            //double price = 49.99;
            //int priceInt = (int)price;
            //Console.WriteLine(priceInt);
            #endregion

            #region Q7
            //Given string pagesText = "464";, convert it into an int using the Convert class.
            //string pagesText = "464";
            //int pagesInt = Convert.ToInt32(pagesText);
            //Console.WriteLine(pagesInt);
            #endregion

            #region Q8
            //Given string yearText = "2023";, convert it using int.Parse().
            //Then given string badText = "abc";,use int.TryParse() to safely try converting it,
            //and print "Invalid number" if it fails
            //string yearText = "2023";
            //int yearInt = int.Parse(yearText);
            //Console.WriteLine(yearInt);
            //string badText = "abc";
            //if(int.TryParse(badText, out int badInt))
            //{
            //    Console.WriteLine(badInt);
            //}
            //else
            //{
            //    Console.WriteLine("Invalid number");
            //}
            #endregion

            #region Q9
            //Given int pages = 464;, convert it into a string using ToString() and print its type using GetType() to prove it's now a string.
            //int pages = 464;
            //string pagesString = pages.ToString();
            //Console.WriteLine(pagesString);
            //Console.WriteLine(pagesString.GetType());
            #endregion
            #region Q10
            //Declare int copies = 100;. Box it into an object variable, then unbox it back into a new int variable, and print both.
            int copies = 100;
            object obj = copies; 
            int newCopies = (int)obj;
            Console.WriteLine(obj);
            Console.WriteLine(newCopies);
            #endregion
        }
    }
}
