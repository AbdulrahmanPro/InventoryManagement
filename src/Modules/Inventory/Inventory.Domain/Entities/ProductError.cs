using SharedKernel.Common.Results;

namespace Inventory.Domain.Entities;

public static class ProductError
{
    public const int ProductType = 2;

    public static Error NotFound => Error.Create(ProductType, "Product.NotFound", "The product was not found.");
    public static Error NameRequired => Error.Create(ProductType, "Product.NameRequired", "Product name is required.");
    public static Error SkuRequired => Error.Create(ProductType, "Product.SkuRequired", "SKU is required.");
    public static Error InvalidSku => Error.Create(ProductType, "Product.InvalidSku", "The SKU provided is invalid.");
    public static Error InvalidPrice => Error.Create(ProductType, "Product.InvalidPrice", "The price provided is invalid.");
    public static Error NegativeQuantity => Error.Create(ProductType, "Product.NegativeQuantity", "Quantity cannot be negative.");
    public static Error NegativeLowStockThreshold => Error.Create(ProductType, "Product.NegativeLowStockThreshold", "Low stock threshold cannot be negative.");
    public static Error AlreadyActive => Error.Create(ProductType, "Product.AlreadyActive", "Product is already active.");
    public static Error AlreadyInactive => Error.Create(ProductType, "Product.AlreadyInactive", "Product is already inactive.");
}
