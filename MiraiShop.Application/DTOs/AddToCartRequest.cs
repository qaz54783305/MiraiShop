namespace MiraiShop.Application.DTOs;

public record AddToCartRequest(
    Guid ProductId,
    int Quantity);