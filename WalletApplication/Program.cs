using System;
using System.IO;

namespace WalletApplication
{
    public class Program
    {
        private static readonly string filePath = "users.txt";

        public static void Main()
        {
            bool keepRunning = true;
            int signinChoice;
            int walletChoice;
            string firstName;
            string lastName;
            string email;
            string phone;
            string password;
            string confirmPassword;
            string userName;
            string validateUser;
            string validatePassword;
            string loggedInUser = "";
            bool loggedIn = false;

            Console.WriteLine("----- GSM Wallet -----");
            Console.WriteLine("----------------------");
            Console.WriteLine();

            do
            {
                Console.WriteLine("Choose an option (Enter 1, 2 or 3)");
                Console.WriteLine();
                Console.WriteLine("1. New User (Signup)\n2. Existing User(Log in)\n3. Exit");
                Console.WriteLine();
                signinChoice = int.Parse(Console.ReadLine());

                if (signinChoice == 1)
                {
                    Console.WriteLine("Fill in the details below:");
                    Console.WriteLine();

                    Console.Write("First Name: ");
                    firstName = Console.ReadLine();
                    Console.WriteLine();

                    Console.Write("Last Name: ");
                    lastName = Console.ReadLine();
                    Console.WriteLine();

                    Console.Write("Email: ");
                    email = Console.ReadLine();
                    Console.WriteLine();

                    Console.Write("Phone Number: ");
                    phone = Console.ReadLine();
                    Console.WriteLine();

                    do
                    {
                        Console.Write("Password: ");
                        password = Console.ReadLine();
                        Console.WriteLine();

                        if (password.Length < 8 || password.Length > 16)
                        {
                            Console.WriteLine("Password must be between 8 and 16");
                        }
                    } while (password.Length < 8 || password.Length > 16);

                    do
                    {
                        Console.Write("Confirm Password: ");
                        confirmPassword = Console.ReadLine();
                        Console.WriteLine();

                        if (confirmPassword != password)
                        {
                            Console.WriteLine("Password must match");
                        }
                    } while (confirmPassword != password);

                    do
                    {
                        Console.Write("Enter a unique username: ");
                        userName = Console.ReadLine();
                        Console.WriteLine();

                        if (userName == "")
                        {
                            Console.WriteLine("Please enter a valid username.");
                        }
                        else
                        {
                            string userData = $"{userName}, {firstName}, {lastName}, {email}, {phone}, {password}, 0";
                            File.AppendAllText(filePath, userData + Environment.NewLine);

                            loggedIn = true;
                            Console.WriteLine($"User Registered Successfully. Welcome, {userName}");
                        }
                        loggedInUser = userName;
                    } while (userName == "");
                }

                else if (signinChoice == 2)
                {
                    if (!File.Exists(filePath))
                    {
                        Console.WriteLine("No registered users found. Please register first.");
                        return;
                    }

                    string[] lines = File.ReadAllLines(filePath);

                    Console.Write("Username: ");
                    validateUser = Console.ReadLine();
                    Console.WriteLine();

                    string userLine = "";

                    bool userFound = false;
                    foreach (string line in lines)
                    {
                        if (line.Contains(validateUser))
                        {
                            userLine = line;
                            userFound = true;
                            break;
                        }
                    }

                    if (userFound)
                    {
                        Console.WriteLine($"Welcome back, {validateUser}");

                        bool passwordFound = false;

                        int attempts = 3;

                        do
                        {
                            Console.Write("Enter your password: ");
                            validatePassword = Console.ReadLine();

                            if (userLine.Split(", ")[5] == validatePassword)
                            {
                                passwordFound = true;
                            }
                            else
                            {
                                attempts--;

                                if (attempts > 0)
                                {
                                    Console.WriteLine($"Incorrect Password. Try again! You have {attempts} attempts left!");
                                }

                                else if (attempts == 0)
                                {
                                    Console.WriteLine("You have exhausted all attempts. Try again later!");
                                    return;
                                }
                            }
                        } while (!passwordFound && attempts > 0);

                        loggedIn = true;
                        Console.WriteLine("Login Successful");

                        loggedInUser = validateUser;
                    }
                    else
                    {
                        Console.WriteLine("User not found!");
                    }
                }

                if (signinChoice == 3)
                {
                    Console.WriteLine("Goodbye!");
                    return;
                }
            } while (loggedIn == false);

            Wallet wallet = new Wallet(loggedInUser, filePath);

            do
            {
                Console.WriteLine("Choose an option");
                Console.WriteLine();

                Console.WriteLine("1. Fund Wallet\n2. Payout\n3. Check Balance\n4. Log out");
                Console.WriteLine();

                walletChoice = int.Parse(Console.ReadLine());

                if (walletChoice == 1)
                {
                    wallet.Fundwallet();
                }

                else if (walletChoice == 2)
                {
                    wallet.Payout();
                }

                else if (walletChoice == 3)
                {
                    wallet.CheckBalance();
                }
                
                else if (walletChoice == 4)
                {
                    keepRunning = false;
                }

                if (walletChoice < 4)
                {
                    Console.WriteLine("Would you like to continue? (y/n)");
                    string continueChoice = Console.ReadLine();

                    if (continueChoice.ToLower() != "y")
                    {
                        keepRunning = false;
                    }
                }
            } while (keepRunning);

            StreamReader streamReader = new StreamReader(filePath);
            Console.WriteLine(streamReader.ReadToEnd());
            streamReader.Close();
        }
    }
}