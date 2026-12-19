namespace AkilliStok.Domain.Enums;

public enum StockMovementType
{
    Receipt = 1,
    AdjustmentIn = 2,
    AdjustmentOut = 3,
    TransferIn = 4,
    TransferOut = 5,
    Sale = 6,
    Return = 7
}

public static class StockMovementTypeExtensions
{
    public static bool IsInbound(this StockMovementType type) =>
        type is StockMovementType.Receipt
            or StockMovementType.AdjustmentIn
            or StockMovementType.TransferIn
            or StockMovementType.Return;
}