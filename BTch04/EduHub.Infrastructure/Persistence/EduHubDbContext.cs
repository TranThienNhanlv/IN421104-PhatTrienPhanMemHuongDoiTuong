using EduHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Persistence;

public class EduHubDbContext(DbContextOptions<EduHubDbContext> options) : DbContext(options)
{
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(b =>
        {
            b.ToTable("members");
            b.Property(m => m.StudentId).HasMaxLength(20).IsRequired();
            b.Property(m => m.FullName).HasMaxLength(150).IsRequired();
            b.Property(m => m.Email).HasMaxLength(200).IsRequired();
            b.HasIndex(m => m.StudentId).IsUnique();
            b.HasIndex(m => m.Email).IsUnique();
        });

        modelBuilder.Entity<Club>(b =>
        {
            b.ToTable("clubs");
            b.Property(c => c.Name).HasMaxLength(150).IsRequired();
            b.Property(c => c.Description).HasMaxLength(1000);
        });

        modelBuilder.Entity<Event>(b =>
        {
            b.ToTable("events");
            b.Property(e => e.Name).HasMaxLength(200).IsRequired();
            b.Property(e => e.Description).HasMaxLength(2000);
            b.Property(e => e.Location).HasMaxLength(200);
            b.Property(e => e.Capacity).HasDefaultValue(100);
            b.HasOne<Club>().WithMany().HasForeignKey(e => e.ClubId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Registration>(b =>
        {
            b.ToTable("registrations");
            b.Property(r => r.Status).HasMaxLength(20).IsRequired();
            b.HasOne<Member>().WithMany().HasForeignKey(r => r.MemberId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne<Event>().WithMany().HasForeignKey(r => r.EventId).OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(r => new { r.MemberId, r.EventId }).IsUnique();
        });
    }

    // Chỉ seed khi bảng clubs còn trống nên chạy lại không bị nhân đôi.
    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (await Clubs.AnyAsync(ct))
            return;

        var tech = Club.Create("CLB Tin học", "Lập trình và công nghệ");
        var english = Club.Create("CLB Tiếng Anh", "Giao tiếp tiếng Anh");
        var volunteer = Club.Create("CLB Tình nguyện", "Hoạt động cộng đồng");
        Clubs.AddRange(tech, english, volunteer);

        Events.AddRange(
            Event.Create("Hackathon nhỏ", tech.Id, DateTime.UtcNow.AddDays(30), 2, "Sự kiện demo hết chỗ", "Phòng máy"),
            Event.Create("Workshop SOLID", tech.Id, DateTime.UtcNow.AddDays(45), 50, "Thiết kế hướng đối tượng", "Hội trường"));

        Members.AddRange(
            Member.Create("SV001", "Nguyễn Văn A", "sv001@student.dthu.edu.vn"),
            Member.Create("SV002", "Trần Thị B", "sv002@student.dthu.edu.vn"),
            Member.Create("SV003", "Lê Văn C", "sv003@student.dthu.edu.vn"));

        await SaveChangesAsync(ct);
    }
}
