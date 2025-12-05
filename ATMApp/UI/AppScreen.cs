using System;
using System.Collections.Generic;
using System.Text;

namespace ATMApp.UI
{
    public static class AppScreen
    {
        internal static void Welcome()
        {
            Console.Clear();
            Console.Title = "My ATM App";
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n\n-----------------Hello World!-----------------\n\n");
            Console.WriteLine("Please insert your ATM card");
            Console.WriteLine("Note: Actual ATM machine will accept and validate " +
                "a physical ATM card, read the card number and validate it ");
            Utility.PressEnterToContinue();
        }

        
    }
}
