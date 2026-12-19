using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Settings.AppSettings.Common
{
    public static class AppSettingsReader
    {
        public static async Task<int> GetDefaultMinStockLevelAsync(IAppDbContext db, CancellationToken ct)
        {
            return await db.AppSettings
                .Where(x => x.Id == AppSettingsEntity.SingletonId)
                .Select(x => x.DefaultMinStockLevel)
                .FirstOrDefaultAsync(ct);
        }
    }
}