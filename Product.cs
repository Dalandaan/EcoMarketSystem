class Product
{
    private int id;
    private string productName;
    private double price;
    private int stock;
    private string category;

    public int Id
    {
        get { return id; }
        set { id = value; }
    }

    public string ProductName
    {
        get { return productName; }
        set { productName = value; }
    }

    public double Price
    {
        get { return price; }
        set { price = value; }
    }

    public int Stock
    {
        get { return stock; }
        set { stock = value; }
    }

    public string Category
    {
        get { return category; }
        set { category = value; }
    }

    public Product(int id, string productName, double price, int stock, string category)
    {
        Id = id;
        ProductName = productName;
        Price = price;
        Stock = stock;
        Category = category;
    }

    public void DisplayProduct()
    {
        Console.WriteLine($"{Id} - {ProductName} | ₱{Price} | Stock: {Stock} | Category: {Category}");
    }
}