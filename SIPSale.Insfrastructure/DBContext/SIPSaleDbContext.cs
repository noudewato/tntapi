
using SIPSale.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace SIPSale.Insfrastructure.DBContext;

public partial class SIPSaleDbContext : DbContext
{
    public SIPSaleDbContext()
    {
    }

    public SIPSaleDbContext(DbContextOptions<SIPSaleDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CompanyInfo> CompanyInfos { get; set; }
    
    public virtual DbSet<AddOn> AddOns { get; set; }

    public virtual DbSet<AddOnOption> AddOnOptions { get; set; }

    public virtual DbSet<AuditTrail> AuditTrails { get; set; }

    public virtual DbSet<Booking> Bookings { get; set; }

    public virtual DbSet<BookingAddOn> BookingAddOns { get; set; }

    public virtual DbSet<BookingAddOnOption> BookingAddOnOptions { get; set; }

    public virtual DbSet<BookingType> BookingTypes { get; set; }

    public virtual DbSet<Currency> Currencies { get; set; }

    public virtual DbSet<GalleryImage> GalleryImages { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<User> Users { get; set; }

    

      protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AddOn>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AddOns__3214EC0786CD2F6B");

            entity.Property(e => e.BasePrice).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.ImageUrl).HasMaxLength(255);
            entity.Property(e => e.IsPackage).HasDefaultValue(false);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Type).HasMaxLength(50);

            entity.HasOne(d => d.Currency).WithMany(p => p.AddOns)
                .HasForeignKey(d => d.CurrencyId)
                .HasConstraintName("FK_AddOns_Currencies");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.AddOns)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_AddOns_UpdatedBy");
        });

        modelBuilder.Entity<AddOnOption>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AddOnOpt__3214EC0701BB7A9C");

            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.ImageUrl).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.AddOn).WithMany(p => p.AddOnOptions)
                .HasForeignKey(d => d.AddOnId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AddOnOpti__AddOn__44FF419A");

            entity.HasOne(d => d.Currency).WithMany(p => p.AddOnOptions)
                .HasForeignKey(d => d.CurrencyId)
                .HasConstraintName("FK_AddOnOptions_Currencies");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.AddOnOptions)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_AddOnOptions_UpdatedBy");
        });

        modelBuilder.Entity<AuditTrail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AuditTra__3214EC07107BA12C");

            entity.ToTable("AuditTrail");

            entity.Property(e => e.RecordedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TableName).HasMaxLength(100);
        });

       modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bookings__3214EC0729E01FA1");

            entity.Property(e => e.AmountPaid)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("amountPaid");
            entity.Property(e => e.BookingNumber)
                .HasMaxLength(19)
                .IsUnicode(false)
                .HasComputedColumnSql("((('TNTBH-'+CONVERT([varchar](8),[CreatedAt],(112)))+'-')+right('0000'+CONVERT([varchar](4),[Id]),(4)))", true);
            entity.Property(e => e.BookingType).HasMaxLength(50);
            entity.Property(e => e.CheckInDate).HasColumnType("datetime");
            entity.Property(e => e.CheckOutDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EventDescription).HasColumnType("text");
            entity.Property(e => e.EventTitle).HasMaxLength(100);
            entity.Property(e => e.Reference)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("reference");
            entity.Property(e => e.RequiresFollowUp).HasDefaultValue(false);
            entity.Property(e => e.SpecialRequests).HasColumnType("text");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Pending");
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.VistorName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.VistorPhone)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Currency).WithMany(p => p.Bookings)
                .HasForeignKey(d => d.CurrencyId)
                .HasConstraintName("FK_Bookings_Currency");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.BookingUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_Bookings_UpdatedBy");

            entity.HasOne(d => d.User).WithMany(p => p.BookingUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Bookings__UserId__3C69FB99");
        });

        modelBuilder.Entity<BookingAddOn>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__BookingA__3214EC074C60FC0E");

            entity.Property(e => e.Quantity).HasDefaultValue(1);
            entity.Property(e => e.TotalPrice)
                .HasComputedColumnSql("([Quantity]*[UnitPrice])", true)
                .HasColumnType("decimal(21, 2)");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.AddOn).WithMany(p => p.BookingAddOns)
                .HasForeignKey(d => d.AddOnId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BookingAd__AddOn__48CFD27E");

            entity.HasOne(d => d.AddOnOption).WithMany(p => p.BookingAddOns)
                .HasForeignKey(d => d.AddOnOptionId)
                .HasConstraintName("FK__BookingAd__AddOn__49C3F6B7");

            entity.HasOne(d => d.Booking).WithMany(p => p.BookingAddOns)
                .HasForeignKey(d => d.BookingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BookingAd__Booki__47DBAE45");

            entity.HasOne(d => d.Currency).WithMany(p => p.BookingAddOns)
                .HasForeignKey(d => d.CurrencyId)
                .HasConstraintName("FK_BookingAddOns_Currency");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.BookingAddOns)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_BookingAddOns_UpdatedBy");
        });

        modelBuilder.Entity<BookingAddOnOption>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__BookingA__3214EC07C3CB2087");

            entity.Property(e => e.AddOnId).HasColumnName("addOnId");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Quantity).HasDefaultValue(1);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.AddOnOption).WithMany(p => p.BookingAddOnOptions)
                .HasForeignKey(d => d.AddOnOptionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BookingAd__AddOn__6383C8BA");

            entity.HasOne(d => d.Booking).WithMany(p => p.BookingAddOnOptions)
                .HasForeignKey(d => d.BookingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BookingAd__Booki__628FA481");

            entity.HasOne(d => d.Currency).WithMany(p => p.BookingAddOnOptions)
                .HasForeignKey(d => d.CurrencyId)
                .HasConstraintName("FK_BookingAddOnOptions_Currency");
        });

        modelBuilder.Entity<BookingType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__BookingT__3214EC0721473473");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DefaultPrice).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.HasPrice).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<Currency>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Currenci__3214EC071902EA61");

            entity.Property(e => e.Code).HasMaxLength(10);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ExchangeRateToBase).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.IsBaseCurrency).HasDefaultValue(false);
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Symbol).HasMaxLength(10);
        });

        modelBuilder.Entity<GalleryImage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GalleryI__3214EC0748994DEC");

            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.ImageUrl).HasMaxLength(255);
            entity.Property(e => e.Title).HasMaxLength(100);
            entity.Property(e => e.UploadedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.GalleryImages)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_GalleryImages_UpdatedBy");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Payments__3214EC070DF4C245");

            entity.Property(e => e.AmountPaid).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.PaymentDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PaymentMethod).HasMaxLength(50);
            entity.Property(e => e.TransactionReference).HasMaxLength(100);

            entity.HasOne(d => d.Booking).WithMany(p => p.Payments)
                .HasForeignKey(d => d.BookingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Payments__Bookin__5070F446");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.Payments)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_Payments_UpdatedBy");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC07A17581A5");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D105340EFD736D").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.IsAdmin).HasDefaultValue(false);
            entity.Property(e => e.Password).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
