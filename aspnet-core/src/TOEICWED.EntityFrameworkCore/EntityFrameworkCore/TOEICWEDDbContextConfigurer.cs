using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace TOEICWED.EntityFrameworkCore;

public static class TOEICWEDDbContextConfigurer
{
    public static void Configure(DbContextOptionsBuilder<TOEICWEDDbContext> builder, string connectionString)
    {
        builder.UseSqlServer(connectionString);
    }

    public static void Configure(DbContextOptionsBuilder<TOEICWEDDbContext> builder, DbConnection connection)
    {
        builder.UseSqlServer(connection);
    }
}
