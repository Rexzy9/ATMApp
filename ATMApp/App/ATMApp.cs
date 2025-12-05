using ATMApp.Domain.Entities;
using ATMApp.Domain.Interfaces;
using ATMApp.UI;
using System;

namespace ATMApp.App
{
    public class ATMApp : IUserLogin 
    {
        private List<UserAccount> userAccountsList;
        private UserAccount selectedAccount;

        public void InitializeData()
        {
            userAccountsList = new List<UserAccount>()
            {
                new UserAccount {Id=1, FullName="Victor Adelowotan", AccountNumber = 123456, CardNumber = 321321, CardPin = 123123, AccountBalance = 50000.00m, Islocked=false},
                new UserAccount {Id=2, FullName="Oloropo Jones", AccountNumber = 456789, CardNumber = 654654, CardPin = 456456, AccountBalance = 4000.00m, Islocked=false},
                new UserAccount {Id=3, FullName="Deji Adelowotan", AccountNumber = 123555, CardNumber = 987987, CardPin = 789789, AccountBalance = 2000.00m, Islocked=true},
            };
        }
        public void CheckUserCardNumAndPassword()
        {
            bool isCorrectLogin = false;

            UserAccount tempUserAccount = new UserAccount();

            tempUserAccount.CardNumber = Validator.Convert<long>("your card number.");
            tempUserAccount.CardPin = Convert.ToInt32(Utility.GetSecretInput("Enter your card pin."));
        }
    }

}