using System;
using System.IO;

namespace WalletApplication
{
    class Wallet
    {
        private double _balance;
        private string _userName;
        private string _filePath = "users.txt";

        public Wallet(string userName, string filePath)
        {
            _userName = userName;
            _filePath = filePath;

            string[] lines = File.ReadAllLines(_filePath);
            foreach (string line in lines)
            {
                if (line.Contains(_userName))
                {
                    string[] field = line.Split(", ");
                    _balance = double.Parse(field[6]);
                }
            }
        }

        public void Fundwallet()
        {
            double fundAmount = 0;
            do
            {
                Console.Write("Enter the amount to be funded: ");
                Console.WriteLine();

                fundAmount = double.Parse(Console.ReadLine());

                if (fundAmount < 0)
                {
                    Console.WriteLine("Amount must be greater than 0!");
                }
                else
                {
                    _balance += fundAmount;

                    string[] lines = File.ReadAllLines(_filePath);
                    for (int i = 0; i < lines.Length; i++)
                    {
                        if (lines[i].Contains(_userName))
                        {
                            string[] fields = lines[i].Split(", ");
                            fields[6] = _balance.ToString();
                            string updatedLine = String.Join(", ", fields);
                            lines[i] = updatedLine;
                            break;
                        }
                    }

                    File.WriteAllLines(_filePath, lines);

                    Console.WriteLine($"Wallet funded successfully. Your balance is {_balance}");
                }
            } while (fundAmount < 0);
        }

        public void Payout()
        {
            double payoutAmount = 0;
            do
            {
                Console.Write("Enter amount to payout: ");
                Console.WriteLine();

                payoutAmount = double.Parse(Console.ReadLine());

                if (payoutAmount < 0)
                {
                    Console.WriteLine("Amount must be greater than 0");
                }
                else if (payoutAmount > _balance)
                {
                    Console.WriteLine("Insufficient funds!");
                }
                else
                {
                    _balance -= payoutAmount;

                    string[] lines = File.ReadAllLines(_filePath);
                    for (int i = 0; i < lines.Length; i++)
                    {
                        if (lines[i].Contains(_userName))
                        {
                            string[] fields = lines[i].Split(", ");
                            fields[6] = _balance.ToString();
                            string updatedLine = String.Join(", ", fields);
                            lines[i] = updatedLine;
                            break;
                        }
                    }

                    File.WriteAllLines(_filePath, lines);

                    Console.WriteLine($"Amount withdrawn successfully. Your balance is {_balance}");
                }
            } while (payoutAmount < 0 || payoutAmount > _balance);
        }

        public void CheckBalance()
        {
            Console.WriteLine($"Your balance is {_balance}");
        }
    }
}
