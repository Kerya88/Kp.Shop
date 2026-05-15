using Kp.Shop.Sale.Models.Enums;

namespace Kp.Shop.Sale.Models.ApiDtos;

public class ValidateShoppingCartResponse
{
    public long? QuoteId { get; set; }
    public bool Valid { get; set; }
    public CurrencyType Currency { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountTotal { get; set; }
    public decimal DeliveryTotal { get; set; }
    public ValidateShoppingCartLoyaltyResponse Loyalty { get; set; } = new();
    public decimal Total { get; set; }
    public List<ValidateShoppingCartItemResponse> Items { get; set; } = [];
    public List<ValidateShoppingCartWarningResponse> Warnings { get; set; } = [];
    public List<ValidateShoppingCartErrorResponse> Errors { get; set; } = [];
    public string CorrelationId { get; set; } = string.Empty;
}

public class ValidateShoppingCartLoyaltyResponse
{
    public long CustomerId { get; set; }
    public decimal Balance { get; set; }
    public decimal PointsApplied { get; set; }
    public decimal MoneyDiscount { get; set; }
    public List<string> Warnings { get; set; } = [];
}

public class ValidateShoppingCartItemResponse
{
    public long ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Total { get; set; }
    public ProductAvailabilityStatus AvailabilityStatus { get; set; }
    public bool LoyaltyEligible { get; set; }
}

public class ValidateShoppingCartWarningResponse
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public class ValidateShoppingCartErrorResponse
{
    public long? ProductId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
