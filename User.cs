abstract class User
{
    private string name;

    public string Name
    {
        get { return name; }11
        set { name = value; }
    }

    public User(string name)
    {
        Name = name;
    }

    public abstract void DisplayInfo();

    public abstract string GetRole();
}