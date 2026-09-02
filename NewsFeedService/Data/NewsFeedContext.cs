using Microsoft.EntityFrameworkCore;
using NewsFeedApp.Data.Entities;

namespace NewsFeedApp.Data;

public class NewsFeedContext(DbContextOptions<NewsFeedContext> options) : DbContext(options)
{
	public DbSet<NewsFeedItem> NewsFeedItems { get; set; }
	public DbSet<User> Users => Set<User>();
	public DbSet<Category> Categories => Set<Category>();
	public DbSet<Tag> Tags => Set<Tag>();
	public DbSet<NewsFeedItemTag> NewsFeedItemTags => Set<NewsFeedItemTag>();
	public DbSet<Comment> Comments => Set<Comment>();
	public DbSet<Media> Media => Set<Media>();
	public DbSet<Reaction> Reactions => Set<Reaction>();
	public DbSet<Revision> Revisions => Set<Revision>();
	public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

	protected override void OnConfiguring(DbContextOptionsBuilder o)
	{
		// Configuration is provided by DI (Program.cs). Keep method empty to avoid hard-coded providers.
		if (!o.IsConfigured)
		{
			// fallback to configuration from environment variable if needed
			var cs = Environment.GetEnvironmentVariable("DEFAULT_CONNECTION") ?? "Data Source=newsfeed.db";
			o.UseSqlite(cs);
		}
	}

	protected override void OnModelCreating(ModelBuilder b)
	{
		b.Entity<User>(entity =>
		{
			entity.ToTable("users");
			entity.Property(u => u.Id).HasColumnName("id");
			entity.HasKey(u => u.Id);
			entity.Property(u => u.IsActive).IsRequired().HasColumnType("boolean").HasColumnName("is_active");
			entity.Property(u => u.CreatedAt).IsRequired().HasColumnType("timestamp").HasColumnName("created_at");
			entity.Property(u => u.UpdatedAt).HasColumnType("timestamp").HasColumnName("updated_at");
			entity.Property(u => u.DeletedAt).HasColumnType("timestamp").HasColumnName("deleted_at");
			entity.Property(u => u.UpdatedBy).HasColumnType("varchar(50)").HasColumnName("updated_by");

			entity.Property(u => u.Name).HasColumnType("varchar(100)").HasColumnName("name");
			entity.Property(u => u.LeadSource).HasColumnType("varchar(100)").HasColumnName("lead_source");
			entity.Property(u => u.DateOfBirth).HasColumnType("date").HasColumnName("dob");
		});

		b.Entity<NewsFeedItem>(entity =>
		{
			entity.ToTable("news_feed_items");
			entity.Property(n => n.Id).HasColumnName("id");
			entity.HasKey(n => n.Id);

			entity.Property(n => n.IsActive).IsRequired().HasColumnType("boolean").HasColumnName("is_active");
			entity.Property(n => n.CreatedAt).IsRequired().HasColumnType("timestamp").HasColumnName("created_at");
			entity.Property(n => n.UpdatedAt).HasColumnType("timestamp").HasColumnName("updated_at");
			entity.Property(n => n.DeletedAt).HasColumnType("timestamp").HasColumnName("deleted_at");
			entity.Property(n => n.UpdatedBy).HasColumnType("varchar(50)").HasColumnName("updated_by");

			entity.Property(n => n.Title).HasColumnType("varchar(500)").HasColumnName("title");
			entity.Property(n => n.AuthorName).HasColumnType("varchar(200)").HasColumnName("author_name");
			entity.Property(n => n.Body).HasColumnType("text").HasColumnName("body");
			entity.Property(n => n.DateCreated).HasColumnType("timestamp").HasColumnName("date_created");
			entity.Property(n => n.AllowComments).HasColumnType("boolean").HasColumnName("allow_comments");

			entity.HasOne(n => n.CreatedBy)
				.WithMany(u => u.NewsFeedItems)
				.HasForeignKey(n => n.CreatedById)
				.OnDelete(DeleteBehavior.SetNull);

			entity.HasOne(n => n.Category)
				.WithMany(c => c.NewsFeedItems)
				.HasForeignKey(n => n.CategoryId)
				.OnDelete(DeleteBehavior.SetNull);
		});

		b.Entity<Category>(entity =>
		{
			entity.ToTable("categories");
			entity.HasKey(c => c.Id);
			entity.Property(c => c.Name).HasColumnType("varchar(200)").HasColumnName("name");
			entity.Property(c => c.Slug).HasColumnType("varchar(200)").HasColumnName("slug");
			entity.HasOne(c => c.ParentCategory)
				.WithMany()
				.HasForeignKey(c => c.ParentCategoryId)
				.OnDelete(DeleteBehavior.Restrict);
		});

		b.Entity<Tag>(entity =>
		{
			entity.ToTable("tags");
			entity.HasKey(t => t.Id);
			entity.Property(t => t.Name).HasColumnType("varchar(100)").HasColumnName("name");
			entity.Property(t => t.Slug).HasColumnType("varchar(100)").HasColumnName("slug");
		});

		b.Entity<NewsFeedItemTag>(entity =>
		{
			entity.ToTable("news_feed_item_tags");
			entity.HasKey(nt => new { nt.NewsFeedItemId, nt.TagId });
			entity.HasOne(nt => nt.NewsFeedItem)
				.WithMany(n => n.NewsFeedItemTags)
				.HasForeignKey(nt => nt.NewsFeedItemId)
				.OnDelete(DeleteBehavior.Cascade);
			entity.HasOne(nt => nt.Tag)
				.WithMany(t => t.NewsFeedItemTags)
				.HasForeignKey(nt => nt.TagId)
				.OnDelete(DeleteBehavior.Cascade);
		});

		b.Entity<Comment>(entity =>
		{
			entity.ToTable("comments");
			entity.HasKey(c => c.Id);
			entity.Property(c => c.Body).HasColumnType("text").HasColumnName("body");
			entity.HasOne(c => c.NewsFeedItem)
				.WithMany(n => n.Comments)
				.HasForeignKey(c => c.NewsFeedItemId)
				.OnDelete(DeleteBehavior.Cascade);
			entity.HasOne(c => c.User)
				.WithMany(u => u.Comments)
				.HasForeignKey(c => c.UserId)
				.OnDelete(DeleteBehavior.SetNull);
			entity.HasOne(c => c.ParentComment)
				.WithMany(c2 => c2.Replies)
				.HasForeignKey(c => c.ParentCommentId)
				.OnDelete(DeleteBehavior.Restrict);
		});

		b.Entity<Media>(entity =>
		{
			entity.ToTable("media");
			entity.HasKey(m => m.Id);
			entity.Property(m => m.Url).HasColumnType("varchar(500)").HasColumnName("url");
			entity.HasOne(m => m.NewsFeedItem)
				.WithMany(n => n.Media)
				.HasForeignKey(m => m.NewsFeedItemId)
				.OnDelete(DeleteBehavior.Cascade);
		});

		b.Entity<Reaction>(entity =>
		{
			entity.ToTable("reactions");
			entity.HasKey(r => r.Id);
			entity.Property(r => r.Type).HasColumnName("type");
			entity.HasOne(r => r.NewsFeedItem)
				.WithMany(n => n.Reactions)
				.HasForeignKey(r => r.NewsFeedItemId)
				.OnDelete(DeleteBehavior.Cascade);
			entity.HasOne(r => r.User)
				.WithMany(u => u.Reactions)
				.HasForeignKey(r => r.UserId)
				.OnDelete(DeleteBehavior.Cascade);
		});

		b.Entity<Revision>(entity =>
		{
			entity.ToTable("revisions");
			entity.HasKey(rv => rv.Id);
			entity.Property(rv => rv.Title).HasColumnType("varchar(500)").HasColumnName("title");
			entity.Property(rv => rv.Body).HasColumnType("text").HasColumnName("body");
			entity.HasOne(rv => rv.NewsFeedItem)
				.WithMany(n => n.Revisions)
				.HasForeignKey(rv => rv.NewsFeedItemId)
				.OnDelete(DeleteBehavior.Cascade);
			entity.HasOne(rv => rv.EditedBy)
				.WithMany()
				.HasForeignKey(rv => rv.EditedByUserId)
				.OnDelete(DeleteBehavior.SetNull);
		});

		b.Entity<UserProfile>(entity =>
		{
			entity.ToTable("user_profiles");
			entity.HasKey(up => up.Id);
			entity.Property(up => up.Bio).HasColumnType("text").HasColumnName("bio");
			entity.HasOne(up => up.User)
				.WithOne(u => u.Profile)
				.HasForeignKey<UserProfile>(up => up.UserId)
				.OnDelete(DeleteBehavior.Cascade);
		});
	}
}
