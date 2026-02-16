using SharedKernel.Common;

namespace Inventory.Domain.ValueObjects;

public sealed class SKU : ValueObject
{
    public string Value { get; }

    public SKU(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("SKU cannot be empty", nameof(value));
        }

        Value = value.Trim().ToUpperInvariant();
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    public static implicit operator string(SKU sku) => sku.Value;
    public static explicit operator SKU(string value) => new(value);
}
