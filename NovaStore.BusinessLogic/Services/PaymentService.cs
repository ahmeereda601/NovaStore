namespace NovaStore.BusinessLogic.Services;

public class PaymentService
{
    private static readonly string[] PaymentMethods = ["Cash", "Card", "Wallet"];

    public bool IsValidPaymentMethod(string paymentMethod)
    {
        return !string.IsNullOrWhiteSpace(paymentMethod)
            && PaymentMethods.Contains(paymentMethod);
    }

    public string GetPaymentMethodName(string paymentMethod)
    {
        return paymentMethod switch
        {
            "Cash" => "Cash on Delivery",
            "Card" => "Credit / Debit Card ",
            "Wallet" => "Mobile Wallet ",
            _ => "Unknown Payment Method"
        };
    }

    public string ProcessPayment(string paymentMethod)
    {
        if (!IsValidPaymentMethod(paymentMethod))
            return "Invalid payment method";

        return paymentMethod switch
        {
            "Cash" => "Cash on Delivery selected successfully.",
            "Card" => "Card payment selected successfully.",
            "Wallet" => "Mobile Wallet selected successfully.",
            _ => "Invalid payment method"
        };
    }
}
