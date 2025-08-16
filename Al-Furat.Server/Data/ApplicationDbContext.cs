using Al_Furat.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<TeamMember> TeamMembers { get; set; }
    public DbSet<SocialLink> SocialLinks { get; set; }
    public DbSet<WorkProject> WorkProjects { get; set; }
    public DbSet<BlogPost> BlogPosts { get; set; }
    public DbSet<GalleryItem> GalleryItems { get; set; }
    public DbSet<LocalizedContent> LocalizedContents { get; set; }
    public DbSet<Image> Images { get; set; }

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

        modelBuilder.Entity<TeamMember>()
            .HasMany(t => t.TeamMemberTranslations)
            .WithMany()
            .UsingEntity(j => j.ToTable("TeamMemberLocalizedContents"));

        modelBuilder.Entity<WorkProject>()
            .HasMany(w => w.LocalizedContents)
            .WithMany()
            .UsingEntity(j => j.ToTable("WorkProjectLocalizedContents"));

        modelBuilder.Entity<BlogPost>()
            .HasMany(b => b.LocalizedContents)
            .WithMany()
            .UsingEntity(j => j.ToTable("BlogPostLocalizedContents"));

        modelBuilder.Entity<GalleryItem>()
            .HasMany(g => g.LocalizedContents)
            .WithMany()
            .UsingEntity(j => j.ToTable("GalleryItemLocalizedContents"));
    }
} 
 
 
 