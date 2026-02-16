using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using Inventory.Domain.Events;
using Inventory.Domain.ValueObjects;
using Xunit;

namespace Inventory.Domain.Tests;

public class ProductTests
{
    [Fact]
    public void Create_WithValidData_SetsPropertiesAndEmitsInitialStockEvent()
    {
        var sku = new SKU("abc-123");
        var price = new Money(10.5m, "usd");

        var result = Product.Create("Widget", sku, price, 5, 0, "Test product");

        Assert.True(result.IsSuccess);
        var product = result.Value;
        Assert.Equal("Widget", product.Name);
        Assert.Equal("Test product", product.Description);
        Assert.Equal("ABC-123", product.Sku.Value);
        Assert.Equal(10.5m, product.Price.Amount);
        Assert.Equal("USD", product.Price.Currency);
        Assert.Equal(5, product.Quantity);
        Assert.True(product.IsActive);

        var stockEvent = Assert.Single(product.DomainEvents.OfType<ProductStockChangedDomainEvent>());
        Assert.Equal(0, stockEvent.OldQuantity);
        Assert.Equal(5, stockEvent.NewQuantity);
        Assert.Equal(StockChangeReason.InitialStock, stockEvent.Reason);
    }

    [Fact]
    public void Create_WhenBelowLowStockThreshold_EmitsLowStockEvent()
    {
        var sku = new SKU("sku-low");
        var price = new Money(1m, "usd");

        var result = Product.Create("Low Stock", sku, price, 3, 5);

        Assert.True(result.IsSuccess);
        var product = result.Value;

        var lowStockEvent = Assert.Single(product.DomainEvents.OfType<ProductLowStockDomainEvent>());
        Assert.Equal(3, lowStockEvent.CurrentQuantity);
        Assert.Equal(5, lowStockEvent.LowStockThreshold);
    }

    [Fact]
    public void Create_WithEmptyName_ReturnsError()
    {
        var result = Product.Create(" ", new SKU("sku"), new Money(1m, "usd"), 1);

        Assert.True(result.IsError);
        Assert.Equal(ProductError.NameRequired.Code, result.TopError.Code);
    }

    [Fact]
    public void AdjustStock_WhenBelowZero_ReturnsErrorAndKeepsQuantity()
    {
        var product = CreateProduct(2, 0);
        product.ClearDomainEvents();

        var result = product.AdjustStock(-3, StockChangeReason.Sale);

        Assert.True(result.IsError);
        Assert.Equal(2, product.Quantity);
        Assert.Empty(product.DomainEvents);
    }

    [Fact]
    public void AdjustStock_WhenCrossingLowStock_EmitsEvents()
    {
        var product = CreateProduct(10, 5);
        product.ClearDomainEvents();

        var result = product.AdjustStock(-6, StockChangeReason.Sale);

        Assert.True(result.IsSuccess);
        Assert.Equal(4, product.Quantity);

        var stockEvent = Assert.Single(product.DomainEvents.OfType<ProductStockChangedDomainEvent>());
        Assert.Equal(10, stockEvent.OldQuantity);
        Assert.Equal(4, stockEvent.NewQuantity);
        Assert.Equal(StockChangeReason.Sale, stockEvent.Reason);

        var lowStockEvent = Assert.Single(product.DomainEvents.OfType<ProductLowStockDomainEvent>());
        Assert.Equal(4, lowStockEvent.CurrentQuantity);
        Assert.Equal(5, lowStockEvent.LowStockThreshold);
    }

    private static Product CreateProduct(int initialQuantity, int lowStockThreshold)
    {
        var result = Product.Create(
            "Item",
            new SKU("sku-1"),
            new Money(5m, "usd"),
            initialQuantity,
            lowStockThreshold);

        Assert.True(result.IsSuccess);
        return result.Value;
    }
}
