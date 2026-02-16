namespace Inventory.Domain.Enums;

public enum StockChangeReason
{
    InitialStock = 0,
    Restock = 1,
    Sale = 2,
    Adjustment = 3,
    Return = 4
}
