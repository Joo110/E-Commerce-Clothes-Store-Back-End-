using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ECommerce_BLL.Services;
using ECommerce_BLL.DTOS;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly CartService _cartService;

    public CartController(CartService cartService)
    {
        _cartService = cartService;
    }

    [HttpPost("add")]
    public async Task<IActionResult> AddToCart(CartItem cartDto)
    {
        await _cartService.AddToCartAsync(cartDto);
        return Ok(new { status = 200, message = "Item added to cart." });
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetCartByUser(string userId)
    {
        var cart = await _cartService.GetCartByUserAsync(userId);
        return Ok(new { status = 200, data = cart });
    }

    [HttpPut("update")]
    public async Task<IActionResult> UpdateCartItem(CartItem cartDto)
    {
        await _cartService.UpdateCartItemAsync(cartDto);
        return Ok(new { status = 200, message = "Cart item updated." });
    }

    [HttpDelete("remove/{cartItemId}")]
    public async Task<IActionResult> RemoveFromCart(int cartItemId)
    {
        await _cartService.RemoveFromCartAsync(cartItemId);
        return Ok(new { status = 200, message = $"Cart item {cartItemId} removed." });
    }
}