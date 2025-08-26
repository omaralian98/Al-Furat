using Al_Furat.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<TeamMember> TeamMembers { get; set; }
    
    public DbSet<SocialLink> SocialLinks { get; set; }
    public DbSet<WorkProject> WorkProjects { get; set; }
    
    public DbSet<WorkProjectContentBlock> WorkProjectContentBlocks { get; set; }
    public DbSet<BlogPost> BlogPosts { get; set; }
    public DbSet<GalleryItem> GalleryItems { get; set; }
    public DbSet<GalleryConfiguration> GalleryConfigurations { get; set; }
    public DbSet<Image> Images { get; set; }
    
    public DbSet<Message> Messages { get; set; }
    public DbSet<CompanyProfile> CompanyProfiles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TeamMember>()
            .HasOne(t => t.ProfileImage)
            .WithMany()
            .HasForeignKey(t => t.ProfileImageId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<WorkProject>()
            .HasOne(w => w.MainImage)
            .WithMany()
            .HasForeignKey(w => w.MainImageId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Owned<Dimension>();

        modelBuilder.Entity<WorkProjectTranslation>()
            .HasOne(t => t.WorkProjectContent)
            .WithOne(c => c.WorkProjectTranslation)
            .HasForeignKey<WorkProjectContent>(t => t.WorkProjectTranslationId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<WorkProjectContentBlock>()
            .HasOne(b => b.WorkProjectContent)
            .WithMany(c => c.WorkProjectContentBlocks)
            .HasForeignKey(b => b.WorkProjectContentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<WorkProjectContentBlock>()
            .HasOne(b => b.Image)
            .WithMany()
            .HasForeignKey(b => b.ImageId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<BlogPost>()
            .HasOne(b => b.FeaturedImage)
            .WithMany()
            .HasForeignKey(b => b.FeaturedImageId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<GalleryItem>()
            .HasOne(g => g.GalleryImage)
            .WithMany()
            .HasForeignKey(g => g.GalleryImageId)
            .OnDelete(DeleteBehavior.SetNull);
    }
} 
 
 
 