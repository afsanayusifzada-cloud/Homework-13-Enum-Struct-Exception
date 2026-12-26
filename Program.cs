using System.Security.Cryptography.X509Certificates;
class Program
{
    static void Main()
    {
        Order order1 = new Order(1, "Alma", 5, 3.5m, PaymentMethod.Cash);
        order1.PrintInfo();
        order1.ChangeStatus(OrderStatus.Processing);
        order1.PrintInfo();
        order1.ChangeStatus(OrderStatus.Shipped);
        order1.PrintInfo();
        order1.ChangeStatus(OrderStatus.Delivered);
        order1.PrintInfo();
        Order order2 = new Order(2, "Armud", 3, 5.20m, PaymentMethod.Cash);
        order2.PrintInfo();
        order2.ChangeStatus(OrderStatus.Processing);
        order2.PrintInfo();
        order2.ChangeStatus(OrderStatus.Shipped);
        order2.PrintInfo();
        order2.ChangeStatus(OrderStatus.Delivered);
        order2.PrintInfo();
        Order order3 = new Order(3, "Banan", 5, 6.7m, PaymentMethod.BankTransfer);
        order3.PrintInfo();
        order3.ChangeStatus(OrderStatus.Cancelled);
        order3.PrintInfo();
        Order order4 = new Order(4, "Nar", 7, 5.20m, PaymentMethod.CreditCard);
        order4.PrintInfo();
        order4.ChangeStatus(OrderStatus.Processing);
        order4.PrintInfo();
        order4.ChangeStatus(OrderStatus.Cancelled);
        order4.PrintInfo();
        Console.WriteLine("Cemi qiymet: " + order1.CalculateTotalPrice());
        try
        {
            order1.ChangeStatus(OrderStatus.Cancelled);
        }
        catch (InvalidOrderException ex)
        {
            Console.WriteLine("Etibarsiz sifaris xetasi: " + ex.Message);
        }
        try
        {
            order3.ChangeStatus(OrderStatus.Processing);
        }
        catch (InvalidOrderException ex)
        {
            Console.WriteLine("Etibarsiz sifaris xetasi: " + ex.Message);
        }
        try
        {
            Order order5 = new Order(5, "", 2, 5.20m, PaymentMethod.Cash);
        }
        catch (InvalidOrderException ex)
        {
            Console.WriteLine("Etibarsiz sifaris xetasi: " + ex.Message);
        }
        try
        {
            Order order6 = new Order(6, "Portagal", 4, 5.20m, PaymentMethod.Cash);

            order6.ChangeStatus(OrderStatus.Shipped);
        }
        catch (InvalidOrderException ex)
        {
            Console.WriteLine("etibarsiz sifaris xetasi: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("Yoxlama bitdi");
        }
    }
}
enum OrderStatus
{
    Pending,
    Processing,
    Shipped,
    Delivered,
    Cancelled
}

enum PaymentMethod
{
    Cash,
    CreditCard,
    BankTransfer
}
class Order
{
    public int Id { get; set; }
    public string ProductName { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public OrderStatus Status { get; set; }
    public PaymentMethod PaymentMethod { get; set; }

    public Order(int id, string productName, int quantity, decimal price, PaymentMethod paymentMethod)
    {
        if (quantity <= 0)
        {
            throw new InvalidOrderException("Say sifir ve ya menfi ola bilmez");
        }
        if (price <= 0)
        {
            throw new InvalidOrderException("Qiymet sifir ve ya menfi ola bilmez");
        }
        if (string.IsNullOrEmpty(productName))
        {
            throw new InvalidOrderException("Mehsulun adi bos ola bilmez");
        }

        Id = id;
        ProductName = productName;
        Quantity = quantity;
        Price = price;
        PaymentMethod = paymentMethod;
        Status = OrderStatus.Pending;
    }
    public void ChangeStatus(OrderStatus newstatus)
    {
        if (Status == OrderStatus.Cancelled)
        {
            throw new InvalidOrderException("Legv edilmis sifarisin statusu deyisdirile bilmez");
        }
        if (Status == OrderStatus.Delivered && newstatus == OrderStatus.Cancelled)
        {
            throw new InvalidOrderException("Catdirilmis sifaris legv edile bilmez");
        }
        if (Status == OrderStatus.Pending && newstatus == OrderStatus.Processing)
        {
            Status = newstatus;
            return;
        }
        if (Status == OrderStatus.Processing && newstatus == OrderStatus.Shipped)
        {
            Status = newstatus;
            return;
        }
        if (Status == OrderStatus.Shipped && newstatus == OrderStatus.Delivered)
        {
            Status = newstatus;
            return;
        }
        if (Status == OrderStatus.Pending && newstatus == OrderStatus.Cancelled)
        {
            Status = newstatus;
            return;
        }
        if (Status == OrderStatus.Processing && newstatus == OrderStatus.Cancelled)
        {
            Status = newstatus;
            return;
        }
        throw new InvalidOrderException("Yanlis status kecidi");
    }
    public decimal CalculateTotalPrice()
    {
        return Quantity * Price;
    }
    public void PrintInfo()
    {
        Console.WriteLine(" Id: " + Id + " ProductName: " + ProductName + " Quantity: " + Quantity + " Price: " + Price + " Status: " + Status + " PaymentMethod: " + PaymentMethod + " Total: " + CalculateTotalPrice());
    }
}
class InvalidOrderException : Exception
{
    public InvalidOrderException(string message)
        : base(message)
    {

    }
}

