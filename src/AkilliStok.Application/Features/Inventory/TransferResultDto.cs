namespace AkilliStok.Application.Features.Inventory;

public record TransferResultDto(
    Guid TransferId,
    StockMovementDto Outgoing,
    StockMovementDto Incoming);