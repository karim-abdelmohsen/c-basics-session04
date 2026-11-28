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

    }
}
