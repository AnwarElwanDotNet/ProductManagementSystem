namespace ProductClass;

abstract class Product
{
    private int _id;
    private string _name = string.Empty;
    private decimal _price;
    public int ID
    {
        get => _id;

        set
        {
            if (value >= 1)

                _id = value;

            else

                Console.WriteLine("ID must be greater than 0");


        }
    }
    public string Name
    {
        get => _name;

        set
        {
            if (value.Length <= 50)

                _name = value;

            else

                Console.WriteLine("Name must be 50 characters or less");


        }
    }
    public decimal Price
    {
        get => _price;

        set
        {
            if (value >= 1)

                _price = value;

            else

                Console.WriteLine("Price must be greater than 0");

        }
    }
    public abstract void DisplayInfo();

}