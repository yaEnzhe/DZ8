using System;
using Tumakov8.Classes;
using static Tumakov8.Classes.Song;
using static Tumakov8.Enums.BankAcc;
using static Tumakov8.Classes.BankAccount2;
namespace Tumakov8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //9.1
            Console.WriteLine("9.1");
            BankAccount bankAcc1 = new BankAccount(CurrentAcc);
            BankAccount bankAcc2 = new BankAccount(100, CurrentAcc);
            BankAccount bankAcc3 = new BankAccount(200);
            bankAcc1.PrintInfo();
            bankAcc2.PrintInfo(); 
            bankAcc3.PrintInfo();

            //9.2
            Console.WriteLine("\n9.2");
            BankAccount2 bankAcc4 = new BankAccount2(50, CurrentAcc);
            BankAccount2 bankAcc5 = new BankAccount2(100, CurrentAcc);
            BankAccount2 bankAcc6 = new BankAccount2(200, CurrentAcc);
            bankAcc4.PrintInfo();
            bankAcc5.PrintInfo();
            bankAcc6.PrintInfo();
            AddMoney2(100, ref bankAcc4);
            GetMoney2(50, ref bankAcc4);
            Console.WriteLine("\nBankTransactions:");
            foreach (var bankTransaction in BankAccount2.bankTransactions)
            {
                Console.WriteLine($"{Convert.ToString(bankTransaction.dateTime)}, {bankTransaction.money}");
            }

            //9.3
            Console.WriteLine("\n9.3");


            //9.1 dz
            Console.WriteLine("\n9.1 dz");
            Song mySong = new Song();
            PrintInfo(mySong);
            Song song1 = new Song("Водопадом", "Григорий Лепс");
            Song song2 = new Song("Рюмка водки на столе", "Григорий Лепс", song1);
            Song song3 = new Song("Снег", "Филипп Киркоров", song2);
            Song song4 = new Song("Вера", "Валерий Меладзе", song3);
            Song[] songs = new Song[] { song1, song2, song3, song4 };
            for (int i = 0; i < songs.Length; i++)
            {
                PrintInfo(songs[i]);
            }

            Console.ReadKey();
        }
    }
}
