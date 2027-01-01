using Market.Application.Modules.Inventory.PurchaseOrders.Queries.GetPdf;

/// <summary>
/// Creates the PDF of a purchase order. The implementation (QuestPDF) is in Market.Infrastructure.
/// </summary>
namespace Market.Application.Abstractions
{
    public interface IPurchaseOrderPdfGenerator
    {
        byte[] Generate(PurchaseOrderPdfModel model);
    }
}