using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Catalog.Products.Commands.Status
{
    public class SetProductStatusCommandHandler(IAppDbContext ctx)
        : IRequestHandler<SetProductStatusCommand, Unit>
    {
        public async Task<Unit> Handle(SetProductStatusCommand request, CancellationToken ct)
        {
            var product = await ctx.Products
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.Id == request.Id, ct)
                ?? throw new MarketNotFoundException($"Proizvod (ID={request.Id}) nije pronađen.");

            if (product.IsEnabled == request.IsEnabled)
                return Unit.Value;

            if (request.IsEnabled && !product.Category!.IsEnabled)
                throw new MarketBusinessRuleException
                    ("product.category.disabled",
                    $"Kategorija {product.Category.Name} je onemogućena, pa se proizvod ne može aktivirati.");

            product.IsEnabled = request.IsEnabled;
            await ctx.SaveChangesAsync(ct);

            return Unit.Value;
        }
    }
}