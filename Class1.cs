using System;

namespace InventoryManagementSystem
{
    // =========================================================================
    //  MEMBER 1'S WORK STARTS HERE (Base Product) 
    // =========================================================================
    public abstract class Product
    {
        private int productID;
        private string name;
        private double price;
        private int quantity;

        public Product(int id, string n, double p, int q)
        {
            productID = id;
            name = n;
            SetPrice(p);
            SetQuantity(q);
        }

        public int GetProductID() { return productID; }
        public string GetName() { return name; }
        public double GetPrice() { return price; }
        public int GetQuantity() { return quantity; }

        public void SetPrice(double p)
        {
            if (p >= 0) price = p;
            else Console.WriteLine("Error: Price cannot be negative.");
        }

        public void SetQuantity(int q)
        {
            if (q >= 0) quantity = q;
            else Console.WriteLine("Error: Quantity cannot be negative.");
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine(GetDetails());
        }

        public virtual string GetDetails()
        {
            return $"ID: {productID} | Name: {name} | Price: {price} | Quantity: {quantity}";
        }
    }
    // =========================================================================
    // MEMBER 1'S WORK ENDS HERE 
    // =========================================================================


    // =========================================================================
    //  MEMBER 2'S WORK STARTS HERE (Subclasses & Inheritance) 
    // =========================================================================
    public class PerishableProduct : Product
    {
        private DateTime _expiryDate;
        private static int _perishableCount = 0;

        public DateTime ExpiryDate
        {
            get { return _expiryDate; }
            set
            {
                if (value < DateTime.Now)
                    Console.WriteLine("Warning: You are setting an already-expired date!");
                _expiryDate = value;
            }
        }

        public static int GetCount() => _perishableCount;

        public PerishableProduct(int id, string name, double price, int qty,
                                 DateTime expiry)
            : base(id, name, price, qty)
        {
            ExpiryDate = expiry;
            _perishableCount++;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("=== Perishable Product ===");
            base.DisplayInfo();
            Console.WriteLine($"         Expiry:{ExpiryDate:yyyy-MM-dd} ");
        }

        public bool IsExpired() => _expiryDate < DateTime.Now;

        private string GetExpiryStatus()
        {
            int days = (int)(_expiryDate - DateTime.Now).TotalDays;
            if (days < 0) return "EXPIRED";
            if (days <= 3) return $"Expiring soon ({days}d left)";
            return $"OK ({days}d left)";
        }

        public void PrintExpiryStatus()
        {
            Console.WriteLine($"         Status: {GetExpiryStatus()}");
        }
    }

    public class ElectronicsProduct : Product
    {
        private int _warrantyMonths;
        private string _brand;

        private static int _electronicsCount = 0;

        public int WarrantyMonths
        {
            get { return _warrantyMonths; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Warning: Warranty cannot be negative. Setting to 0.");
                    _warrantyMonths = 0;
                }
                else
                {
                    _warrantyMonths = value;
                }
            }
        }

        public string Brand
        {
            get { return _brand; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Warning: Brand cannot be empty. Setting to 'Unknown'.");
                    _brand = "Unknown";
                }
                else
                {
                    _brand = value;
                }
            }
        }

        public static int GetCount() => _electronicsCount;

        public ElectronicsProduct(int id, string name, double price, int qty,
                                  int warranty, string brand)
            : base(id, name, price, qty)
        {
            WarrantyMonths = warranty;
            Brand = brand;
            _electronicsCount++;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("=== Electronics Product ===");
            base.DisplayInfo();
            Console.WriteLine($"         Brand:{_brand} | Warranty:{_warrantyMonths} months");
        }

        public bool IsUnderWarranty() => _warrantyMonths > 0;

        private string GetWarrantyLabel()
        {
            if (_warrantyMonths == 0) return "No Warranty";
            if (_warrantyMonths < 12) return $"{_warrantyMonths}-month warranty";
            return $"{_warrantyMonths / 12}-year warranty";
        }

        public void PrintWarrantyInfo()
        {
            Console.WriteLine($"         Warranty Info: {GetWarrantyLabel()}");
        }
    }
    // =========================================================================
    //  MEMBER 2'S WORK ENDS HERE 
    // =========================================================================


    // =========================================================================
    //  MEMBER 3'S WORK STARTS HERE (Inventory System & Arrays) 
    // =========================================================================
    public class inventory
    {
        private string name = "Market";
        private Product[] productarr;
        private int count;
        private const int low = 5;

        public inventory(string name, int capacity = 50)
        {
            this.name = name;
            this.productarr = new Product[capacity];
            this.count = 0;
        }
        
        public void Addprod(Product p)
        {
            if (count >= productarr.Length)
            {
                Console.WriteLine("Inventory Is FULL");
                return;
            }
            if (Searchid(p.GetProductID()) != null)
            {
                Console.WriteLine($"Error: product id {p.GetProductID()} Already Exists");
                return;
            }
            productarr[count] = p;
            count++;
        }

        public void Displayall()
        {
            for (int i = 0; i < count; i++)
            {
                productarr[i].DisplayInfo();
            }
        }

        public int Get_total()
        {
            return count;
        }

        public void Removeprod(int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (productarr[i].GetProductID() == id)
                {
                    string deletedName = productarr[i].GetName();

                    for (int j = i; j < count - 1; j++)
                    {
                        productarr[j] = productarr[j + 1];
                    }
                    productarr[count - 1] = null;
                    count--;
                    Console.WriteLine($"Product {id}:{deletedName} removed");
                    return;
                }
            }
            Console.WriteLine("The Product Not Found");
        }

        public double totalvalue()
        {
            double total = 0;
            for (int i = 0; i < count; i++)
            {
                total += (productarr[i].GetPrice() * productarr[i].GetQuantity());
            }
            return total;
        }

        public void UpdateQty(int id, int newQty)
        {
            Product p = Searchid(id);
            if (p != null)
            {
                p.SetQuantity(newQty);
                Console.WriteLine("Quantity is Updated");
            }
            else
            {
                Console.WriteLine("Update Failed : Product not found");
            }
        }

        public void updatepri(int id, double newprice)
        {
            Product p = Searchid(id);
            if (p != null)
            {
                p.SetPrice(newprice);
                Console.WriteLine("Price is Updated");
            }
            else
            {
                Console.WriteLine("Update Failed : Product not found");
            }
        }

        public Product Searchid(int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (productarr[i].GetProductID() == id)
                { return productarr[i]; }
            }
            return null;
        }

        public Product Searchname(string name)
        {
            for (int i = 0; i < count; i++)
            {
                if (productarr[i].GetName().Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    return productarr[i];
                }
            }
            return null;
        }

        public bool stocklow(int id)
        {
            Product p = Searchid(id);
            if (p != null)
            {
                if (p.GetQuantity() < low)
                {
                    Console.WriteLine($"Warning the {p.GetName()} is low on stock!");
                    return true;
                }
            }
            return false;
        }
    }
    // =========================================================================
    //  MEMBER 3'S WORK ENDS HERE 
    // =========================================================================


    // =========================================================================
    //  MEMBER 4'S WORK STARTS HERE (Category & Supplier) 
    // =========================================================================
    public class Category
    {
        private int categoryId;
        private string categoryName;
        private Product[] productsInCategory;
        private int categoryCount;

        public Category(int id, string name, int capacity)
        {
            this.categoryId = id;
            this.categoryName = name;
            this.productsInCategory = new Product[capacity];
            this.categoryCount = 0;
        }

        public int getCategoryId() { return categoryId; }
        public string getCategoryName() { return categoryName; }
        public void setCategoryName(string name) { this.categoryName = name; }
        public int getCategoryCount() { return categoryCount; }

        public void AddToCategory(Product p)
        {
            if (p != null && categoryCount < productsInCategory.Length)
            {
                productsInCategory[categoryCount] = p;
                categoryCount++;
                Console.WriteLine("Added to category");
            }
            else Console.WriteLine("Cannot add");
        }

        public void DisplayCategory()
        {
            Console.WriteLine("Category: " + categoryName + " ID: " + categoryId);
            if (categoryCount == 0)
            {
                Console.WriteLine("No products assigned.");
            }
            else
            {
                Console.WriteLine("Products in this category:");
                for (int i = 0; i < categoryCount; i++)
                {
                    Console.WriteLine(productsInCategory[i].GetName());
                }
            }
        }

        public static void PromptAndAssignCategory(Product p, Category[] categories, int categroyCount)
        {
            Console.WriteLine("\nAvailable Categories:");
            for (int i = 0; i < categroyCount; i++)
            {
                Console.WriteLine($"- {categories[i].getCategoryId()}: {categories[i].getCategoryName()}");
            }
            Console.Write("Enter Category ID to assign to (or 0 to skip): ");

            int categoryId = int.Parse(Console.ReadLine());
            if (categoryId != 0)
            {
                Category selectedCat = null;
                for (int i = 0; i < categroyCount; i++)
                {
                    if (categories[i].getCategoryId() == categoryId) selectedCat = categories[i];
                }

                if (selectedCat != null)
                {
                    selectedCat.AddToCategory(p);
                    Console.WriteLine($"> Successfully linked {p.GetName()} to Category '{selectedCat.getCategoryName()}'!");
                }
                else
                {
                    Console.WriteLine("Category not found. Skipping.");
                }
            }
        }
    }

    public class Supplier
    {
        private string supplierName;
        private string contactNumber;
        private Product[] suppliedProducts;
        private int productCount;

        public Supplier(string name, string number)
        {
            this.supplierName = name;
            this.contactNumber = number;
            this.suppliedProducts = new Product[50];
            this.productCount = 0;
        }

        public string GetSupplierName() { return supplierName; }
        public void SetSupplierName(string name) { this.supplierName = name; }
        public string GetContactNumber() { return contactNumber; }
        public void SetContactNumber(string number) { this.contactNumber = number; }
        public int GetProductCount() { return productCount; }

        public Product[] GetSuppliedProducts()
        {
            return suppliedProducts;
        }

        public void AddSuppliedProduct(Product p)
        {
            if (productCount < suppliedProducts.Length)
            {
                suppliedProducts[productCount] = p;
                productCount++;
            }
            else
            {
                Console.WriteLine("Supplied product capacity reached");
            }
        }

        public void RemoveSuppliedProduct(int productID)
        {
            int index = -1;
            for (int i = 0; i < productCount; i++)
            {
                if (suppliedProducts[i].GetProductID() == productID)
                {
                    index = i;
                    break;
                }
            }

            if (index == -1)
            {
                Console.WriteLine("Item not found");
            }
            else
            {
                for (int i = index; i < productCount - 1; i++)
                {
                    suppliedProducts[i] = suppliedProducts[i + 1];
                }
                suppliedProducts[productCount - 1] = null;
                productCount--;
                Console.WriteLine("Product removed successfully.");
            }
        }

        public void DisplaySupplierInfo()
        {
            Console.WriteLine("Supplier: " + supplierName);
            Console.WriteLine("Contact Number: " + contactNumber);

            if (productCount == 0)
            {
                Console.WriteLine("No supplied products linked.");
            }
            else
            {
                Console.WriteLine("Supplied Products:");
                for (int i = 0; i < productCount; i++)
                {
                    Console.WriteLine("- " + suppliedProducts[i].GetName());
                }
            }
        }

        public static void PromptAndAssignSupplier(Product p, Supplier[] suppliers, int supplierCount)
        {
            Console.WriteLine("\nAvailable Suppliers:");
            for (int i = 0; i < supplierCount; i++)
            {
                Console.WriteLine($"- {suppliers[i].GetSupplierName()}");
            }
            Console.Write("Enter Supplier Name to assign to (or 'skip' to skip): ");

            string supplierName = Console.ReadLine();
            if (supplierName.ToLower() != "skip" && !string.IsNullOrWhiteSpace(supplierName))
            {
                Supplier selectedSup = null;
                for (int i = 0; i < supplierCount; i++)
                {
                    if (suppliers[i].GetSupplierName().Equals(supplierName, StringComparison.OrdinalIgnoreCase)) selectedSup = suppliers[i];
                }

                if (selectedSup != null)
                {
                    selectedSup.AddSuppliedProduct(p);
                    Console.WriteLine($"> Successfully linked {p.GetName()} to Supplier '{selectedSup.GetSupplierName()}'!\n");
                }
                else
                {
                    Console.WriteLine("Supplier not found. Skipping.\n");
                }
            }
        }
        // =========================================================================
        //  MEMBER 4'S WORK ENDS HERE 
        // =========================================================================
    }
}