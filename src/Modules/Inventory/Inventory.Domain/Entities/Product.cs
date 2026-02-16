using Inventory.Domain.Enums;
using Inventory.Domain.Events;
using Inventory.Domain.ValueObjects;
using SharedKernel.Common;
using SharedKernel.Common.Results;

namespace Inventory.Domain.Entities;

public class Product : AggregateRoot
{
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public SKU Sku { get; private set; }
    public Money Price { get; private set; }
    public int Quantity { get; private set; }
    public int LowStockThreshold { get; private set; }
    public bool IsActive { get; private set; }

    private Product() : base()
    {
        Name = string.Empty;
        Description = null;
        Sku = new SKU("TEMP");
        Price = new Money(0m, "USD");
        Quantity = 0;
        LowStockThreshold = 0;
        IsActive = true;
    }

    private Product(
        string name,
        string? description,
        SKU sku,
        Money price,
        int initialQuantity,
        int lowStockThreshold) : base()
    {
        Name = name;
        Description = description;
        Sku = sku;
        Price = price;
        Quantity = initialQuantity;
        LowStockThreshold = lowStockThreshold;
        IsActive = true;
    }

    public static Result<Product> Create(
        string name,
        SKU sku,
        Money price,
        int initialQuantity,
        int lowStockThreshold = 0,
        string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return ProductError.NameRequired;
        }

        if (sku is null)
        {
            return ProductError.SkuRequired;
        }

        if (price is null || price.Amount < 0)
        {
            return ProductError.InvalidPrice;
        }

        if (initialQuantity < 0)
        {
            return ProductError.NegativeQuantity;
        }

        if (lowStockThreshold < 0)
        {
            return ProductError.NegativeLowStockThreshold;
        }

        var product = new Product(name.Trim(), description, sku, price, initialQuantity, lowStockThreshold);

        if (initialQuantity > 0)
        {
            product.AddDomainEvent(new ProductStockChangedDomainEvent(
                product.Id,
                0,
                initialQuantity,
                StockChangeReason.InitialStock));
        }

        if (lowStockThreshold > 0 && initialQuantity <= lowStockThreshold)
        {
            product.AddDomainEvent(new ProductLowStockDomainEvent(
                product.Id,
                initialQuantity,
                lowStockThreshold));
        }

        return product;
    }

    public Result<Updated> UpdateDetails(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return ProductError.NameRequired;
        }

        Name = name.Trim();
        Description = description;
        UpdatedAtUtc = DateTime.UtcNow;

        return ResultStatus.Updated;
    }

    public Result<Updated> UpdatePrice(Money newPrice)
    {
        if (newPrice is null || newPrice.Amount < 0)
        {
            return ProductError.InvalidPrice;
        }

        Price = newPrice;
        UpdatedAtUtc = DateTime.UtcNow;

        return ResultStatus.Updated;
    }

    public Result<Updated> AdjustStock(int quantityChange, StockChangeReason reason)
    {
        var newQuantity = Quantity + quantityChange;

        if (newQuantity < 0)
        {
            return ProductError.NegativeQuantity;
        }

        var oldQuantity = Quantity;
        Quantity = newQuantity;
        UpdatedAtUtc = DateTime.UtcNow;

        AddDomainEvent(new ProductStockChangedDomainEvent(Id, oldQuantity, newQuantity, reason));

        if (LowStockThreshold > 0 && newQuantity <= LowStockThreshold)
        {
            AddDomainEvent(new ProductLowStockDomainEvent(Id, newQuantity, LowStockThreshold));
        }

        return ResultStatus.Updated;
    }

    public Result<Updated> SetLowStockThreshold(int threshold)
    {
        if (threshold < 0)
        {
            return ProductError.NegativeLowStockThreshold;
        }

        LowStockThreshold = threshold;
        UpdatedAtUtc = DateTime.UtcNow;

        if (threshold > 0 && Quantity <= threshold)
        {
            AddDomainEvent(new ProductLowStockDomainEvent(Id, Quantity, threshold));
        }

        return ResultStatus.Updated;
    }

    public Result<Updated> Deactivate()
    {
        if (!IsActive)
        {
            return ProductError.AlreadyInactive;
        }

        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;

        return ResultStatus.Updated;
    }

    public Result<Updated> Activate()
    {
        if (IsActive)
        {
            return ProductError.AlreadyActive;
        }

        IsActive = true;
        UpdatedAtUtc = DateTime.UtcNow;

        return ResultStatus.Updated;
    }
}

