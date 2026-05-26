// See https://aka.ms/new-console-template for more information



using System.ComponentModel.Design;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Transactions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Console_Banking_Application
{

    internal class Program
    {
        private static void Main(string[] args)

        {

            string AccountHolderName = "Mirthula";
            int AccountNumber = 7859;
            decimal AccountBalance = 5000;
            wellcome("Lanka Bank");
            greet("Manu");






            List<Bank_Account> accountsList = new List<Bank_Account>();
            Bank_Account account1 = new Bank_Account("renu", 2345, 4500,500,900);
            Bank_Account account2 = new Bank_Account("asha", 1678, 2300,567,890);
            


            account1.Deposit(56);
            account1.Withdraw(60);
            account1.TransactionDate = DateTime.Now;


            //List<Bank_Account> TransactionHistory = new List<Bank_Account>();
            //Bank_Account Deposit1 = new Bank_Account(6500);
            //Transaction Deposit2 = new Transaction(4500);
            //Transaction Withdraw1 = new Transaction(3000);
            //Transaction Withdraw2 = new Transaction(2500);




            //view("AccountDetails");
            //deposit(" DepositLogic");
            //withdraw("WithdrawLogic");






            static void wellcome(string a)
            {
                string BankName = a;
                Console.WriteLine($"wellcome {BankName}");
                Console.WriteLine("=====================");
                Console.WriteLine("wellcome to our online banking");
                Console.WriteLine("======================");
            }

            static void greet(string b)
            {
                
                Console.WriteLine("Menu");
                string Manu = b;
                Console.WriteLine("======================");
                Console.WriteLine(" \n 1) View Account \n 2) Check Balance \n 3) Deposit \n 4) Withdraw \n 5) Create Account \n 6) Transaction History \n 7) End ");
                Console.WriteLine("Enter your choose");

                Console.WriteLine("\n-----------------------");




            }
            static void view(string c)
            {
                string AccountDetails = c;

                Console.WriteLine("Account Details");
                Console.WriteLine("======================");
            }
            //static void deposit(string d)
            //{
            //    string DepositLogic = d;
            //    Console.WriteLine("Deposit Option");
            //    Console.WriteLine("---------------");
            //}
            //static void withdraw(string e)
            //{
            //    string WithdrawLogic = e;

            //    Console.WriteLine("Withdraw Option");
            //    Console.WriteLine("----------------");
            //}





            //Console.WriteLine($"{BankName}");
            //Console.WriteLine("====================================");

            //Console.WriteLine("Account Details");
            //Console.WriteLine("====================================");




            bool Run = true;

            while (Run)
            {

                string choice = Console.ReadLine();

                //greet("Manu");


                if (choice == "1")
                {




                    //Console.WriteLine($"Account Holder Name's:{AccountHolderName}");
                    //Console.WriteLine("----------------------------------------");
                    //Console.WriteLine($"Account Number: {AccountNumber}");
                    //Console.WriteLine("----------------------------------------");
                    //Console.WriteLine($"Account Balance: {AccountBalance}");

             
                    foreach (Bank_Account acc in accountsList)
                    {
                        //Console.WriteLine("  AccountHolderName :" + acc.AccountHolderName);
                        //Console.WriteLine("  AccountNumber :" + acc.AccountNumber);
                        //Console.WriteLine("  AccountBalance :" + acc.AccountBalance);

                        if (accountsList.Count == 0) 
                        {
                            Console.WriteLine("no user found!");
                        }
                        else
                        {
                            acc.ShowAccountDetails();
                        }
                            
                    }
                    Console.ReadKey();
                    Console.Clear();




                    //Console.WriteLine("Account Details");
                    //Console.WriteLine("====================================");

                    //Console.WriteLine("====================================");
                    //Console.WriteLine("Account Details");
                    //Console.WriteLine("====================================");

                    //Console.WriteLine($"Account Holder Name's:{AccountHolderName}");
                    //Console.WriteLine($"Account Number: {AccountNumber}");
                }
                else if (choice == "2")
                {
                    foreach (Bank_Account Balance in accountsList)
                    {
                        Console.WriteLine("Enter your Account Number :");
                        int a = int.Parse(Console.ReadLine());


                        if (account1.AccountNumber == a)
                        {
                            Console.WriteLine($"Account Balance: {account1.AccountHolderName} has Rs.{account1.AccountBalance}.");
                        }
                        else if (account2.AccountNumber == a)
                        {
                            Console.WriteLine($"Account Balance: {account2.AccountHolderName} has Rs.{account2.AccountBalance}.");
                        }
                        else

                        {
                            Console.WriteLine("wrong input!");

                        }
                    





                    }


                    Console.ReadKey();
                    Console.Clear();

                }
               
                else if (choice == "3")
                {
                    foreach (Bank_Account trans in accountsList)
                    {
                        Console.WriteLine("Enter your Account Number :");
                        int c = int.Parse(Console.ReadLine());
                        if (account1.AccountNumber == c)
                        {
                            Console.WriteLine("Enter a deposit amount:");
                            decimal DepositAmount = int.Parse(Console.ReadLine());



                            if (DepositAmount > 0)
                            {
                                AccountBalance += DepositAmount;
                                Console.WriteLine($"{DepositAmount} deposited successfully!");
                                Console.WriteLine($" New Balance : {AccountBalance} ");
                            }
                            else
                            {
                                Console.WriteLine("invaild amount");
                            }

                        }
                        else if (account2.AccountNumber == c)
                        {

                            Console.WriteLine("Enter a deposit amount:");
                            decimal DepositAmount = int.Parse(Console.ReadLine());



                            if (DepositAmount > 0)
                            {
                                AccountBalance += DepositAmount;
                                Console.WriteLine($"{DepositAmount}  deposited successfully!");
                                Console.WriteLine($" New Balance : {AccountBalance} ");
                            }
                            else
                            {
                                Console.WriteLine("invaild amount");
                            }

                        }
                        else
                        {
                            Console.WriteLine("wrong input!");

                        }



                    }





                    Console.ReadKey();
                    Console.Clear();


                }
                else if (choice == "4")
                {
                    foreach (Bank_Account trans in accountsList)
                    {
                        Console.WriteLine("Enter your Account Number :");
                        int b = int.Parse(Console.ReadLine());
                        if (account1.AccountNumber == b)
                        {

                            Console.WriteLine("Enter a withdraw amount:");
                            decimal WithdrawAmount = int.Parse(Console.ReadLine());



                            if (WithdrawAmount > 0)
                            {
                                if (WithdrawAmount <= AccountBalance)
                                {
                                    AccountBalance -= WithdrawAmount;
                                    Console.WriteLine($"{WithdrawAmount} amount withradwen successfully! ");
                                    Console.WriteLine($" New Balance : {AccountBalance} ");
                                }
                                else
                                {
                                    Console.WriteLine("user does not have enough balance");
                                }
                            }

                            else
                            {
                                Console.WriteLine("invaild amount");
                            }


                        }
                        else if (account2.AccountNumber == b)
                        {

                            Console.WriteLine("Enter a withdraw amount:");
                            decimal WithdrawAmount = int.Parse(Console.ReadLine());



                            if (WithdrawAmount > 0)
                            {
                                if (WithdrawAmount <= AccountBalance)
                                {
                                    AccountBalance -= WithdrawAmount;
                                    Console.WriteLine($"{WithdrawAmount} amount withradwen successfully! ");
                                    Console.WriteLine($" New Balance : {AccountBalance} ");
                                }
                                else
                                {
                                    Console.WriteLine("user does not have enough balance");
                                }
                            }

                            else
                            {
                                Console.WriteLine("invaild amount");
                            }


                        }
                        else
                        {
                            Console.WriteLine("wrong input!");


                        }

                    }
                    Console.ReadKey();
                    Console.Clear();
                }
                //        account.Withdraw(45);
                //Console.WriteLine("Enter The Withdraw Amount:");
                //decimal WithdrawAmount = decimal.Parse(Console.ReadLine());

                else if (choice == "5")

                {
                    Console.WriteLine("==========Create a new account ==========");
                    Console.WriteLine("\n---------------------------------------");
                    Console.WriteLine("\n---------------------------------------");
                    Console.WriteLine("Enter The Account Holder Name :");

                    account1.AccountHolderName = Console.ReadLine();
                    Console.WriteLine("----------------------------------------");

                    Console.WriteLine("Enter The Account Number :");

                    account1.AccountNumber = int.Parse(Console.ReadLine());
                    Console.WriteLine("----------------------------------------");


                    Console.WriteLine("Enter The Balance :");

                    account1.AccountBalance = decimal.Parse(Console.ReadLine());
                    string NewAccountBalance1 = AccountBalance.ToString("0.00");


                    accountsList.Add(account1);

                    Console.WriteLine("\n============================================");







                    Console.WriteLine("=======Create a new account ============");
                    Console.WriteLine("\n---------------------------------------");
                    Console.WriteLine("Enter The Account Holder Name :");

                    account2.AccountHolderName = Console.ReadLine();
                    Console.WriteLine("----------------------------------------");

                    Console.WriteLine("Enter The Account Number :");

                    account2.AccountNumber = int.Parse(Console.ReadLine());
                    Console.WriteLine("----------------------------------------");

                    Console.WriteLine("Enter The Balance :");

                    account2.AccountBalance = decimal.Parse(Console.ReadLine());
                    string NewAccountBalance2 = AccountBalance.ToString("0.00"); ;

                    accountsList.Add(account2);
                    Console.WriteLine("\n============================================");














                    //}
                    //Console.WriteLine("Enter Your Opening Balance :");
                    //AccountBalance = decimal.Parse(Console.ReadLine());

                   
                    Console.ReadKey();
                    Console.Clear();
                    //Console.WriteLine("enter your name:");
                    //string Name = Console.ReadLine();
                    //Console.WriteLine("----------------------------------------");
                    //Console.WriteLine("enter your account number:");
                    //int Number = int.Parse(Console.ReadLine());
                    //Console.WriteLine("----------------------------------------");
                    //Console.WriteLine("enter your deposit amount:");
                    //decimal Amount = decimal.Parse(Console.ReadLine());
                }


                else if (choice == "6")
                {
                    if (accountsList.Count == 0)
                    {
                        Console.WriteLine("  No Transaction Yet ");
                    }
                    else
                    {
                        foreach (Bank_Account trans in accountsList)
                        {
                            Console.WriteLine("Enter your Account Number :");
                            int d = int.Parse(Console.ReadLine());
                            if (account1.AccountNumber == d)
                            {
                                Console.WriteLine($"{account1.AccountHolderName} has withdrawen {account1.WithdrawAmount} on {account1.TransactionDate:dd-MM-YYYY  hh:mm  tt} .");
                                Console.WriteLine($"{account1.AccountHolderName} has deposited {account1.DepositAmount}on {account1.TransactionDate:dd-MM-YYYY  hh:mm  tt}  .");


                            }
                            else if (account2.AccountNumber == d)

                            {
                                Console.WriteLine($"{account2.AccountHolderName} has withdrawen {account2.WithdrawAmount} on {account2.TransactionDate:dd-MM-YYYY  hh:mm  tt} .");
                                Console.WriteLine($"{account2.AccountHolderName} has deposited {account2.DepositAmount} on {account2.TransactionDate:dd-MM-YYYY  hh:mm  tt} .");
                            }
                            else
                            {
                                Console.WriteLine("wrong input!");
                             
                            }

                        }
                       
                    }
                    Console.ReadKey();
                    Console.Clear();
                }




                else if (choice == "7")
                {
                    Console.WriteLine("Thank you for using our bank");
                    Run = false;
                    Console.ReadKey();
                    Console.Clear();
                }



                else
                {
                    Console.WriteLine("User Enters a Wrong Option");
                    Console.ReadKey();
                    Console.Clear();
                }



                //switch (choice)
                //{
                //    case "1":
                //view("AccountDetails");


                //Console.WriteLine("Account Details");
                //Console.WriteLine("====================================");

                //Console.WriteLine($"Account Holder Name's:{AccountHolderName}");
                //Console.WriteLine("----------------------------------------");
                //Console.WriteLine($"Account Number: {AccountNumber}");
                //Console.WriteLine("----------------------------------------");
                //Console.WriteLine($"Account Balance: {AccountBalance}");
                ////        break;



                //    case "2":

                //        //Console.WriteLine("Check  Balance :");
                //        Console.WriteLine($"{account.AccountHolderName} has Rs.{account.AccountBalance}.");

                //        break;


                //    case "3":


                //        Console.WriteLine("Enter a deposit amount:");
                //        decimal DepositAmount = int.Parse(Console.ReadLine());

                //        if (DepositAmount > 0)
                //        {
                //            AccountBalance += DepositAmount;
                //            Console.WriteLine($" New Balance : {AccountBalance} ");
                //        }
                //        else
                //        {
                //            Console.WriteLine("invaild amount");
                //        }
                //        account.Deposit(45);

                //        //Console.WriteLine("Enter The Deposit Amount:");
                //        //decimal DepositAmount = decimal.Parse(Console.ReadLine());
                //        break;


                //    case "4":


                //        Console.WriteLine("Enter a withdraw amount:");
                //        decimal WithdrawAmount = int.Parse(Console.ReadLine());

                //        if (WithdrawAmount > 0)
                //        {
                //            if (WithdrawAmount <= AccountBalance)
                //            {
                //                AccountBalance -= WithdrawAmount;
                //                Console.WriteLine($" New Balance : {AccountBalance} ");
                //            }
                //            else
                //            {
                //                Console.WriteLine("user does not have enough balance");
                //            }
                //        }

                //        else
                //        {
                //            Console.WriteLine("invaild amount");
                //        }
                //       



                //        //Console.WriteLine("Enter The Withdraw Amount:");
                //        //decimal WithdrawAmount = decimal.Parse(Console.ReadLine());
                //        break;
                //    case "5":

                //        Console.WriteLine("enter your name:");
                //        string Name = Console.ReadLine();
                //        Console.WriteLine("----------------------------------------");
                //        Console.WriteLine("enter your account number:");
                //        int Number = int.Parse(Console.ReadLine());
                //        Console.WriteLine("----------------------------------------");
                //        Console.WriteLine("enter your deposit amount:");
                //        decimal Amount = decimal.Parse(Console.ReadLine());
                //        break;


                //    case "6":


                //        Console.WriteLine("Thank you for using our bank");
                //        Run = false;
                //        break;

                //    default:

                //        Console.WriteLine("User Enters a Wrong Option");
                //        break;

                //}


               


            }
        }




    }
}