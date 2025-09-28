/*
 * Class Name: Banking App
 * Version 1 
 * Author: Jason Hutton
 */
void BuildBankingApp()
{
    double depositAmount;
    double accountBalance = 1000;

    Console.WriteLine("Please choose an option");
    Console.WriteLine("=======================");
    Console.WriteLine("1 - Deposit or withdraw funds");
    Console.WriteLine("2 - View current account information");
    Console.WriteLine("Please choose an option (1-2)");

    int choice = Convert.ToInt32(Console.ReadLine());

    if (choice == 1 || choice == 2)
    {
        if (choice == 1)
        {
            Console.WriteLine("You have chosen to deposit or withdraw funds");
            Console.WriteLine("How much would you like to deposit?");
            Console.WriteLine("Enter how much including pence");

            depositAmount = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine($"Your original account balance was {accountBalance}");

            accountBalance += depositAmount;
            Console.WriteLine($"Your new account balance is {accountBalance}");
        }
        if (choice == 2)
        {
            accountBalance = 1000.00;
            Console.WriteLine($"Your current account balance is {accountBalance}");
        }
       
        
    }
    else
    {
        Console.WriteLine("Invalid choice, please choose 1 or 2");
    }
}
BuildBankingApp();

