using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Market.Shared.Options
{
    /// <summary>
    /// "SupplierLogo" section: limits for supplier logo uploads.
    /// </summary>
    public sealed class SupplierLogoOptions
    {
        public const string SectionName = "SupplierLogo";

        /// <summary>
        /// Hard upper bound. [RequestSizeLimit] on the controller needs a compile-time constant,
        /// so it is built from this value; the configured size may never be larger (checked on startup).
        /// </summary>
        public const int AbsoluteMaxFileSizeBytes = 10 * 1024 * 1024;

        /// <summary>
        /// Largest accepted logo in bytes (default 2 MB).
        /// </summary>
        [Range(1, AbsoluteMaxFileSizeBytes)]
        public int MaxFileSizeBytes { get; init; } = 2 * 1024 * 1024;
    }
}