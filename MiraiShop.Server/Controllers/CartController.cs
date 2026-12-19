using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiraiShop.Application.DTOs;
using MiraiShop.Application.Interfaces;
using MiraiShop.Domain.Entities;

namespace MiraiShop.Server.Controllers;

public class CartController : ControllerBase
{
    private readonly ICartService _cartService;
    private readonly IAuthService _authService;
    
    public CartController(ICartService cartService, IAuthService authService)
    {
        _cartService = cartService;
        _authService = authService;
    }
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> AddToCart(
        [FromBody] AddToCartRequest request)
    {
        // MemberId 從登入資訊取得，不由前端指定。
        var memberIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(memberIdClaim, out var memberId))
        {
            return Unauthorized();
        }

        var cart = new Cart
        {
            MemberId = memberId,
            ProductId = request.ProductId,
            Quantity = request.Quantity
        };

        await _cartService.AddAsync(cart);

        return Ok(new { message = "已加入購物車！" });
    }
}