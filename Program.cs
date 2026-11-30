using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NationalBank;

public enum CustomerType
{
    Individual,
    Business
}

public enum AccountType
{
    Savings,
    Current,
    Business
}

public enum OwnershipType
{
    Primary,
    CoHolder
}

public enum AccountStatus
{
    Active,
    Closed
}

public enum TransactionType
{
    Deposit,
    Withdrawal,
    Transfer
}

public class Account
{
    public string AccountNumber { get; set; } = string.Empty;
    public decimal CurrentBalance { get; set; }
    public AccountType AccountType { get; set; }
    public DateTime OpeningDate { get; set; }
    public string BranchCode { get; set; } = string.Empty;

    public Branch? Branch { get; set; }
    public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}

public class Branch
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public int ManagerId { get; set; }

    public Manager? Manager { get; set; }
    public ICollection<Account> Accounts { get; set; } = new List<Account>();
}

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public CustomerType CustomerType { get; set; }

    public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();
}

public class CustomerAccount
{
    public int CustomerId { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public OwnershipType OwnershipType { get; set; }
    public DateTime OwnershipStartDate { get; set; }
    public AccountStatus AccountStatus { get; set; }

    public Customer? Customer { get; set; }
    public Account? Account { get; set; }
}

public class Manager
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }

    public Branch? Branch { get; set; }
}

public class Transaction
{
    public int TransactionNumber { get; set; }
    public DateTime TransactionDate { get; set; }
    public decimal Amount { get; set; }
    public TransactionType TransactionType { get; set; }
    public string? Note { get; set; }
    public string AccountNumber { get; set; } = string.Empty;

    public Account? Account { get; set; }
}

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.HasKey(a => a.AccountNumber);

        builder.Property(a => a.AccountNumber).HasMaxLength(20);
        builder.Property(a => a.CurrentBalance).HasPrecision(18, 2);
        builder.Property(a => a.AccountType).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(a => a.Branch)
            .WithMany(b => b.Accounts)
            .HasForeignKey(a => a.BranchCode)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.HasKey(b => b.Code);

        builder.Property(b => b.Code).HasMaxLength(10);
        builder.Property(b => b.Name).IsRequired().HasMaxLength(100);
        builder.Property(b => b.Address).IsRequired().HasMaxLength(200);
        builder.Property(b => b.PhoneNumber).IsRequired().HasMaxLength(20);

        builder.HasOne(b => b.Manager)
            .WithOne(m => m.Branch)
            .HasForeignKey<Branch>(b => b.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Branch { Code = "CAI-01", Name = "Cairo Main Branch", Address = "Tahrir Square, Cairo", PhoneNumber = "0225550001", ManagerId = 1 },
            new Branch { Code = "ALX-01", Name = "Alexandria Branch", Address = "Corniche Road, Alexandria", PhoneNumber = "0345550002", ManagerId = 2 });
    }
}

public class CustomerAccountConfiguration : IEntityTypeConfiguration<CustomerAccount>
{
    public void Configure(EntityTypeBuilder<CustomerAccount> builder)
    {
        builder.HasKey(ca => new { ca.CustomerId, ca.AccountNumber });

        builder.Property(ca => ca.OwnershipType).HasConversion<string>().HasMaxLength(20);
        builder.Property(ca => ca.AccountStatus).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(ca => ca.Customer)
            .WithMany(c => c.CustomerAccounts)
            .HasForeignKey(ca => ca.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ca => ca.Account)
            .WithMany(a => a.CustomerAccounts)
            .HasForeignKey(ca => ca.AccountNumber)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.FullName).IsRequired().HasMaxLength(100);
        builder.Property(c => c.NationalId).IsRequired().HasMaxLength(14);
        builder.Property(c => c.Email).IsRequired().HasMaxLength(150);
        builder.Property(c => c.PhoneNumber).IsRequired().HasMaxLength(20);
        builder.Property(c => c.Address).IsRequired().HasMaxLength(200);
        builder.Property(c => c.CustomerType).HasConversion<string>().HasMaxLength(20);

        builder.HasIndex(c => c.NationalId).IsUnique();
    }
}

public class ManagerConfiguration : IEntityTypeConfiguration<Manager>
{
    public void Configure(EntityTypeBuilder<Manager> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.FullName).IsRequired().HasMaxLength(100);
        builder.Property(m => m.Email).IsRequired().HasMaxLength(150);
        builder.Property(m => m.PhoneNumber).IsRequired().HasMaxLength(20);

        builder.HasData(
            new Manager { Id = 1, FullName = "Khaled Mahmoud", Email = "khaled.mahmoud@nationalbank.com", PhoneNumber = "01011111111", HireDate = new DateTime(2015, 3, 1) },
            new Manager { Id = 2, FullName = "Laila Fathy", Email = "laila.fathy@nationalbank.com", PhoneNumber = "01022222222", HireDate = new DateTime(2018, 9, 15) });
    }
}

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.HasKey(t => t.TransactionNumber);

        builder.Property(t => t.Amount).HasPrecision(18, 2);
        builder.Property(t => t.Note).HasMaxLength(250);
        builder.Property(t => t.TransactionType).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(t => t.Account)
            .WithMany(a => a.Transactions)
            .HasForeignKey(t => t.AccountNumber)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class BankContext : DbContext
{
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Manager> Managers => Set<Manager>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<CustomerAccount> CustomerAccounts => Set<CustomerAccount>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=(localdb)\\MSSQLLocalDB;Database=NationalBankDb;Trusted_Connection=True;TrustServerCertificate=True");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BankContext).Assembly);
    }
}

public static class Input
{
    public static void Print(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void Error(string message) => Print(message, ConsoleColor.Red);
    public static void Success(string message) => Print(message, ConsoleColor.Green);
    public static void Info(string message) => Print(message, ConsoleColor.Cyan);

    public static string ReadText(string label)
    {
        while (true)
        {
            Console.Write(label);
            string? value = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(value))
                return value;
            Error("This field cannot be empty.");
        }
    }

    public static int ReadInt(string label)
    {
        while (true)
        {
            Console.Write(label);
            if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
                return value;
            Error("Please enter a valid positive number.");
        }
    }

    public static string ReadDigits(string label, int minLength, int maxLength)
    {
        while (true)
        {
            string value = ReadText(label);
            if (value.All(char.IsDigit) && value.Length >= minLength && value.Length <= maxLength)
                return value;
            Error($"Please enter digits only ({minLength}-{maxLength} digits).");
        }
    }

    public static DateTime ReadDate(string label)
    {
        while (true)
        {
            Console.Write(label);
            if (DateTime.TryParseExact(Console.ReadLine(), "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime date)
                && date < DateTime.Today && date.Year > 1900)
                return date;
            Error("Please enter a valid past date in the format yyyy-MM-dd.");
        }
    }

    public static string ReadEmail(string label)
    {
        while (true)
        {
            string value = ReadText(label);
            if (value.Contains('@') && value.Contains('.') && !value.Contains(' '))
                return value;
            Error("Please enter a valid email address.");
        }
    }

    public static int ReadChoice(string title, params string[] options)
    {
        Console.WriteLine(title);
        for (int i = 0; i < options.Length; i++)
            Console.WriteLine($"    {i + 1}) {options[i]}");

        while (true)
        {
            Console.Write("  Choice: ");
            if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= options.Length)
                return choice;
            Error($"Please choose a number between 1 and {options.Length}.");
        }
    }
}

public class Program
{
    public static void Main()
    {
        using var db = new BankContext();
        db.Database.Migrate();

        while (true)
        {
            Console.Clear();
            ShowMenu();
            string? choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            if (choice == "0")
                break;

            switch (choice)
            {
                case "1": AddCustomer(db); break;
                case "2": OpenAccount(db); break;
                case "3": UpdateAccountStatus(db); break;
                case "4": RemoveAccount(db); break;
                case "5": ListCustomers(db); break;
                default: Input.Error("Invalid choice, please try again."); break;
            }

            db.ChangeTracker.Clear();
            Console.WriteLine();
            Console.WriteLine("Press any key to return to the menu...");
            Console.ReadKey(true);
        }

        Console.WriteLine("Goodbye.");
    }

    static void ShowMenu()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("   National Bank - Management");
        Console.WriteLine("========================================");
        Console.WriteLine("  1) Add a new Customer");
        Console.WriteLine("  2) Open a new Account for a Customer");
        Console.WriteLine("  3) Update Account Status (Active / Closed)");
        Console.WriteLine("  4) Remove an Account from a Customer");
        Console.WriteLine("  5) List all Customers (with accounts)");
        Console.WriteLine("  0) Exit");
        Console.WriteLine("----------------------------------------");
        Console.Write("  Enter choice: ");
    }

    static void AddCustomer(BankContext db)
    {
        Console.WriteLine("--- Add New Customer ---");
        string fullName = Input.ReadText("Full Name      : ");
        string nationalId = Input.ReadDigits("National ID    : ", 10, 14);
        DateTime dob = Input.ReadDate("Date of Birth  : (yyyy-MM-dd) ");
        string email = Input.ReadEmail("Email          : ");
        string phone = Input.ReadDigits("Phone          : ", 8, 15);
        string address = Input.ReadText("Address        : ");
        int type = Input.ReadChoice("Customer Type:", "Individual", "Business");

        if (db.Customers.Any(c => c.NationalId == nationalId))
        {
            Input.Error("A customer with this National ID already exists.");
            return;
        }

        var customer = new Customer
        {
            FullName = fullName,
            NationalId = nationalId,
            DateOfBirth = dob,
            Email = email,
            PhoneNumber = phone,
            Address = address,
            CustomerType = type == 1 ? CustomerType.Individual : CustomerType.Business
        };

        db.Customers.Add(customer);
        db.SaveChanges();
        Console.WriteLine();
        Input.Success($"Customer created successfully. CustomerId = {customer.Id}");
    }

    static void OpenAccount(BankContext db)
    {
        Console.WriteLine("--- Open New Account ---");
        string accountNumber = Input.ReadText("Account Number : ");
        int typeChoice = Input.ReadChoice("Account Type:", "Savings", "Current", "Business");
        string branchCode = Input.ReadText("Branch Code    : ").ToUpper();
        int customerId = Input.ReadInt("Customer Id    : ");
        int roleChoice = Input.ReadChoice("Ownership Role:", "Primary", "CoHolder");

        Input.Info($"Validating branch '{branchCode}' and customer #{customerId}...");

        var branch = db.Branches.Find(branchCode);
        if (branch == null)
        {
            Input.Error($"Branch '{branchCode}' does not exist.");
            return;
        }

        var customer = db.Customers.Find(customerId);
        if (customer == null)
        {
            Input.Error($"Customer #{customerId} does not exist.");
            return;
        }

        var role = roleChoice == 1 ? OwnershipType.Primary : OwnershipType.CoHolder;
        var account = db.Accounts.Find(accountNumber);

        if (account == null)
        {
            account = new Account
            {
                AccountNumber = accountNumber,
                AccountType = (AccountType)(typeChoice - 1),
                CurrentBalance = 0,
                OpeningDate = DateTime.Now,
                BranchCode = branchCode
            };
            db.Accounts.Add(account);
        }
        else if (db.CustomerAccounts.Any(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId))
        {
            Input.Error($"Customer {customerId} is already linked to account '{accountNumber}'.");
            return;
        }

        db.CustomerAccounts.Add(new CustomerAccount
        {
            CustomerId = customerId,
            AccountNumber = accountNumber,
            OwnershipType = role,
            OwnershipStartDate = DateTime.Now,
            AccountStatus = AccountStatus.Active
        });

        db.SaveChanges();
        Input.Success($"Account '{accountNumber}' linked to customer {customerId} as {role} owner.");
    }

    static void UpdateAccountStatus(BankContext db)
    {
        Console.WriteLine("--- Update Account Status ---");
        string accountNumber = Input.ReadText("Account Number : ");
        int customerId = Input.ReadInt("Customer Id    : ");

        var link = db.CustomerAccounts.Find(customerId, accountNumber);
        if (link == null)
        {
            Input.Error("No account with this number is linked to this customer.");
            return;
        }

        int choice = Input.ReadChoice("New Status:", "Active", "Closed");
        link.AccountStatus = choice == 1 ? AccountStatus.Active : AccountStatus.Closed;
        db.SaveChanges();
        Input.Success($"Status updated to {link.AccountStatus}.");
    }

    static void RemoveAccount(BankContext db)
    {
        Console.WriteLine("--- Remove Account From Customer ---");
        string accountNumber = Input.ReadText("Account Number : ");
        int customerId = Input.ReadInt("Customer Id    : ");

        var link = db.CustomerAccounts.Find(customerId, accountNumber);
        if (link == null)
        {
            Input.Error("No account with this number is linked to this customer.");
            return;
        }

        db.CustomerAccounts.Remove(link);
        db.SaveChanges();
        Input.Success("Ownership link deleted.");

        if (!db.CustomerAccounts.Any(ca => ca.AccountNumber == accountNumber))
        {
            var account = db.Accounts.Find(accountNumber);
            if (account != null)
            {
                db.Accounts.Remove(account);
                db.SaveChanges();
                Input.Info($"That was the last owner - account '{accountNumber}' was also removed.");
            }
        }
    }

    static void ListCustomers(BankContext db)
    {
        Console.WriteLine("--- All Customers ---");
        Console.WriteLine();

        var customers = db.Customers
            .Include(c => c.CustomerAccounts)
            .ThenInclude(ca => ca.Account)
            .ThenInclude(a => a!.Branch)
            .OrderBy(c => c.Id)
            .ToList();

        if (customers.Count == 0)
        {
            Console.WriteLine("  No customers found.");
            return;
        }

        foreach (var customer in customers)
        {
            Console.WriteLine($"  #{customer.Id} {customer.FullName} ({customer.CustomerType})");

            if (customer.CustomerAccounts.Count == 0)
            {
                Console.WriteLine("      (no accounts)");
                continue;
            }

            foreach (var ca in customer.CustomerAccounts)
            {
                var account = ca.Account!;
                Console.WriteLine(
                    $"      {account.AccountNumber,-10} {account.AccountType,-9} Balance: {account.CurrentBalance,12:N2}   {ca.OwnershipType,-9} {ca.AccountStatus,-7} @ {account.Branch!.Name}");
            }
        }
    }
}
