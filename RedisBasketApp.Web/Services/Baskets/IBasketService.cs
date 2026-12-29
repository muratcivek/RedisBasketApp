using RedisBasketApp.Web.DTOs.Baskets;

namespace RedisBasketApp.Web.Services.Baskets
{
    public interface IBasketService
    {
        Task<BasketTotalDto> GetBasketAsync();
        Task SaveBasketAsync(BasketTotalDto basketTotalDto);
        Task DeleteBasketAsync();
        Task AddBasketItemAsync(string productId);
        Task RemoveBasketItemAsync(string productId);
    }
}
