using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Console_Banking_Application
{
  
    public class Bank_Account
    {
        public string AccountHolderName;
        public int AccountNumber;
        public decimal AccountBalance;
        public decimal DepositAmount;
        public decimal WithdrawAmount;
        public DateTime TransactionDate {  get; set; }
        //public decimal WithdrawAmount { get; set; }
        //public decimal DepositAmount { get; set; }


        public Bank_Account(string accountHolderName, int accountNumber, decimal accountBalance, decimal depositAmount, decimal withdrawAmount)
        {
            AccountHolderName = accountHolderName;
            AccountNumber = accountNumber;
            AccountBalance = accountBalance;
            DepositAmount = depositAmount;
            WithdrawAmount= withdrawAmount;
           

        }


    



        protected decimal _AccountBalance;

        public string accountHolderName { get;  set; }
        public int accountNumber { get; set; }
       
        public bool Deposit(decimal DepositAmount)
        {
            if (DepositAmount > 0)
            {
                if (DepositAmount <= AccountBalance)
                    return true;
                AccountBalance += DepositAmount;
                Console.WriteLine($"{DepositAmount} amount withradwen successfully! ");
                Console.WriteLine($" New Balance : {{AccountBalance}}");
                  

            }
            return false;
        }
        

          //{
          //  if (DepositAmount > 0) return;
          //  _AccountBalance += DepositAmount;
           

          //  Console.WriteLine($" {DepositAmount}  deposited successfully!");
          //}

        
           public bool Withdraw(decimal WithdrawAmount)
           {
             if (WithdrawAmount > 0)
             {
                if (WithdrawAmount <= AccountBalance)
                    return true;
                AccountBalance -= WithdrawAmount;
                Console.WriteLine($"{WithdrawAmount} amount withradwen successfully! ");
                Console.WriteLine($" New Balance :{{ AccountBalance}} ");
            }
            return false;
           }




        public void ShowAccountDetails()
        {



            Console.WriteLine("*************Account Details************* ");
            Console.WriteLine("\n====================================");
            Console.WriteLine($" Account Holder Name : {AccountHolderName}");
            Console.WriteLine("---------------------------------------");
            Console.WriteLine($" Account Number  :  {AccountNumber}");
            Console.WriteLine("---------------------------------------");
            Console.WriteLine($" Account Balance  :  {AccountBalance}");
            Console.WriteLine("=========================================");
        }

        
        

        } 
    }



         












        

        




























           





       
