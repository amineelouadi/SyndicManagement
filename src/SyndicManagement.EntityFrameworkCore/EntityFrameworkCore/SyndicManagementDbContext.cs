using Microsoft.EntityFrameworkCore;
using SyndicManagement.Appartements;
using SyndicManagement.AssembleeGenerales;
using SyndicManagement.Books;
using SyndicManagement.Charges;
using SyndicManagement.Coproprietaires;
using SyndicManagement.Immeubles;
using System.Reflection.Emit;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.BlobStoring.Database.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;

namespace SyndicManagement.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ConnectionStringName("Default")]
public class SyndicManagementDbContext :
    AbpDbContext<SyndicManagementDbContext>,
    ITenantManagementDbContext,
    IIdentityDbContext
{
    /* Add DbSet properties for your Aggregate Roots / Entities here. */

    // Charges
    public DbSet<Charge> Charges { get; set; }
    public DbSet<ChargeRepartition> ChargeRepartitions { get; set; }

    // Gestion des immeubles et appartements
    public DbSet<Immeuble> Immeubles { get; set; }
    public DbSet<Appartement> Appartements { get; set; }
    public DbSet<Coproprietaire> Coproprietaires { get; set; }

    public DbSet<AssembleeGenerale> AssembleesGenerales { get; set; }
    public DbSet<Votes> Votes { get; set; }


    public DbSet<Book> Books { get; set; }

    #region Entities from the modules

    /* Notice: We only implemented IIdentityProDbContext and ISaasDbContext
     * and replaced them for this DbContext. This allows you to perform JOIN
     * queries for the entities of these modules over the repositories easily. You
     * typically don't need that for other modules. But, if you need, you can
     * implement the DbContext interface of the needed module and use ReplaceDbContext
     * attribute just like IIdentityProDbContext and ISaasDbContext.
     *
     * More info: Replacing a DbContext of a module ensures that the related module
     * uses this DbContext on runtime. Otherwise, it will use its own DbContext class.
     */

    // Identity
    public DbSet<IdentityUser> Users { get; set; }
    public DbSet<IdentityRole> Roles { get; set; }
    public DbSet<IdentityClaimType> ClaimTypes { get; set; }
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }
    public DbSet<IdentityLinkUser> LinkUsers { get; set; }
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; }
    public DbSet<IdentitySession> Sessions { get; set; }

    // Tenant Management
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; }

    #endregion

    public SyndicManagementDbContext(DbContextOptions<SyndicManagementDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureFeatureManagement();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureTenantManagement();
        builder.ConfigureBlobStoring();
        
        builder.Entity<Book>(b =>
        {
            b.ToTable(SyndicManagementConsts.DbTablePrefix + "Books",
                SyndicManagementConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props
            b.Property(x => x.Name).IsRequired().HasMaxLength(128);
        });

        /* Configure your own tables/entities inside here */

        builder.Entity<Charge>(b =>
        {
            b.ToTable(SyndicManagementConsts.DbTablePrefix + "Charges", SyndicManagementConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(c => c.Montant).IsRequired();
            b.Property(c => c.Statut).IsRequired();
            b.Property(c => c.DateCreation).IsRequired();
        });

        builder.Entity<ChargeRepartition>(b =>
        {
            b.ToTable(SyndicManagementConsts.DbTablePrefix + "ChargeRepartitions", SyndicManagementConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(r => r.MontantDu).IsRequired();
            b.Property(r => r.MontantPaye).IsRequired();
            b.Property(r => r.StatutPaiement).IsRequired();
            b.Property(r => r.DateCreation).IsRequired();
        });

        // Immeuble, Appartement, Coproprietaire
        builder.Entity<Immeuble>(b =>
        {
            b.ToTable(SyndicManagementConsts.DbTablePrefix + "Immeubles", SyndicManagementConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(i => i.Nom).IsRequired();
        });

        builder.Entity<Appartement>(b =>
        {
            b.ToTable(SyndicManagementConsts.DbTablePrefix + "Appartements", SyndicManagementConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(a => a.Numero).IsRequired();
            b.Property(a => a.Tantiemes).IsRequired();
        });

        builder.Entity<Coproprietaire>(b =>
        {
            b.ToTable(SyndicManagementConsts.DbTablePrefix + "Coproprietaires", SyndicManagementConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(c => c.Nom).IsRequired();
            b.Property(c => c.Prenom).IsRequired();
        });

        builder.Entity<AssembleeGenerale>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Titre).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Type).HasConversion<string>();
            entity.Property(e => e.Statut).HasConversion<string>();
            entity.Property(e => e.Lieu).IsRequired().HasMaxLength(500);
            entity.Property(e => e.OrdreJour).IsRequired();

            entity.HasOne(e => e.Immeuble)
                .WithMany(i => i.AssembleesGenerales)
                .HasForeignKey(e => e.ImmeubleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Votes>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Sujet).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Decision).HasConversion<string>();

            entity.HasOne(e => e.AssembleeGenerale)
                .WithMany(ag => ag.Votes)
                .HasForeignKey(e => e.AssembleeGeneraleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Coproprietaire)
                .WithMany(c => c.Votes)
                .HasForeignKey(e => e.CoproprietaireId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
