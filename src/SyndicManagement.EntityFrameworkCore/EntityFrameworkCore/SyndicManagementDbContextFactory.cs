using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace SyndicManagement.EntityFrameworkCore;

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class SyndicManagementDbContextFactory : IDesignTimeDbContextFactory<SyndicManagementDbContext>
{
    public SyndicManagementDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        
        SyndicManagementEfCoreEntityExtensionMappings.Configure();

        var builder = new DbContextOptionsBuilder<SyndicManagementDbContext>()
            .UseSqlServer(configuration.GetConnectionString("Default"));
        
        return new SyndicManagementDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../SyndicManagement.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false);

        return builder.Build();
    }
}
