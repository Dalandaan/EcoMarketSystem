class Farmer : User
{
    public Farmer(string name) : base(name)
    {
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("Farmer Name: " + Name);
    }

    public override string GetRole()
    {
        return "Farmer";
    }
}