using System.Collections.Generic;

class Customer : User
{
    public List<Order> Orders = new List<Order>();

    public Customer(string name) : base(name)
    {
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("Customer Name: " + Name);
    }

    public override string GetRole()
    {
        return "Customer";
    }
}