using System;

namespace InventoryManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            inventory shop = new inventory("Tech Store", 50);

            Category[] categories = new Category[10];
            int categoryCount = 0;

            Supplier[] suppliers = new Supplier[10];
            int supplierCount = 0;

            categories[categoryCount++] = new Category(101, "General Merchandise", 50);
            suppliers[supplierCount++] = new Supplier( "GlobalTech Supplies", "1-800-555-1234");

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=========================================");
                Console.WriteLine("      INVENTORY MANAGEMENT SYSTEM        ");
                Console.WriteLine("=========================================");
                Console.WriteLine("1.  Add a Perishable Product");
                Console.WriteLine("2.  Add an Electronics Product");
                Console.WriteLine("3.  Display All Products in Inventory");
                Console.WriteLine("4.  Search Product by ID");
                Console.WriteLine("5.  Search Product by Name");
                Console.WriteLine("6.  Update Product Quantity");
                Console.WriteLine("7.  Update Product Price");
                Console.WriteLine("8.  Remove a Product");
                Console.WriteLine("9.  Check Total Inventory Value");
                Console.WriteLine("10. Check Low Stock Warning");
                Console.WriteLine("11. Assign Existing Product to Category/Supplier");
                Console.WriteLine("12. View Category & Supplier Info");
                Console.WriteLine("13. Create a New Category");
                Console.WriteLine("14. Add a New Supplier");
                Console.WriteLine("15. View Product Counts");
                Console.WriteLine("16. Exit");
                Console.WriteLine("=========================================");
                Console.Write("Enter your choice (1-16): ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine("Enter Perishable Product Info:");
                            Console.Write("ID: "); int pId = int.Parse(Console.ReadLine());
                            Console.Write("Name: "); string pName = Console.ReadLine();
                            Console.Write("Price: "); double pPrice = double.Parse(Console.ReadLine());
                            Console.Write("Quantity: "); int pQty = int.Parse(Console.ReadLine());
                            Console.Write("Expiry Date (yyyy-mm-dd): "); DateTime pExp = DateTime.Parse(Console.ReadLine());

                            PerishableProduct newPerishable = new PerishableProduct(pId, pName, pPrice, pQty, pExp);
                            shop.Addprod(newPerishable);
                            Console.WriteLine($"\n> Perishable Product '{pName}' Added to Inventory!");

                            Category.PromptAndAssignCategory(newPerishable, categories, categoryCount);
                            Supplier.PromptAndAssignSupplier(newPerishable, suppliers, supplierCount);
                            break;

                        case "2":
                            Console.WriteLine("Enter Electronics Product Info:");
                            Console.Write("ID: "); int eId = int.Parse(Console.ReadLine());
                            Console.Write("Name: "); string eName = Console.ReadLine();
                            Console.Write("Price: "); double ePrice = double.Parse(Console.ReadLine());
                            Console.Write("Quantity: "); int eQty = int.Parse(Console.ReadLine());
                            Console.Write("Warranty Months: "); int eWar = int.Parse(Console.ReadLine());
                            Console.Write("Brand: "); string eBrand = Console.ReadLine();

                            ElectronicsProduct newElectronics = new ElectronicsProduct(eId, eName, ePrice, eQty, eWar, eBrand);
                            shop.Addprod(newElectronics);
                            Console.WriteLine($"\n> Electronics Product '{eName}' Added to Inventory!");

                            Category.PromptAndAssignCategory(newElectronics, categories, categoryCount);
                            Supplier.PromptAndAssignSupplier(newElectronics, suppliers, supplierCount);
                            break;

                        case "3":
                            Console.WriteLine("--- Current Inventory ---");
                            shop.Displayall();
                            break;

                        case "4":
                            Console.Write("Enter Product ID to search: ");
                            int searchId = int.Parse(Console.ReadLine());
                            Product foundById = shop.Searchid(searchId);
                            if (foundById != null)
                            {
                                foundById.DisplayInfo();
                                if (foundById is PerishableProduct per) per.PrintExpiryStatus();
                                if (foundById is ElectronicsProduct elec) elec.PrintWarrantyInfo();
                            }
                            else Console.WriteLine("Product not found.");
                            break;

                        case "5":
                            Console.Write("Enter Product Name to search: ");
                            string searchName = Console.ReadLine();
                            Product foundByName = shop.Searchname(searchName);
                            if (foundByName != null)
                            {
                                foundByName.DisplayInfo();
                                if (foundByName is PerishableProduct per2) per2.PrintExpiryStatus();
                                if (foundByName is ElectronicsProduct elec2) elec2.PrintWarrantyInfo();
                            }
                            else Console.WriteLine("Product not found.");
                            break;

                        case "6":
                            Console.Write("Enter Product ID to update quantity: ");
                            int uQtyId = int.Parse(Console.ReadLine());
                            Console.Write("Enter New Quantity: ");
                            int newQty = int.Parse(Console.ReadLine());
                            shop.UpdateQty(uQtyId, newQty);
                            break;

                        case "7":
                            Console.Write("Enter Product ID to update price: ");
                            int uPriId = int.Parse(Console.ReadLine());
                            Console.Write("Enter New Price: ");
                            double newPri = double.Parse(Console.ReadLine());
                            shop.updatepri(uPriId, newPri);
                            break;

                        case "8":
                            Console.Write("Enter Product ID to remove: ");
                            int remId = int.Parse(Console.ReadLine());
                            shop.Removeprod(remId);
                            break;

                        case "9":
                            Console.WriteLine($"Total Inventory Value: ${shop.totalvalue():F2}");
                            break;

                        case "10":
                            Console.Write("Enter Product ID to check stock: ");
                            int stockId = int.Parse(Console.ReadLine());
                            if (!shop.stocklow(stockId))
                            {
                                Console.WriteLine("Stock levels are fine or product not found.");
                            }
                            break;

                        case "11":
                            Console.Write("Enter Product ID to assign: ");
                            int assignId = int.Parse(Console.ReadLine());
                            Product productToAssign = shop.Searchid(assignId);

                            if (productToAssign == null)
                            {
                                Console.WriteLine("Product not found in inventory.");
                            }
                            else
                            {
                                Category.PromptAndAssignCategory(productToAssign, categories, categoryCount);
                                Supplier.PromptAndAssignSupplier(productToAssign, suppliers, supplierCount);
                            }
                            break;

                        case "12":
                            Console.WriteLine("--- All Categories ---");
                            if (categoryCount == 0) Console.WriteLine("No categories created yet.");
                            for (int i = 0; i < categoryCount; i++)
                            {
                                categories[i].DisplayCategory();
                                Console.WriteLine();
                            }

                            Console.WriteLine("--- All Suppliers ---");
                            if (supplierCount == 0) Console.WriteLine("No suppliers created yet.");
                            for (int i = 0; i < supplierCount; i++)
                            {
                                suppliers[i].DisplaySupplierInfo();
                                Console.WriteLine();
                            }
                            break;

                        case "13":
                            if (categoryCount >= categories.Length)
                            {
                                Console.WriteLine("Maximum number of categories reached.");
                                break;
                            }
                            Console.Write("Enter New Category ID: ");
                            int newCatId = int.Parse(Console.ReadLine());
                            Console.Write("Enter Category Name: ");
                            string newCatName = Console.ReadLine();

                            categories[categoryCount++] = new Category(newCatId, newCatName, 50);
                            Console.WriteLine($"Category '{newCatName}' created!");
                            break;

                        case "14":
                            if (supplierCount >= suppliers.Length)
                            {
                                Console.WriteLine("Maximum number of suppliers reached.");
                                break;
                            }
                           
                            Console.Write("Enter Supplier Name: ");
                            string newSupName = Console.ReadLine();
                            Console.Write("Enter Supplier Contact Number: ");
                            string newSupNum = Console.ReadLine();

                            suppliers[supplierCount++] = new Supplier(newSupName, newSupNum);
                            Console.WriteLine($"Supplier '{newSupName}' created!");
                            break;

                        case "15":
                            Console.WriteLine("--- Counts ---");
                            Console.WriteLine($"Total Perishable products created : {PerishableProduct.GetCount()}");
                            Console.WriteLine($"Total Electronics products created: {ElectronicsProduct.GetCount()}");
                            break;

                        case "16":
                            Console.WriteLine("Exiting Inventory Management System. Goodbye!");
                            running = false;
                            break;

                        default:
                            Console.WriteLine("Invalid choice. Please select a number between 1 and 16.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Invalid input format. Please ensure you are entering the correct type of data.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                }
            }
        }
    }
}