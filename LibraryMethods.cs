using System;
using System.Collections.Generic;
using System.Text;

namespace c_basics_session04
{
    internal class LibraryMethods
    {
        #region Question(3)
        // Q3
        public static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }
        #endregion
        #region Question(4)
        // Q4 
        public static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }
        #endregion
        #region Question(5)
        // Q5
        public static void AddBonusPages(int pages)
        {
            pages += 50;
        }
        #endregion
        #region Question(6)
        // Q6
        public static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }
        #endregion
        #region Question(7)
        // Q7
        public static void AddBonusPagesByRef(ref int pages)
        {
            pages += 50;
        }

        #endregion
        #region Question(8)
        // Q8
        public static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }
        #endregion
        #region Question(9)
        // Q9
        public static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }
            price = 0;
            return false;
        }
        #endregion
        #region Question(10 - 11)
        // Q10,11
        public static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine($"Title: {title}, Pages: {pages}");
        }
        #endregion
        #region Question(12)
        // Q12
        public static void PrintAllTitles(params string[] titles)
        {
            foreach (string t in titles)
            {
                Console.WriteLine(t);
            }
        #endregion
        }
    }
}
