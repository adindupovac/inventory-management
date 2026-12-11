using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Catalog.Products.Commands.Status
{
    public class SetProductStatusCommandValidator : AbstractValidator<SetProductStatusCommand>
    {
        public SetProductStatusCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
        }
    }
}