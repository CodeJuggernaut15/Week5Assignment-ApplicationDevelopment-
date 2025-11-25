using System.Dynamic;

namespace Week5WORKSHOP;

class BankAccount
{
    private string accountNumber;
    private double balance;
    public string AccountNumber { get{return accountNumber;} }
    public double Balance { get{return balance;}
        set
        {
            if(value>0)
                balance=value;
        } }
}