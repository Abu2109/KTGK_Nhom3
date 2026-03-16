using Abp.Zero.EntityFrameworkCore;
using TOEICWED.Authorization.Roles;
using TOEICWED.Authorization.Users;
using TOEICWED.MultiTenancy;
using Microsoft.EntityFrameworkCore;

namespace TOEICWED.EntityFrameworkCore;

public class TOEICWEDDbContext : AbpZeroDbContext<Tenant, Role, User, TOEICWEDDbContext>
{
    /* Define a DbSet for each entity of the application */

    public TOEICWEDDbContext(DbContextOptions<TOEICWEDDbContext> options)
        : base(options)
    {
    }
}
