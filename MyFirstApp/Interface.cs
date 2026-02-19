// The Contract
// Anyone who signs this contract MUST have a 'ProcessPayment' method.
public interface IPaymentProcessor
{
    void ProcessPayment(decimal amount);
}


// Worker 1: Credit Card
public class CreditCardProcessor : IPaymentProcessor
{
    public void ProcessPayment(decimal amount)
    {
        Console.WriteLine($"Processing ${amount} via Credit Card (Visa/Mastercard)...");
    }
}

// Worker 2: PayPal
public class PayPalProcessor : IPaymentProcessor
{
    public void ProcessPayment(decimal amount)
    {
        Console.WriteLine($"Processing ${amount} via PayPal API...");
    }
}