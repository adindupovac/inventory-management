using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Catalog.Products.Commands.Status
{
    public class SetProductStatusCommand : IRequest<Unit>
    {
        [JsonIgnore]
        public int Id { get; set; }

        /// <summary>true = activate, false = deactivate.</summary>
        public required bool IsEnabled { get; set; }
    }
}