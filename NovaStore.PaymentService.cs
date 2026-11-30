
namespace NovaStore.BusinessLogic.Services;

public class PaymentService
{
    private static readonly string[] PaymentMethods =
    {
        "Cash",
        "Card",
        "Wallet"
    };

    public bool IsValidPaymentMethod(string paymentMethod)
    {
        return !string.IsNullOrWhiteSpace(paymentMethod) &&
               PaymentMethods.Contains(paymentMethod);
    }

    public string GetPaymentMethodName(string paymentMethod)
    {
        return paymentMethod switch
        {
            "Cash" => "Cash on Delivery",
            "Card" => "Credit / Debit Card (Demo)",
            "Wallet" => "Mobile Wallet (Demo)",
            _ => "Unknown Payment Method"
        };
    }

    public string ProcessPayment(string paymentMethod)
    {
        if (!IsValidPaymentMethod(paymentMethod))
            return "Invalid payment method";

        return paymentMethod switch
        {
            "Cash" => "Cash on delivery selected.",
            "Card" => "Demo only. No real payment processed.",
            "Wallet" => "Demo only. No real payment processed.",
            _ => "Invalid payment method"
        };
    }
}
