namespace ClothesClass;

using ProductClass;

class Clothes : Product
{
    private string _size = string.Empty;
    private string _material = string.Empty;
    string[] SizeOptions = new string[4] { "S", "M", "L", "XL" };

    public string Size
    {
        get => _size;
        set
        {
            if (Array.Exists(SizeOptions, s => s == value))
                _size = value;
            else
                Console.WriteLine("Invalid size! Please choose from: S, M, L, XL");
        }
    }
    public string Material
    {
        get => _material;
        set
        {
            if (value.Length <= 50)
                _material = value;
            else
                Console.WriteLine("Material must be 50 characters or less");
        }
    }
    public override void DisplayInfo()
    {
        Console.WriteLine(@$"
-----------------------------
Clothes Info
-----------------------------
ID: {ID}
Name: {Name}
Price: {Price}
Size: {Size}
Material: {Material}");
    }
}