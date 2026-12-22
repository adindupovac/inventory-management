namespace Market.Domain.Entities.Inventory
{
    public enum PurchaseOrderStatusType
    {
        Draft = 1,
        Sent = 2,
        PartiallyReceived = 3,
        Received = 4,
        Closed = 5,
        Cancelled = 6
    }
}