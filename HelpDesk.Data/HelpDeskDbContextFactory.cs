using HelpDesk.Data.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Data
{
    // удобное создание контекста со строкой подключения
    public static class HelpDeskDbContextFactory
    {
        public static HelpDeskDbContext Create(string connectionString)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

            var options = new DbContextOptionsBuilder<HelpDeskDbContext>()
                .UseNpgsql(connectionString)
                .Options;

            return new HelpDeskDbContext(options);
        }
    }
}
