using ProductClass;
using ClothesClass;
using ElectronicsClass;

Console.WriteLine("Welcome to Product Management System");



List<Product> products = new List<Product>();

Electronics electronics1 = new Electronics();
Electronics electronics2 = new Electronics();
Electronics electronics3 = new Electronics();
Electronics electronics4 = new Electronics();
Electronics electronics5 = new Electronics();

Clothes clothe1 = new Clothes();
Clothes clothe2 = new Clothes();
Clothes clothe3 = new Clothes();
Clothes clothe4 = new Clothes();
Clothes clothe5 = new Clothes();


electronics1.ID = 1;
electronics1.Name = "IdeaPad Slim 5 – 16 IMH9";
electronics1.Price = 18000;
electronics1.Brand = "Lenovo";
electronics1.WarrantyPeriod = 8;

electronics2.ID = 2;
electronics2.Name = "VivoBook 15 X1504VA – NJ017W";
electronics2.Price = 20000;
electronics2.Brand = "ASUS";
electronics2.WarrantyPeriod = 10;

electronics3.ID = 3;
electronics3.Name = "HP 15-dw3049ne";
electronics3.Price = 23000;
electronics3.Brand = "HP";
electronics3.WarrantyPeriod = 12;

electronics4.ID = 4;
electronics4.Name = "LOQ 15IAX9 i5-12450HX";
electronics4.Price = 26000;
electronics4.Brand = "Lenovo";
electronics4.WarrantyPeriod = 3;

electronics5.ID = 5;
electronics5.Name = "HP 200 G4 All-in-One PC i3-10110U – 21.5″";
electronics5.Price = 26000;
electronics5.Brand = "HP";
electronics5.WarrantyPeriod = 3;


clothe1.ID = 6;
clothe1.Name = "adidas";
clothe1.Price = 600;
clothe1.Size = "S";
clothe1.Material = "100% cotton (typical)";

clothe2.ID = 7;
clothe2.Name = "H&M";
clothe2.Price = 350;
clothe2.Size = "M";
clothe2.Material = "Pima cotton rib-knit";

clothe3.ID = 8;
clothe3.Name = "DeFacto";
clothe3.Price = 700;
clothe3.Size = "L";
clothe3.Material = "100% cotton (for many casual shirts)";

clothe4.ID = 9;
clothe4.Name = "Levi’s";
clothe4.Price = 800;
clothe4.Size = "XL";
clothe4.Material = "100% cotton (for many shirts)";

clothe5.ID = 10;
clothe5.Name = "American Eagle";
clothe5.Price = 900;
clothe5.Size = "M";
clothe5.Material = "(Material not specified)";

products.Add(electronics1);
products.Add(clothe1);
products.Add(electronics2);
products.Add(clothe2);
products.Add(electronics3);
products.Add(clothe3);
products.Add(electronics4);
products.Add(clothe4);
products.Add(electronics5);
products.Add(clothe5);

foreach (Product item in products)
{
    item.DisplayInfo();
}


Console.WriteLine("All products displayed successfully 👋");