using OrderManagement.Application.DTOs;
using OrderManagement.Application.Exceptions;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Validators
{
    /// <summary>
    /// Validates the request at the application boundary and reports ALL errors at once (HTTP 400).
    /// Domain invariants are still enforced by Order / OrderItem as the second line of defense.
    /// </summary>
    internal static class OrderInputValidator
    {
        public static (string CustomerName, IReadOnlyList<OrderItemData> Items) ValidateAndMap(
            string? customerName,
            IReadOnlyList<OrderItemInput?>? items)
        {
            var errors = new Dictionary<string, List<string>>();

            void AddError(string key, string message)
            {
                if (!errors.TryGetValue(key, out var list))
                    errors[key] = list = [];
                list.Add(message);
            }

            var name = customerName?.Trim();
            if (string.IsNullOrEmpty(name))
                AddError("customerName", "Customer name is required.");
            else if (name.Length > Order.CustomerNameMaxLength)
                AddError("customerName", $"Customer name can have at most {Order.CustomerNameMaxLength} characters.");

            var mapped = new List<OrderItemData>();

            if (items is null || items.Count == 0)
            {
                AddError("items", "Order must contain at least one item.");
            }
            else
            {
                for (var i = 0; i < items.Count; i++)
                {
                    var item = items[i];
                    if (item is null)
                    {
                        AddError($"items[{i}]", "Item is required.");
                        continue;
                    }

                    var productName = item.ProductName?.Trim();
                    if (string.IsNullOrEmpty(productName))
                        AddError($"items[{i}].productName", "Product name is required.");
                    else if (productName.Length > OrderItem.ProductNameMaxLength)
                        AddError($"items[{i}].productName", $"Product name can have at most {OrderItem.ProductNameMaxLength} characters.");

                    if (item.Quantity <= 0)
                        AddError($"items[{i}].quantity", "Quantity must be greater than zero.");

                    if (item.UnitPrice < 0)
                        AddError($"items[{i}].unitPrice", "Unit price cannot be negative.");
                    else if (decimal.Round(item.UnitPrice, OrderItem.PriceScale) != item.UnitPrice)
                        AddError($"items[{i}].unitPrice", $"Unit price can have at most {OrderItem.PriceScale} decimal places.");

                    mapped.Add(new OrderItemData(productName ?? string.Empty, item.Quantity, item.UnitPrice));
                }
            }

            if (errors.Count > 0)
                throw new RequestValidationException(errors.ToDictionary(e => e.Key, e => e.Value.ToArray()));

            return (name!, mapped);
        }
    }
}
