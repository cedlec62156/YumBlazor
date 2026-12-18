using YumBlazor.Data.ViewModels;

namespace YumBlazor.Services
{
    public sealed record ShoppingCartItem(int ProductId, string Name, decimal UnitPrice, string? ImageUrl, int Quantity)
    {
        public decimal LineTotal => UnitPrice * Quantity;
    }

    public sealed class ShoppingCartService
    {
        private readonly Dictionary<int, ShoppingCartItem> _items = [];

        public event Action? Changed;

        public IReadOnlyCollection<ShoppingCartItem> Items => _items.Values.ToArray();
        public int ItemCount => _items.Values.Sum(item => item.Quantity);
        public decimal Total => _items.Values.Sum(item => item.LineTotal);

        public void Add(Products product)
        {
            if (_items.TryGetValue(product.Id, out var item))
            {
                _items[product.Id] = item with { Quantity = item.Quantity + 1 };
            }
            else
            {
                _items.Add(product.Id, new ShoppingCartItem(product.Id, product.Name, product.Price, product.ImageUrl, 1));
            }

            NotifyChanged();
        }

        public void SetQuantity(int productId, int quantity)
        {
            if (!_items.TryGetValue(productId, out var item))
            {
                return;
            }

            if (quantity <= 0)
            {
                _items.Remove(productId);
            }
            else
            {
                _items[productId] = item with { Quantity = quantity };
            }

            NotifyChanged();
        }

        public void Remove(int productId)
        {
            if (_items.Remove(productId))
            {
                NotifyChanged();
            }
        }

        public void Clear()
        {
            if (_items.Count == 0)
            {
                return;
            }

            _items.Clear();
            NotifyChanged();
        }

        private void NotifyChanged() => Changed?.Invoke();
    }
}
