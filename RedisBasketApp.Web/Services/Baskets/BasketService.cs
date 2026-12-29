using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;
using RedisBasketApp.Web.DTOs.Baskets;
using RedisBasketApp.Web.Entities;
using RedisBasketApp.Web.Services.Products;
using RedisBasketApp.Web.Settings;
using StackExchange.Redis;

namespace RedisBasketApp.Web.Services.Baskets
{
    public class BasketService(RedisService _redisService, IHttpContextAccessor _httpContextAccessor,
                                UserManager<AppUser> _userManager, IProductService _productService) : IBasketService
    {

        private async Task<string> GetUserId()
        {
            var userName = _httpContextAccessor.HttpContext.User.Identity.Name;
            var user = await _userManager.FindByNameAsync(userName);
            return user.Id;
        }
        public async Task AddBasketItemAsync(string productId)
        {
            var basket = await GetBasketAsync();

            var product = await _productService.GetByIdAsync(productId);

            if (!basket.BasketItems.Any(x => x.ProductId == productId))
            {
                basket.BasketItems.Add(new BasketItemDto
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    ImageUrl = product.ImageUrl,
                    Price = product.Price,
                    Quantity = 1
                });
            }

            basket.BasketItems.FirstOrDefault(x => x.ProductId == productId).Quantity++;

            await SaveBasketAsync(basket);
        }

        public async Task DeleteBasketAsync()
        {
            var userId = await GetUserId();
            await _redisService.GetDb().KeyDeleteAsync(userId);
        }

        public async Task<BasketTotalDto> GetBasketAsync( )
        {
            var userId = await GetUserId();
            var basket = await _redisService.GetDb().StringGetAsync(userId);

            if(basket == RedisValue.Null)
            {
                return null;
            }

            return JsonConvert.DeserializeObject<BasketTotalDto>(basket);

        }

        public async Task RemoveBasketItemAsync(string productId)
        {
            var basket = await GetBasketAsync();

            var basketItem = basket.BasketItems.FirstOrDefault(x => x.ProductId == productId);
            if (basketItem != null)
            {
                basket.BasketItems.Remove(basketItem);
                await SaveBasketAsync(basket);
            }
        }

        public async Task DecreaseBasketItemAsync(string productId)
        {
            var basket = await GetBasketAsync();

            var basketItem = basket.BasketItems.FirstOrDefault(x => x.ProductId == productId);
            if (basketItem != null)
            {
                if (basketItem.Quantity > 1)
                {
                    basketItem.Quantity--;
                }
                else
                {
                    basket.BasketItems.Remove(basketItem);
                }
                await SaveBasketAsync(basket);
            }
        }

        public async Task SaveBasketAsync(BasketTotalDto basketTotalDto)
        {
            var userId = await GetUserId();
            await _redisService.GetDb().StringSetAsync(userId, JsonConvert.SerializeObject(basketTotalDto));
        }
    }
}
