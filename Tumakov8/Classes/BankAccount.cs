using System;
using System.Collections.Generic;
using Tumakov8.Enums;

namespace Tumakov8.Classes
{
    internal class BankAccount
    {
        private static int lastAccNum = 1;
        private int accNum;
        private double balance;
        private BankAcc accType;
        private Queue<BankTransaction> bankTransactions; //9.2
        public BankAccount(double balance, BankAcc accType)
        {
            accNum = GenerateAccNum();
            this.balance = balance;
        }
        public BankAccount(double balance)
        {
            accNum = GenerateAccNum();
            this.balance = balance;
        }
        public BankAccount(BankAcc accType)
        {
            accNum = GenerateAccNum();
            this.accType = accType;
        }

        public static int GenerateAccNum()
        {
            return lastAccNum++;
        }

        public static void AddMoney(double money, ref BankAccount bankAcc)
        {
            bankAcc.balance += money;
            Console.WriteLine($"\nБаланс: {bankAcc.balance} р.");
        }

        public static void GetMoney(int sum, ref BankAccount bankAcc)
        {
            if (sum > 0 &&  sum <= bankAcc.balance)
            {
                bankAcc.balance -= sum;
                Console.WriteLine($"\nВы сняли {sum} р.");
            }
            else
            {
                Console.WriteLine("Недостаточно средств!");
            }
        }

        public static void TransferMoney(ref BankAccount bankAcc1, ref BankAccount bankAcc2, int money)
        {
            if (money > 0 && money <= bankAcc1.balance)
            {
                bankAcc1.balance = bankAcc1.balance - money;
                bankAcc2.balance = bankAcc2.balance + money;
                Console.WriteLine($"\nВы перевели {money} рублей");
            }
            else
            {
                Console.WriteLine("Недостаточно средств");
            }
        }

        public void PrintInfo()
        {
            Console.WriteLine($"\nНомер счета: {accNum} \nТип счёта: {accType} \nБаланс: {balance} р.");
        }
    }
}
