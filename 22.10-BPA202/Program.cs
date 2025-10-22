namespace _22._10_BPA202
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            var account = new BankAccaunt("123456789", "John Doe", 1234, 500.0);

            
            account.DisplayInfo();

           
            account.Deposit(150);
            account.DisplayInfo();

            
            account.Withdraw(200, 1234); 
            account.DisplayInfo();

           
            account.Withdraw(200, 9999); 

          
            account.ChangePin(1234, 5678); 
            account.ChangePin(1234, 1234); 

            
            account.DisplayInfo();
        }
    }
}
