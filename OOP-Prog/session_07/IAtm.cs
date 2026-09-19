using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Prog.session_07
{
    public interface IAtm
    {
        //widrawal
        void Withdraw(decimal amount);
        //deposit
        void Deposit(decimal amount);
        //transfer
        void Transfer(decimal amount, IAtm targetAtm);
        //query balance
        decimal QueryBalance();
    }

    public class SacomBankAtm : IAtm
    {
        private decimal balance;
        public SacomBankAtm(decimal initialBalance)
        {
            balance = initialBalance;
        }
        public void Withdraw(decimal amount)
        {
            if (amount <= balance)
            {
                balance -= amount;
                Console.WriteLine($"Withdrawn: {amount}. New Balance: {balance}");
            }
            else
            {
                Console.WriteLine("Insufficient funds.");
            }
        }
        public void Deposit(decimal amount)
        {
            balance += amount;
            Console.WriteLine($"Deposited: {amount}. New Balance: {balance}");
        }
        public void Transfer(decimal amount, IAtm targetAtm)
        {
            if (amount <= balance)
            {
                balance -= amount;
                targetAtm.Deposit(amount);
                Console.WriteLine($"Transferred: {amount}. New Balance: {balance}");
            }
            else
            {
                Console.WriteLine("Insufficient funds for transfer.");
            }
        }
        public decimal QueryBalance()
        {
            return balance;
        }
    }

    public class VietcomBankAtm : IAtm
    {
        private decimal balance;
        public VietcomBankAtm(decimal initialBalance)
        {
            balance = initialBalance;
        }
        public void Withdraw(decimal amount)
        {
            if (amount <= balance)
            {
                balance -= amount;
                Console.WriteLine($"Withdrawn: {amount}. New Balance: {balance}");
            }
            else
            {
                Console.WriteLine("Insufficient funds.");
            }
        }
        public void Deposit(decimal amount)
        {
            balance += amount;
            Console.WriteLine($"Deposited: {amount}. New Balance: {balance}");
        }
        public void Transfer(decimal amount, IAtm targetAtm)
        {
            if (amount <= balance)
            {
                balance -= amount;
                targetAtm.Deposit(amount);
                Console.WriteLine($"Transferred: {amount}. New Balance: {balance}");
            }
            else
            {
                Console.WriteLine("Insufficient funds for transfer.");
            }
        }
        public decimal QueryBalance()
        {
            return balance;
        }
    }


    public class MyDriver
    {
        public static void Main(string[] args)
        {

            IAtm atm = null;

            atm = new SacomBankAtm(1000);
            atm.Deposit(200);
            atm.Withdraw(150);
            Console.WriteLine($"Final Balance: {atm.QueryBalance()}");

            atm = new VietcomBankAtm(500);
            atm.Deposit(300);
            atm.Withdraw(100);
            Console.WriteLine($"Final Balance: {atm.QueryBalance()}");

            //atm.Transfer(100, vietcomAtm);
        }
    }
}
