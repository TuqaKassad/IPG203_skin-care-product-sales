using System;
using System.Collections.Generic;
using System.Linq;

namespace IPG202HW_OOP
{
    // واجهة المستخدمين 
    public interface IUserAccount
    {
        void DisplayInfo();
        bool IsActive { get; }
        int UserCode { get; }
        string UserName { get; }
        string Role { get; }
        string Password { get; }
    }

    // الفئة الأساسية المجردة
    public abstract class BaseUserAccount : IUserAccount
    {
        private string password;
        protected string userName;
        protected bool isActive;
        protected int userCode;
        protected string role;

        public string UserName { get { return userName; } }
        public int UserCode { get { return userCode; } }
        public bool IsActive { get { return isActive; } }
        public string Role { get { return role; } }

        // Password property مع protected setter
        public string Password
        {
            get { return password; }
            protected set { password = value; }
        }

        protected BaseUserAccount(string name, string pass, int code, string role, bool active)
        {
            userName = name;
            password = pass;
            userCode = code;
            this.role = role;
            isActive = active;
        }

        // Virtual method للـ override
        public virtual void DisplayInfo()
        {
            Console.WriteLine("User: " + userName + ", Code: " + userCode + ", Role: " + role + ", Active: " + isActive);
        }
    }

    // فئة Admin
    public class AdminAccount : BaseUserAccount
    {
        public AdminAccount(string name, string pass, int code)
            : base(name, pass, code, "admin", true)
        {
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("ADMIN: " + userName + " (Code: " + userCode + ")");
        }
    }

    // فئة Employee
    public class EmployeeAccount : BaseUserAccount
    {
        public EmployeeAccount(string name, string pass, int code, bool active = true)
            : base(name, pass, code, "Sellers", active)
        {
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("EMPLOYEE: " + userName + " (Code: " + userCode + ")");
        }
    }

    // فئة Manager
    public class ManagerAccount : BaseUserAccount
    {
        public ManagerAccount(string name, string pass, int code)
            : base(name, pass, code, "manager", true)
        {
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("MANAGER: " + userName + " (Code: " + userCode + ")");
        }
    }

    // فئة UserManager
    public class UserManager
    {
        public List<BaseUserAccount> Users { get; set; }
        public BaseUserAccount CurrentUser { get; set; }

        public UserManager()
        {
            Users = new List<BaseUserAccount>();
        }

        // عرض جميع المستخدمين
        public void DisplayAllUsers()
        {
            Console.WriteLine("\nAll Users:");
            foreach (BaseUserAccount user in Users)
            {
                user.DisplayInfo(); // Polymorphism هنا
            }
        }

        // عرض مع التركيز على Polymorphism
        public void DisplayUsersPolymorphism()
        {
            Console.WriteLine("\n=== Polymorphism Demo ===");
            foreach (BaseUserAccount user in Users)
            {
                user.DisplayInfo();
            }
        }

        // البحث عن الفهرس
        public int FindUserIndex(int code)
        {
            for (int i = 0; i < Users.Count; i++)
            {
                if (Users[i].UserCode == code)
                    return i;
            }
            return -1;
        }
    }

    // فئة Product مع Encapsulation
    public class Product
    {
        private int productCode;
        private string productName;
        private int suppliedQuantity;
        private int totalSold;

        public static int TotalProducts { get; set; }

        public int ProductCode { get { return productCode; } }
        public string ProductName { get { return productName; } }
        public int SuppliedQuantity { get { return suppliedQuantity; } }
        public int TotalSold { get { return totalSold; } }
        public int AvailableQuantity { get { return suppliedQuantity - totalSold; } }

        // Constructor
        public Product(int code, string name, int quantity)
        {
            productCode = code;
            productName = name;
            suppliedQuantity = quantity;
            TotalProducts++;
        }

        // تحديث الكمية
        public void UpdateQuantity(int newQuantity)
        {
            if (newQuantity >= totalSold)
            {
                suppliedQuantity = newQuantity;
            }
        }

        // إضافة الكمية المباعة
        public void AddSoldQuantity(int quantity)
        {
            if (quantity > 0)
            {
                totalSold += quantity;
            }
        }
    }

    // Delegate للتنبيه عن المخزون
    public delegate void StockAlertHandler(string productName, int availableQty);

    // فئة ProductManager
    public class ProductManager
    {
        public List<Product> Products { get; set; }
        public event StockAlertHandler OnLowStock;

        public int Count { get { return Products.Count; } }

        public ProductManager()
        {
            Products = new List<Product>();
        }

        public int FindProductIndex(int code)
        {
            for (int i = 0; i < Products.Count; i++)
            {
                if (Products[i].ProductCode == code)
                    return i;
            }
            return -1;
        }

        // إضافة منتج
        public void AddProduct(Product product)
        {
            Products.Add(product);
            if (product.AvailableQuantity < 50)
            {
                if (OnLowStock != null)
                {
                    OnLowStock(product.ProductName, product.AvailableQuantity);
                }
            }
        }

        // تسجيل بيع
        public void RecordSale(int productCode, int quantity)
        {
            int index = FindProductIndex(productCode);
            if (index != -1 && Products[index].AvailableQuantity >= quantity)
            {
                Products[index].AddSoldQuantity(quantity);
                if (Products[index].AvailableQuantity < 50)
                {
                    if (OnLowStock != null)
                    {
                        OnLowStock(Products[index].ProductName, Products[index].AvailableQuantity);
                    }
                }
            }
        }
    }

    // فئة Static للتحقق من البيانات
    public static class DataValidator
    {
        public static bool IsValidName(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            return !name.Contains(" ");
        }

        public static bool IsValidPassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 6)
                return false;

            return char.IsLetter(password[0]);
        }

        public static bool IsValidQuantity(int quantity)
        {
            return quantity >= 0;
        }

        // فحص تكرار الكود
        public static bool IsValidCode(int code, List<Product> products)
        {
            foreach (Product p in products)
            {
                if (p.ProductCode == code) return false;
            }
            return true;
        }
    }

    // فئة SaleRecord
    public class SaleRecord
    {
        public int SaleCode { get; set; }
        public int EmployeeCode { get; set; }
        public int ProductCode { get; set; }
        public int Quantity { get; set; }

        public static int TotalSalesCount { get; set; }
        public static int NextSaleCode { get; set; } = 1;

        public SaleRecord(int empCode, int prodCode, int qty)
        {
            SaleCode = NextSaleCode;
            NextSaleCode++;
            EmployeeCode = empCode;
            ProductCode = prodCode;
            Quantity = qty;
            TotalSalesCount++;
        }
    }

    // فئة SaleManager
    public class SaleManager
    {
        public List<SaleRecord> Sales { get; set; }

        public SaleManager()
        {
            Sales = new List<SaleRecord>();
        }

        public void AddSale(SaleRecord sale)
        {
            Sales.Add(sale);
        }

        // إجمالي المبيعات لمنتج 
        public int GetTotalSoldForProduct(int productCode)
        {
            int sum = 0;
            foreach (var s in Sales)
            {
                if (s.ProductCode == productCode)
                    sum += s.Quantity;
            }
            return sum;
        }

        // مبيعات موظف معين
        public List<SaleRecord> GetSalesByEmployee(int empCode)
        {
            List<SaleRecord> empSales = new List<SaleRecord>();
            foreach (var s in Sales)
            {
                if (s.EmployeeCode == empCode)
                    empSales.Add(s);
            }
            return empSales;
        }
    }

    // الكود الرئيسي class Program
    class Program
    {
        private static UserManager userManager = new UserManager();
        private static ProductManager productManager = new ProductManager();
        private static SaleManager saleManager = new SaleManager();
        private static BaseUserAccount currentUser;

        const int maxUsers = 1000;
        const int maxProducts = 1000;
        const int maxSales = 3000;

        static void Main(string[] args)
        {
            productManager.OnLowStock += ShowStockAlert;
            usDataFile();
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\nPlease Select Your Type:");
                Console.WriteLine("A- Admin");
                Console.WriteLine("B- Employee");
                Console.WriteLine("C- Exit");
                string choice = Console.ReadLine().ToUpper();

                if (choice == "C" || choice == "EXIT")
                {
                    exit = true;
                    Console.WriteLine("Exiting...");
                }
                else if (choice == "A" || choice == "ADMIN")
                {
                    if (dataValidation("admin"))
                    {
                        adminAccount();
                    }
                }
                else if (choice == "B" || choice == "EMPLOYEE")
                {
                    if (dataValidation("Sellers"))
                    {
                        employeeAccount();
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input!");
                }
            }
        }

        //  البيانات الي فرضناها من أسماء الأدمنز والموظفين والمنتجات
        static void usDataFile()
        {
            userManager.Users.Add(new AdminAccount("adam", "pal45s", 100));
            userManager.Users.Add(new AdminAccount("sarah", "b98try", 101));
            userManager.Users.Add(new AdminAccount("ali", "lvi245", 102));
            userManager.Users.Add(new AdminAccount("lina", "lili33", 103));

            userManager.Users.Add(new EmployeeAccount("yousef", "youyou3", 1));
            userManager.Users.Add(new EmployeeAccount("farah", "fafa458", 2));
            userManager.Users.Add(new EmployeeAccount("khalid", "lid629", 3));
            userManager.Users.Add(new EmployeeAccount("jack", "jk36sss", 4));
            userManager.Users.Add(new EmployeeAccount("khsem", "kmfi3423", 5));
            userManager.Users.Add(new EmployeeAccount("mila", "mimi3424", 6));

            userManager.Users.Add(new ManagerAccount("mohammed", "moh1234", 200));

            theProdExist(2001, "Face Cleanser", 500);
            theProdExist(2002, "Moisturizing Cream", 700);
            theProdExist(2003, "Sunscreen SOF50", 600);
            theProdExist(2004, "Vitamin C Serum", 450);
            theProdExist(2005, "Night Repair Cream", 550);
            theProdExist(2006, "Eye Contour Gel", 630);
        }

        // التحقق من تسجيل الدخول
        static bool dataValidation(string requiredRole)
        {
            while (true)
            {
                Console.Write("\nUsername: ");
                string name = Console.ReadLine();
                Console.Write("Password: ");
                string pass = Console.ReadLine();

                foreach (BaseUserAccount user in userManager.Users)
                {
                    if (user.IsActive && user.UserName == name && user.Password == pass)
                    {
                        if (user.Role != requiredRole)
                        {
                            Console.WriteLine("Role " + user.Role + " not authorized here.");
                            return false;
                        }
                        currentUser = user;
                        userManager.CurrentUser = user;
                        Console.WriteLine("Logged in: " + user.Role + " - " + user.UserName + " (Code: " + user.UserCode + ")");
                        return true;
                    }
                }
                Console.WriteLine("Invalid login. Type 'exit' to return.");
                if (Console.ReadLine().ToLower() == "exit")
                {
                    return false;
                }
            }
        }

        // قائمة Admin (يعني حساب الأدمن)
        static void adminAccount()
        {
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n=== Admin Menu ===");
                Console.WriteLine("A- Employee List");
                Console.WriteLine("B- Add Employee");
                Console.WriteLine("C- Toggle Account");
                Console.WriteLine("D- Add Product");
                Console.WriteLine("E- Edit Product Quantity");
                Console.WriteLine("F- Product List");
                Console.WriteLine("G- Product Sales");
                Console.WriteLine("H- Employee Sales");
                Console.WriteLine("I- Show All Users (Polymorphism)");
                Console.WriteLine("K- Exit");
                string choice = Console.ReadLine().ToUpper();

                switch (choice)
                {
                    case "A": employeeList(); break;
                    case "B": addEmployee(); break;
                    case "C": activeDeactiveAcc(); break;
                    case "D": addNewProd(); break;
                    case "E": editProdQuty(); break;
                    case "F": prodList(); break;
                    case "G": prodSaleList(); break;
                    case "H": empSaleList(); break;
                    case "I": userManager.DisplayUsersPolymorphism(); break;
                    case "K": exit = true; currentUser = null; break;
                    default: Console.WriteLine("Invalid choice"); break;
                }
            }
        }

        // قائمة Employee (يعني حساب الموظفين)
        static void employeeAccount()
        {
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n=== Employee Menu ===");
                Console.WriteLine("A- Make Sale");
                Console.WriteLine("B- My Sales");
                Console.WriteLine("D- Exit");
                string choice = Console.ReadLine().ToUpper();

                switch (choice)
                {
                    case "A": performSale(); break;
                    case "B": empMySaleList(); break;
                    case "D": exit = true; currentUser = null; break;
                    default: Console.WriteLine("Invalid choice"); break;
                }
            }
        }

        // قائمة الموظفين
        static void employeeList()
        {
            Console.WriteLine("\n=== Employee List ===");
            Console.WriteLine("Code\tName\t\tPassword\tRole\tActive");
            Console.WriteLine("=================================================");
            foreach (BaseUserAccount user in userManager.Users)
            {
                if (user.Role == "Sellers")
                {
                    Console.WriteLine(user.UserCode + "\t" + user.UserName + "\t\t" + user.Password + "\t" + user.Role + "\t" + user.IsActive);
                }
            }
        }

        // إضافة موظف
        static void addEmployee()
        {
            if (userManager.Users.Count >= maxUsers)
            {
                Console.WriteLine("No space for new accounts");
                return;
            }
            Console.Write("Employee code: ");
            if (!int.TryParse(Console.ReadLine(), out int code))
            {
                Console.WriteLine("Invalid code");
                return;
            }
            if (userManager.FindUserIndex(code) != -1)
            {
                Console.WriteLine("Code already exists");
                return;
            }
            string name = nameValidation();
            string pass = passValidation();
            Console.Write("Active? (true/false): ");
            bool active = Console.ReadLine().ToLower() == "true";

            userManager.Users.Add(new EmployeeAccount(name, pass, code, active));
            Console.WriteLine("Added: " + name + " (Code: " + code + ")");
        }

        // تفعيل/إلغاء تفعيل حساب
        static void activeDeactiveAcc()
        {
            Console.Write("Employee code: ");
            if (!int.TryParse(Console.ReadLine(), out int code))
            {
                Console.WriteLine("Invalid code");
                return;
            }
            int index = userManager.FindUserIndex(code);
            if (index != -1 && userManager.Users[index].Role == "Sellers")
            {
                BaseUserAccount user = userManager.Users[index];
                Console.WriteLine("Status for " + user.UserName + ": " + user.IsActive);
                Console.Write("activate/deactivate: ");
                string action = Console.ReadLine().ToLower();
                if (action == "activate")
                {
                    userManager.Users[index] = new EmployeeAccount(user.UserName, user.Password, user.UserCode, true);
                    Console.WriteLine("Account activated");
                }
                else if (action == "deactivate")
                {
                    userManager.Users[index] = new EmployeeAccount(user.UserName, user.Password, user.UserCode, false);
                    Console.WriteLine("Account deactivated");
                }
            }
            else
            {
                Console.WriteLine("Employee not found");
            }
        }

        // إضافة منتج
        static void addNewProd()
        {
            if (productManager.Count >= maxProducts)
            {
                Console.WriteLine("Storage full");
                return;
            }
            Console.Write("Product code: ");
            if (!int.TryParse(Console.ReadLine(), out int code))
            {
                Console.WriteLine("Invalid code");
                return;
            }
            if (!DataValidator.IsValidCode(code, productManager.Products))
            {
                Console.WriteLine("Code already exists");
                return;
            }
            Console.Write("Product name: ");
            string name = Console.ReadLine();
            Console.Write("Quantity: ");
            if (!int.TryParse(Console.ReadLine(), out int qty))
            {
                Console.WriteLine("Invalid quantity");
                return;
            }
            theProdExist(code, name, qty);
            Console.WriteLine("Product added successfully");
        }

        static void theProdExist(int code, string name, int qty)
        {
            productManager.AddProduct(new Product(code, name, qty));
        }

        // تعديل كمية المنتج
        static void editProdQuty()
        {
            Console.Write("Product code: ");
            if (!int.TryParse(Console.ReadLine(), out int code))
            {
                Console.WriteLine("Invalid code");
                return;
            }
            int index = productManager.FindProductIndex(code);
            if (index != -1)
            {
                Product prod = productManager.Products[index];
                int sold = saleManager.GetTotalSoldForProduct(code);
                Console.WriteLine("Current Quantity: " + prod.SuppliedQuantity);
                Console.WriteLine("Total Sold: " + sold);
                Console.Write("New quantity: ");
                if (int.TryParse(Console.ReadLine(), out int newQty) && newQty >= sold)
                {
                    prod.UpdateQuantity(newQty);
                    Console.WriteLine("Quantity updated");
                }
                else
                {
                    Console.WriteLine("Invalid quantity");
                }
            }
            else
            {
                Console.WriteLine("Product not found");
            }
        }

        // قائمة المنتجات
        static void prodList()
        {
            Console.WriteLine("\n=== Products List ===");
            Console.WriteLine("Code\tName\t\tSupplied\tSold\tAvailable");
            Console.WriteLine("=================================================");
            foreach (Product prod in productManager.Products)
            {
                int sold = saleManager.GetTotalSoldForProduct(prod.ProductCode);
                Console.WriteLine(prod.ProductCode + "\t" + prod.ProductName + "\t\t" + prod.SuppliedQuantity + "\t" + sold + "\t" + prod.AvailableQuantity);
            }
            Console.WriteLine("\nTotal Products: " + Product.TotalProducts);
        }

        // مبيعات منتج
        static void prodSaleList()
        {
            Console.Write("Product code: ");
            if (!int.TryParse(Console.ReadLine(), out int code))
            {
                Console.WriteLine("Invalid code");
                return;
            }
            Console.WriteLine("\n=== Product Sales ===");
            Console.WriteLine("SaleCode\tEmpCode\tProdCode\tQty");
            bool found = false;
            foreach (SaleRecord sale in saleManager.Sales)
            {
                if (sale.ProductCode == code)
                {
                    Console.WriteLine(sale.SaleCode + "\t" + sale.EmployeeCode + "\t" + sale.ProductCode + "\t" + sale.Quantity);
                    found = true;
                }
            }
            if (!found)
            {
                Console.WriteLine("No sales found");
            }
        }

        // مبيعات موظف
        static void empSaleList()
        {
            Console.Write("Employee code: ");
            if (!int.TryParse(Console.ReadLine(), out int code))
            {
                Console.WriteLine("Invalid code");
                return;
            }
            Console.WriteLine("\n=== Employee Sales ===");
            Console.WriteLine("SaleCode\tEmpCode\tProdCode\tQty");
            bool found = false;
            foreach (SaleRecord sale in saleManager.GetSalesByEmployee(code))
            {
                Console.WriteLine(sale.SaleCode + "\t" + sale.EmployeeCode + "\t" + sale.ProductCode + "\t" + sale.Quantity);
                found = true;
            }
            if (!found)
            {
                Console.WriteLine("No sales found");
            }
        }

        // إجراء بيع
        static void performSale()
        {
            if (currentUser == null)
            {
                Console.WriteLine("No user logged in");
                return;
            }
            if (saleManager.Sales.Count >= maxSales)
            {
                Console.WriteLine("Sales storage full");
                return;
            }
            Console.Write("Product code: ");
            if (!int.TryParse(Console.ReadLine(), out int code))
            {
                Console.WriteLine("Invalid code");
                return;
            }
            int index = productManager.FindProductIndex(code);
            if (index != -1)
            {
                Product prod = productManager.Products[index];
                Console.Write("Quantity (Available: " + prod.AvailableQuantity + "): ");
                if (!int.TryParse(Console.ReadLine(), out int qty))
                {
                    Console.WriteLine("Invalid quantity");
                    return;
                }
                if (qty > 0 && qty <= prod.AvailableQuantity)
                {
                    SaleRecord sale = new SaleRecord(currentUser.UserCode, code, qty);
                    saleManager.AddSale(sale);
                    productManager.RecordSale(code, qty);
                    Console.WriteLine("Sale recorded! Sale Code: " + sale.SaleCode);
                }
                else
                {
                    Console.WriteLine("Invalid quantity or insufficient stock");
                }
            }
            else
            {
                Console.WriteLine("Product not found");
            }
        }

        // مبيعاتي الشخصية
        static void empMySaleList()
        {
            if (currentUser == null)
            {
                Console.WriteLine("No user logged in");
                return;
            }
            Console.WriteLine("\n=== My Sales ===");
            Console.WriteLine("SaleCode\tEmpCode\tProdCode\tQty");
            bool found = false;
            foreach (SaleRecord sale in saleManager.GetSalesByEmployee(currentUser.UserCode))
            {
                Console.WriteLine(sale.SaleCode + "\t" + sale.EmployeeCode + "\t" + sale.ProductCode + "\t" + sale.Quantity);
                found = true;
            }
            if (!found)
            {
                Console.WriteLine("No sales found");
            }
        }

        static string nameValidation()
        {
            while (true)
            {
                Console.Write("Name (one word): ");
                string name = Console.ReadLine();
                if (DataValidator.IsValidName(name))
                {
                    return name;
                }
                Console.WriteLine("Name must be one word only");
            }
        }

        static string passValidation()
        {
            while (true)
            {
                Console.Write("Password (6+ chars, starts with letter): ");
                string pass = Console.ReadLine();
                if (DataValidator.IsValidPassword(pass))
                {
                    return pass;
                }
                Console.WriteLine("Invalid password format");
            }
        }

        static void ShowStockAlert(string name, int qty)
        {
            Console.WriteLine("Low stock alert: " + name + " (" + qty + " left)");
        }
    }
}
