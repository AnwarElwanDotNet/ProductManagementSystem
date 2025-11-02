namespace ElectronicsClass;

using ProductClass;


class Electronics : Product
{
    private string _brand = string.Empty;
    private int _warrantyPeriod;
    public string Brand
    {
        get => _brand;
        set
        {
            if (value.Length <= 20)
                _brand = value;
            else
                Console.WriteLine("Brand must be 20 characters or less");
        }
    }
    public int WarrantyPeriod
    {
        get => _warrantyPeriod;
        set
        {
            if (value >= 1)

                _warrantyPeriod = value;
            else
                Console.WriteLine("Warranty period must be at least 1 month");
        }
    }
    public override void DisplayInfo()
    {
        Console.WriteLine($@"
-----------------------------
Electronics Info
-----------------------------
ID:{ID}
Name:{Name}
Price:{Price}
Brand:{Brand}
Warranty:{WarrantyPeriod} months");
    }

}