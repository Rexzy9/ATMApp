using ATMApp.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace ATMApp.App
{
    internal class Entry
    {
        static void Main(string[] args)
        {
            AppScreen.Welcome();
            ATMApp atmApp = new ATMApp();

            atmApp.CheckUserCardNumAndPassword();

            Utility.PressEnterToContinue();
        }
    }
}
