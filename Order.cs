class Order
{
    public string CustomerName { get; set; }
    public string ProductName { get; set; }
    public int Quantity { get; set; }

    public Order(string customerName, string productName, int quantity)
    {
        CustomerName = customerName;
        ProductName = productName;
        Quantity = quantity;
    }

    public void DisplayOrder()
    {
        Console.WriteLine($"{CustomerName} bought {Quantity} of {ProductName}");
    }
}