
using System;

namespace Tumakov8.Classes
{
    internal class BankTransaction
    {
        public readonly double money;
        public readonly DateTime dateTime;
        public BankTransaction(double money)
        {
            dateTime = DateTime.Now;
            this.money = money;

        }
    }
}
