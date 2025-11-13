using System;
using System.Collections.Generic;
using Tumakov8.Enums;

namespace Tumakov8.Classes
{
    internal class BankAccount2
    {
        private static int lastAccNum = 1;
        private int accNum;
        private double balance;
        private BankAcc accType;
        public static Queue<BankTransaction> bankTransactions = new Queue<BankTransaction>();
        public BankAccount2(double balance, BankAcc accType)
        {
            accNum = GenerateAccNum();
            this.balance = balance;
        }
        public BankAccount2(double balance)
        {
            accNum = GenerateAccNum();
            this.balance = balance;
        }
        public BankAccount2(BankAcc accType)
        {
            accNum = GenerateAccNum();
            this.accType = accType;
        }

        private static int GenerateAccNum()
        {
            return lastAccNum++;
        }

        public static void AddMoney2(double money, ref BankAccount2 bankAcc)
        {
            bankAcc.balance += money;
            Console.WriteLine($"Вы положили деньги на счёт {bankAcc.accNum} \nБаланс: {bankAcc.balance} р.");
            BankTransaction bankTransaction = new BankTransaction(money);
            bankTransactions.Enqueue(bankTransaction);
        }

        public static void GetMoney2(int sum, ref BankAccount2 bankAcc)
        {
            if (sum > 0 && sum <= bankAcc.balance)
            {
                bankAcc.balance -= sum;
                Console.WriteLine($"\nВы сняли {sum} р. со счёта {bankAcc.accNum}");
                Console.WriteLine($"Баланс: {bankAcc.balance} р.");
                BankTransaction bankTransaction = new BankTransaction(sum);
                bankTransactions.Enqueue(bankTransaction);
            }
            else
            {
                Console.WriteLine("Недостаточно средств!");
            }
        }

        public static void TransferMoney2(ref BankAccount2 bankAcc1, ref BankAccount2 bankAcc2, int money)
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

