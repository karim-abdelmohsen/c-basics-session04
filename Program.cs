using Microsoft.Extensions.Options;
using System.Drawing;
using System.Numerics;
using System.Reflection;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace c_basics_session04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question(1)
            /* 1- Create a one - dimensional array 
             double[] prices with the values 25.5, 40.0, 33.75.Print
             the second price(index 1).
            */
            //double[] prices = { 25.5, 40.0, 33.75 };
            //Console.WriteLine(prices[1]);   
            #endregion
            #region Question(2)
            /* 2- Create a 2x2 multidimensional array int[,] shelfCopies 
            where shelf 0 has 3, 5 copies and
            shelf 1 has 1, 4 copies.Print the number of copies on shelf 1, slot 0.
            */
            //int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
            //Console.WriteLine(shelfCopies[1, 0]);   
            #endregion
            #region Question(3)
            /* 3-Write a method called PrintWelcomeMessage that takes no parameters and prints 
            "Welcome to the Library!".Call it from Main.
            */
            //LibraryMethods.PrintWelcomeMessage();
            #endregion
            #region Question(4)
            /* 4- Write a method PrintBookTitle(string title) that 
              prints "Book title: " + title.Call it with "Clean Code".
            */
            //LibraryMethods.PrintBookTitle("Clean Code");
            #endregion
            #region Question(5)
            /* 5- Write a method AddBonusPages(int pages) that adds 50 to pages. 
             Call it with a variable
             int pages = 400; and print pages afterward.
             What do you expect to see, and why? 
            */
            //int pages = 400;
            //LibraryMethods.AddBonusPages(pages);
            //Console.WriteLine(pages);
            /* Expected: 400
              Why: int is a value type, so the method receives a COPY of pages.
              Changing the copy doesn't affect the original variable.
            */
            #endregion
            #region Question(6)
            /* 6- Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0].
           Call it with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward.
           What do you expect to see, and why?
            */
            //double[] prices2 = { 25.5, 40.0 };
            //LibraryMethods.ApplyDiscount(prices2);
            //Console.WriteLine(prices2[0]);  
            /* Expected: 20.5
             Why: arrays are reference types, so the method receives a copy of the
             REFERENCE, which still points to the same array in memory.
             Modifying an element changes the original array.
            */
            #endregion
            #region Question(7)
            /* 7- Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref. 
             Call it and print pages afterward.
             How is the result different from question 5 ?
            */
            //int pages2 = 400;
            //LibraryMethods.AddBonusPagesByRef(ref pages2);
            //Console.WriteLine(pages2);  
            /* 
             450
             Difference from Q5: with ref, the method works on the original variable
             itself (not a copy), so the change is visible: 450 instead of 400.
            */
            #endregion
            #region Question(8)
            /* 8- Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a
            new array { 10.0, 12.5, 15.0 }.Call it with your prices array and print prices.Length
            afterward.
            */
            //double[] prices3 = { 25.5, 40.0 };
            //LibraryMethods.ReplaceArray(ref prices3);
            //Console.WriteLine(prices3.Length); 
            #endregion
            #region Question(9)
            /* 9- Write a method bool TryGetPrice(string title, out double price) that returns true and 
            sets price to 25.5 if title is "Clean Code", otherwise returns false and sets price 
            to 0.Call it 1 and print the price if found
            Write a method PrintBookInfo(string title, int pages = 300) where pages is optional.Call
            it once with only a title, and once passing both a title and pages.
            */
            //if (LibraryMethods.TryGetPrice("Clean Code", out double price))
            //{
            //    Console.WriteLine(price);  
            //}
            #endregion
            #region Question(10)
            /* 10- Using the PrintBookInfo method from the question above, call it by naming the
            parameters, passing pages before title.
            */
            //LibraryMethods.PrintBookInfo("Clean Code");        
            //LibraryMethods.PrintBookInfo("Clean Code", 464);  
            #endregion
            #region Question(11)
            /* 11- Using the PrintBookInfo method from the question above, call it by naming the
            parameters, passing pages before title.
            */
            //LibraryMethods.PrintBookInfo(pages: 464, title: "Clean Code");
            #endregion
            #region Question(12)
            /* 12- Write a method PrintAllTitles(params string[] titles) 
            that prints each title on its own line. 
            Call it with three book titles.
            */
            LibraryMethods.PrintAllTitles("Clean Code", "The Pragmatic Programmer", "Refactoring");
            #endregion
}
    }
}
