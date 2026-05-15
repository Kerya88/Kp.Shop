using Kp.Shop.Delivery.Models.Enums;
using Kp.Shop.Sale.Models.Enums;

namespace Kp.Shop.Sale.Models.ApiDtos;

public class ValidateShoppingCartRequest
{
    public long CustomerId { get; set; }
    public string? PromoCode { get; set; }
    public bool UseLoyaltyPoints { get; set; }
    public List<ValidateShoppingCartItemRequest> Items { get; set; } = [];
}

public class ValidateShoppingCartItemRequest
{
    public long ProductId { get; set; }
    public long SellerId { get; set; }
    public ProductType ProductType { get; set; }
    public int Quantity { get; set; }
    public ValidateShoppingCartBookingRequest? Booking { get; set; }
    public ValidateShoppingCartDeliveryRequest? Delivery { get; set; }
}

public class ValidateShoppingCartBookingRequest
{
    public DateTimeOffset Date { get; set; }
    public long SlotId { get; set; }
}

public class ValidateShoppingCartDeliveryRequest
{
    public DeliveryType Type { get; set; }
    public string Address { get; set; } = string.Empty;
}
