
using System;
using System.Collections.Generic;
using System.Linq;

// ==========================================
// SMARTCART E-COMMERCE MANAGEMENT SYSTEM
// Design Pattern: Factory Method
// ==========================================

// 1. PRODUCT MODEL
public record Product(
    int Id,
    string Name,
    decimal Price
);

// 2. PAYMENT RESULT MODEL
public record PaymentResult(
    bool Success,
    string Method,
    decimal Amount,
    string TransactionId,
    string Message
);

// 3. PRODUCT INTERFACE
public interface IPayment
{
    PaymentResult ProcessPayment(decimal amount);
}

// 4. CONCRETE PRODUCT: CREDIT CARD
public class CreditCardPayment : IPayment
{
    private const decimal PaymentLimit = 5000m;

    public PaymentResult ProcessPayment(decimal amount)
    {
        Console.WriteLine("\nProcessing credit card payment...");
        Console.WriteLine("Validating transaction amount...");

        if (amount <= 0 || amount > PaymentLimit)
        {
            return new PaymentResult(
                false,
                "Credit Card",
                amount,
                "-",
                "Invalid amount or credit limit exceeded."
            );
        }

        return new PaymentResult(
            true,
            "Credit Card",
            amount,
            "CC-" + Guid.NewGuid().ToString("N")[..8]
                .ToUpperInvariant(),
            "Credit card payment successful."
        );
    }
}

// 5. CONCRETE PRODUCT: ONLINE BANKING
public class OnlineBankingPayment : IPayment
{
    private const decimal AvailableBalance = 3000m;

    public PaymentResult ProcessPayment(decimal amount)
    {
        Console.WriteLine("\nProcessing online banking payment...");
        Console.WriteLine("Checking simulated bank balance...");

        if (amount <= 0 || amount > AvailableBalance)
        {
            return new PaymentResult(
                false,
                "Online Banking",
                amount,
                "-",
                "Invalid amount or insufficient bank balance."
            );
        }

        return new PaymentResult(
            true,
            "Online Banking",
            amount,
            "OB-" + Guid.NewGuid().ToString("N")[..8]
                .ToUpperInvariant(),
            "Online banking payment successful."
        );
    }
}

// 6. CONCRETE PRODUCT: E-WALLET
public class EWalletPayment : IPayment
{
    private const decimal WalletBalance = 500m;

    public PaymentResult ProcessPayment(decimal amount)
    {
        Console.WriteLine("\nProcessing e-wallet payment...");
        Console.WriteLine("Checking simulated wallet balance...");

        if (amount <= 0 || amount > WalletBalance)
        {
            return new PaymentResult(
                false,
                "E-Wallet",
                amount,
                "-",
                "Invalid amount or insufficient wallet balance."
            );
        }

        return new PaymentResult(
            true,
            "E-Wallet",
            amount,
            "EW-" + Guid.NewGuid().ToString("N")[..8]
                .ToUpperInvariant(),
            "E-wallet payment successful."
        );
    }
}

// 7. ABSTRACT CREATOR
public abstract class PaymentFactory
{
    // Factory Method
    public abstract IPayment CreatePayment();
}

// 8. CONCRETE CREATOR: CREDIT CARD
public class CreditCardFactory : PaymentFactory
{
    public override IPayment CreatePayment()
    {
        return new CreditCardPayment();
    }
}

// 9. CONCRETE CREATOR: ONLINE BANKING
public class OnlineBankingFactory : PaymentFactory
{
    public override IPayment CreatePayment()
    {
        return new OnlineBankingPayment();
    }
}

// 10. CONCRETE CREATOR: E-WALLET
public class EWalletFactory : PaymentFactory
{
    public override IPayment CreatePayment()
    {
        return new EWalletPayment();
    }
}

// 11. CHECKOUT SERVICE
public class CheckoutService
{
    public PaymentResult Checkout(
        PaymentFactory factory,
        decimal amount)
    {
        // Create payment object through Factory Method
        IPayment payment = factory.CreatePayment();

        // Execute payment through the common interface
        return payment.ProcessPayment(amount);
    }
}

// 12. MAIN APPLICATION
public class Program
{
    private static readonly List<Product> Products = new()
    {
        new Product(1, "Wireless Headphones", 129.00m),
        new Product(2, "Mechanical Keyboard", 199.00m),
        new Product(3, "Wireless Mouse", 79.00m),
        new Product(4, "Smart Watch", 299.00m),
        new Product(5, "Power Bank", 89.00m),
        new Product(6, "Bluetooth Speaker", 149.00m)
    };

    private static readonly Dictionary<int, int> Cart = new();

    // Read and validate integer input
    private static int ReadInteger(
        string prompt,
        int min,
        int max)
    {
        while (true)
        {
            Console.Write(prompt);

            string? input = Console.ReadLine();

            if (input == null)
            {
                throw new InvalidOperationException(
                    "Input stream closed."
                );
            }

            if (int.TryParse(input, out int value)
                && value >= min
                && value <= max)
            {
                return value;
            }

            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine(
                $"Please enter a number between {min} and {max}."
            );

            Console.ResetColor();
        }
    }

    // Display available products
    private static void DisplayProducts()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;

        Console.WriteLine(
            "\n================================================"
        );

        Console.WriteLine(
            "                PRODUCT CATALOG"
        );

        Console.WriteLine(
            "================================================"
        );

        Console.ResetColor();

        Console.WriteLine(
            $"{"ID",-5} {"Product",-27} {"Price (RM)",12}"
        );

        Console.WriteLine(new string('-', 48));

        foreach (Product product in Products)
        {
            Console.WriteLine(
                $"{product.Id,-5} " +
                $"{product.Name,-27} " +
                $"{product.Price,12:F2}"
            );
        }

        Console.WriteLine(new string('-', 48));

        Console.WriteLine("0. Proceed to checkout");
    }

    // Add selected products to shopping cart
    private static void SelectProducts()
    {
        while (true)
        {
            DisplayProducts();

            int productId = ReadInteger(
                "\nSelect product ID: ",
                0,
                Products.Count
            );

            if (productId == 0)
            {
                if (Cart.Count == 0)
                {
                    Console.WriteLine(
                        "Your shopping cart is empty."
                    );

                    continue;
                }

                break;
            }

            Product product = Products.First(
                p => p.Id == productId
            );

            int quantity = ReadInteger(
                "Enter quantity: ",
                1,
                100
            );

            if (Cart.ContainsKey(productId))
            {
                Cart[productId] += quantity;
            }
            else
            {
                Cart.Add(productId, quantity);
            }

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine(
                $"\n{quantity} x {product.Name} added to cart."
            );

            Console.ResetColor();
        }
    }

    // Display shopping cart and calculate total
    private static decimal DisplayCart()
    {
        decimal total = 0m;

        Console.ForegroundColor = ConsoleColor.Cyan;

        Console.WriteLine(
            "\n================================================"
        );

        Console.WriteLine(
            "                 SHOPPING CART"
        );

        Console.WriteLine(
            "================================================"
        );

        Console.ResetColor();

        Console.WriteLine(
            $"{"Product",-24} {"Qty",5} {"Subtotal",14}"
        );

        Console.WriteLine(new string('-', 48));

        foreach (var item in Cart)
        {
            Product product = Products.First(
                p => p.Id == item.Key
            );

            decimal subtotal =
                product.Price * item.Value;

            total += subtotal;

            Console.WriteLine(
                $"{product.Name,-24} " +
                $"{item.Value,5} " +
                $"{subtotal,14:F2}"
            );
        }

        Console.WriteLine(new string('-', 48));

        Console.ForegroundColor = ConsoleColor.Yellow;

        Console.WriteLine(
            $"TOTAL AMOUNT: RM {total:F2}"
        );

        Console.ResetColor();

        return total;
    }

    // Select appropriate concrete factory
    private static PaymentFactory? SelectFactory()
    {
        Console.WriteLine(
            "\n=============== PAYMENT METHODS ==============="
        );

        Console.WriteLine("1. Credit Card");
        Console.WriteLine("2. Online Banking");
        Console.WriteLine("3. E-Wallet");
        Console.WriteLine("0. Cancel Payment");

        int choice = ReadInteger(
            "\nSelect payment method: ",
            0,
            3
        );

        return choice switch
        {
            1 => new CreditCardFactory(),
            2 => new OnlineBankingFactory(),
            3 => new EWalletFactory(),
            _ => null
        };
    }

    // Display payment receipt or failure message
    private static void DisplayPaymentResult(
        PaymentResult result)
    {
        Console.ForegroundColor = result.Success
            ? ConsoleColor.Green
            : ConsoleColor.Red;

        Console.WriteLine(
            "\n================================================"
        );

        Console.WriteLine(
            result.Success
                ? "              PAYMENT SUCCESSFUL"
                : "                PAYMENT FAILED"
        );

        Console.WriteLine(
            "================================================"
        );

        Console.ResetColor();

        Console.WriteLine(
            $"Payment Method : {result.Method}"
        );

        Console.WriteLine(
            $"Amount         : RM {result.Amount:F2}"
        );

        Console.WriteLine(
            $"Transaction ID : {result.TransactionId}"
        );

        Console.WriteLine(
            $"Date and Time  : {DateTime.Now:dd/MM/yyyy HH:mm:ss}"
        );

        Console.WriteLine(
            $"Status         : {(result.Success ? "SUCCESS" : "FAILED")}"
        );

        Console.WriteLine(
            $"Message        : {result.Message}"
        );

        Console.WriteLine(
            "================================================"
        );
    }

    // Application entry point
    public static void Main()
    {
        Console.ForegroundColor = ConsoleColor.Green;

        Console.WriteLine(
            "================================================"
        );

        Console.WriteLine(
            "          WELCOME TO SMARTCART"
        );

        Console.WriteLine(
            "       E-COMMERCE MANAGEMENT SYSTEM"
        );

        Console.WriteLine(
            "         FACTORY METHOD PATTERN"
        );

        Console.WriteLine(
            "================================================"
        );

        Console.ResetColor();

        Console.WriteLine(
            "\nAll payments are simulated for demonstration."
        );

        var checkoutService = new CheckoutService();

        try
        {
            while (true)
            {
                Cart.Clear();

                // Shopping cart process
                SelectProducts();

                decimal total = DisplayCart();

                // Payment processing
                while (true)
                {
                    PaymentFactory? factory = SelectFactory();

                    if (factory == null)
                    {
                        Console.WriteLine(
                            "\nPayment cancelled."
                        );

                        break;
                    }

                    Console.WriteLine(
                        $"\nSelected Factory: {factory.GetType().Name}"
                    );

                    // Execute payment through Factory Method
                    PaymentResult result =
                        checkoutService.Checkout(
                            factory,
                            total
                        );

                    DisplayPaymentResult(result);

                    if (result.Success)
                    {
                        Console.WriteLine(
                            "\nYour purchase has been confirmed."
                        );

                        Cart.Clear();

                        break;
                    }

                    Console.WriteLine(
                        "\nPlease select another payment method."
                    );
                }

                Console.Write(
                    "\nWould you like to shop again? (y/n): "
                );

                if (!string.Equals(
                    Console.ReadLine()?.Trim(),
                    "y",
                    StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }
            }
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.ForegroundColor = ConsoleColor.Cyan;

        Console.WriteLine(
            "\nThank you for shopping with SmartCart!"
        );

        Console.ResetColor();
    }
}
