using BusinessObject.Enums;
using BusinessObject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;

namespace DataAccess
{
    public class HomeTrackDBContext : DbContext
    {
        public HomeTrackDBContext(DbContextOptions<HomeTrackDBContext> options) : base(options) { }
        public HomeTrackDBContext() { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                IConfigurationRoot configuration = new ConfigurationBuilder()
                    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                    .Build();

                optionsBuilder.UseSqlServer(configuration.GetConnectionString("ServerConnection"));
            }
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<OTPEmail> OTPEmails { get; set; }
        public DbSet<Plan> Plans => Set<Plan>();
        public DbSet<PlanPrice> PlanPrices => Set<PlanPrice>();
        public DbSet<Subscription> Subscriptions => Set<Subscription>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();
        public DbSet<Refund> Refunds => Set<Refund>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<WebhookLog> WebhookLogs => Set<WebhookLog>();
        public DbSet<House> Houses => Set<House>();
        public DbSet<Floor> Floors => Set<Floor>();
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<RoomItem> RoomItems => Set<RoomItem>();
        public DbSet<RoomItemPart> RoomItemParts => Set<RoomItemPart>();
        public DbSet<RoomItemInRoom> RoomItemInRooms => Set<RoomItemInRoom>();
        public DbSet<RoomItemPartInRoom> RoomItemPartInRooms => Set<RoomItemPartInRoom>();
        public DbSet<SubItem> SubItems => Set<SubItem>();
        public DbSet<SubItemInRoom> SubItemsInRoom => Set<SubItemInRoom>();

        public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
        public DbSet<ChatSession> ChatSessions => Set<ChatSession>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().ToTable("User");
            modelBuilder.Entity<Role>().ToTable("Role");
            modelBuilder.Entity<OTPEmail>().ToTable("OTPEmail");

            // ====== Default GUID ======
            modelBuilder.Entity<User>().Property(u => u.UserId).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<OTPEmail>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<House>().Property(x => x.HouseId).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<Floor>().Property(x => x.FloorId).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<Room>().Property(x => x.RoomId).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<RoomItem>().Property(x => x.RoomItemId).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<RoomItemPart>().Property(x => x.RoomItemPartId).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<RoomItemInRoom>().Property(x => x.RoomItemInRoomId).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<RoomItemPartInRoom>().Property(x => x.RoomItemPartInRoomId).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<SubItem>().Property(x => x.SubItemId).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<SubItemInRoom>().Property(x => x.SubItemInRoomId).HasDefaultValueSql("NEWID()");

            // ====== User - Role ======
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<User>().Property(u => u.Username).HasMaxLength(255);

            // ===== Plans =====
            modelBuilder.Entity<Plan>(e =>
            {
                e.ToTable("Plans");
                e.HasKey(x => x.PlanId);
                e.Property(x => x.PlanId).HasDefaultValueSql("NEWID()");
                e.Property(x => x.Code).HasMaxLength(50).IsRequired();
                e.Property(x => x.Name).HasMaxLength(100).IsRequired();
                e.HasIndex(x => x.Code).IsUnique();
                e.Property(x => x.IsActive).HasDefaultValue(true);
            });

            // ===== PlanPrices =====
            modelBuilder.Entity<PlanPrice>(e =>
            {
                e.ToTable("PlanPrices");
                e.HasKey(x => x.PlanPriceId);
                e.Property(x => x.PlanPriceId).HasDefaultValueSql("NEWID()");
                e.Property(x => x.Period).HasConversion<int>();
                e.Property(x => x.DurationInDays).IsRequired();
                e.Property(x => x.AmountVnd).IsRequired();
                e.Property(x => x.IsActive).HasDefaultValue(true);

                e.HasOne(x => x.Plan)
                 .WithMany(p => p.Prices)
                 .HasForeignKey(x => x.PlanId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasIndex(x => new { x.PlanId, x.Period, x.IsActive });
            });

            // ===== Subscriptions =====
            modelBuilder.Entity<Subscription>(e =>
            {
                e.ToTable("Subscriptions");
                e.HasKey(x => x.SubscriptionId);
                e.Property(x => x.SubscriptionId).HasDefaultValueSql("NEWID()");
                e.Property(x => x.Status).HasConversion<int>();
                e.Property(x => x.CancelAtPeriodEnd).HasDefaultValue(false);

                e.HasOne(x => x.Plan)
                 .WithMany()
                 .HasForeignKey(x => x.PlanId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne<User>()
                 .WithMany()
                 .HasForeignKey(x => x.UserId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(x => new { x.UserId, x.Status, x.CurrentPeriodEnd });
            });

            // ===== Orders =====
            modelBuilder.Entity<Order>(e =>
            {
                e.ToTable("Orders");
                e.HasKey(x => x.OrderId);
                e.Property(x => x.OrderId).HasDefaultValueSql("NEWID()");
                e.Property(x => x.OrderCode).IsRequired();
                e.HasIndex(x => x.OrderCode).IsUnique();

                e.Property(x => x.Status).HasConversion<int>();
                e.Property(x => x.AmountVnd).IsRequired();
                e.Property(x => x.ReturnUrl).HasMaxLength(500);
                e.Property(x => x.CancelUrl).HasMaxLength(500);

                e.HasOne(x => x.Subscription).WithMany(s => s.Orders)
                    .HasForeignKey(x => x.SubscriptionId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.PlanPrice).WithMany(p => p.Orders)
                    .HasForeignKey(x => x.PlanPriceId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne<User>().WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(x => new { x.UserId, x.CreatedAt });
            });

            // ===== PaymentTransactions =====
            modelBuilder.Entity<PaymentTransaction>(e =>
            {
                e.ToTable("PaymentTransactions");
                e.HasKey(x => x.PaymentTransactionId);
                e.Property(x => x.PaymentTransactionId).HasDefaultValueSql("NEWID()");
                e.Property(x => x.Provider).HasConversion<int>();
                e.Property(x => x.Status).HasConversion<int>();
                e.Property(x => x.AmountVnd).IsRequired();

                e.Property(x => x.ProviderTransactionId).HasMaxLength(200).IsRequired();
                e.HasIndex(x => x.ProviderTransactionId).IsUnique();

                e.Property(x => x.Signature).HasMaxLength(500);

                e.HasOne(x => x.Order)
                 .WithMany(o => o.Payments)
                 .HasForeignKey(x => x.OrderId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== Refunds (1-1 với PaymentTransaction) =====
            modelBuilder.Entity<Refund>(e =>
            {
                e.ToTable("Refunds");
                e.HasKey(x => x.RefundId);
                e.Property(x => x.RefundId).HasDefaultValueSql("NEWID()");
                e.Property(x => x.AmountVnd).IsRequired();
                e.Property(x => x.Reason).HasMaxLength(500).IsRequired();
                e.Property(x => x.ProviderRefundId).HasMaxLength(200).IsRequired();

                e.HasOne(x => x.PaymentTransaction)
                 .WithOne(t => t.Refund)
                 .HasForeignKey<Refund>(x => x.PaymentTransactionId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== Invoices (1-1 với PaymentTransaction) =====
            modelBuilder.Entity<Invoice>(e =>
            {
                e.ToTable("Invoices");
                e.HasKey(x => x.InvoiceId);
                e.Property(x => x.InvoiceId).HasDefaultValueSql("NEWID()");
                e.Property(x => x.InvoiceNumber).HasMaxLength(50).IsRequired();
                e.HasIndex(x => x.InvoiceNumber).IsUnique();

                e.Property(x => x.SubtotalVnd).IsRequired();
                e.Property(x => x.TaxVnd).IsRequired();
                e.Property(x => x.TotalVnd).IsRequired();

                e.HasOne<User>()
                 .WithMany()
                 .HasForeignKey(x => x.UserId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.PaymentTransaction)
                 .WithOne(t => t.Invoice)
                 .HasForeignKey<Invoice>(x => x.PaymentTransactionId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== WebhookLogs =====
            modelBuilder.Entity<WebhookLog>(e =>
            {
                e.ToTable("WebhookLogs");
                e.HasKey(x => x.WebhookLogId);
                e.Property(x => x.WebhookLogId).HasDefaultValueSql("NEWID()");
                e.Property(x => x.EventType).HasMaxLength(100).IsRequired();
                e.Property(x => x.ProviderTransactionId).HasMaxLength(200);
                e.Property(x => x.VerificationError).HasMaxLength(500);
                e.Property(x => x.Payload).HasColumnType("nvarchar(max)");
                e.HasIndex(x => x.OrderCode);
                e.HasIndex(x => x.ProviderTransactionId);
            });

            // ===== House - Floor - Room =====
            modelBuilder.Entity<House>(e =>
            {
                e.ToTable("House");
                e.HasKey(x => x.HouseId);
                e.Property(x => x.Name).HasMaxLength(255).IsRequired();

                e.HasOne(x => x.User)
                    .WithMany(u => u.Houses)
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasIndex(x => x.UserId);
            });

            modelBuilder.Entity<Floor>()
                .HasOne(f => f.House)
                .WithMany(h => h.Floors)
                .HasForeignKey(f => f.HouseId);

            modelBuilder.Entity<Room>()
                .HasOne(r => r.Floor)
                .WithMany(f => f.Rooms)
                .HasForeignKey(r => r.FloorId);

            // ===== RoomItem (template) - RoomItemPart (template) =====
            modelBuilder.Entity<RoomItemPart>()
                .HasOne(p => p.RoomItem)
                .WithMany(i => i.Parts)
                .HasForeignKey(p => p.RoomItemId)
                .OnDelete(DeleteBehavior.Restrict);   // chặn xoá RoomItem khi còn Part

            // ===== RoomItemInRoom (instance) - Room & RoomItem =====
            modelBuilder.Entity<RoomItemInRoom>()
                .HasOne(rir => rir.Room)
                .WithMany(r => r.RoomItemInRooms)
                .HasForeignKey(rir => rir.RoomId);

            modelBuilder.Entity<RoomItemInRoom>()
                .HasOne(rir => rir.RoomItem)
                .WithMany(ri => ri.InRooms)
                .HasForeignKey(rir => rir.RoomItemId)
                .OnDelete(DeleteBehavior.Restrict);   // chặn xoá RoomItem khi đang dùng trong Room

            modelBuilder.Entity<RoomItemInRoom>()
                .HasIndex(r => new { r.RoomId, r.RoomItemId })
                .IsUnique();

            // ===== RoomItemPartInRoom (instance per RoomItemInRoom) =====
            modelBuilder.Entity<RoomItemPartInRoom>()
                .HasOne(pir => pir.RoomItemInRoom)
                .WithMany(rir => rir.PartsInRoom)
                .HasForeignKey(pir => pir.RoomItemInRoomId);
            // Cascade mặc định: xoá RoomItemInRoom thì xoá luôn các PartInRoom

            modelBuilder.Entity<RoomItemPartInRoom>()
                .HasOne(pir => pir.RoomItemPart)
                .WithMany(p => p.PartInRooms)
                .HasForeignKey(pir => pir.RoomItemPartId)
                .OnDelete(DeleteBehavior.Restrict);   // chặn xoá template Part khi còn instance

            modelBuilder.Entity<RoomItemPartInRoom>()
                .HasIndex(pir => new { pir.RoomItemInRoomId, pir.RoomItemPartId })
                .IsUnique();

            // ===== SubItem (template) - SubItemInRoom (instance) =====
            modelBuilder.Entity<SubItem>()
                .HasMany(s => s.SubItemsInRoom)
                .WithOne(sir => sir.SubItem)
                .HasForeignKey(sir => sir.SubItemId)
                .OnDelete(DeleteBehavior.Restrict);   // không cho xoá template khi đang dùng

            modelBuilder.Entity<SubItemInRoom>()
                .HasOne(sir => sir.RoomItemPartInRoom)
                .WithMany(pir => pir.SubItemsInRoom)
                .HasForeignKey(sir => sir.RoomItemPartInRoomId);
            // Cascade mặc định: xoá PartInRoom thì xoá SubItemInRoom

            modelBuilder.Entity<SubItemInRoom>()
                .HasIndex(sir => new { sir.RoomItemPartInRoomId, sir.SubItemId })
                .IsUnique();
        }

    }
}