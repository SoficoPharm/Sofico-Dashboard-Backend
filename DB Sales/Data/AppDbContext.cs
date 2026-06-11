//using Microsoft.EntityFrameworkCore;
//using DBSales.DTOs;
//using DBSales.Models;

//public class AppDbContext : DbContext
//{
//    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

//    public DbSet<AppUser> AppUsers => Set<AppUser>();
//    public DbSet<ZVA05Entity> ZVA05Data => Set<ZVA05Entity>();
//    public DbSet<SyncProgress> SyncProgress => Set<SyncProgress>();
//    public DbSet<SyncMarker> SyncMarkers => Set<SyncMarker>();

//    public DbSet<SoficoCosmeticsEntity> SoficoCosmetics { get; set; } = null!;
//    public DbSet<TargetAggDto> TargetAgg => Set<TargetAggDto>();
//    public DbSet<Calendar2026Entity> Calendar2026 { get; set; } = null!;
//    public DbSet<Target02Entity> Target02 { get; set; } = null!;

//    protected override void OnModelCreating(ModelBuilder modelBuilder)
//    {
//        modelBuilder.Entity<SyncMarker>(e =>
//        {
//            e.HasIndex(x => new { x.MarkerKey, x.MarkerDate }).IsUnique();
//            e.Property(x => x.MarkerKey).HasMaxLength(50).IsRequired();
//            e.Property(x => x.Note).HasMaxLength(200);
//        });

//        modelBuilder.Entity<DayTargetDto>(e =>
//        {
//            e.HasNoKey();
//            e.ToView(null);

//            e.Property(x => x.DayTarget).HasPrecision(18, 3);
//            e.Property(x => x.MonthTarget).HasPrecision(18, 3);
//            e.Property(x => x.Pres).HasPrecision(18, 6);
//        });

//        modelBuilder.Entity<TargetAggDto>(e =>
//        {
//            e.HasNoKey();
//            e.ToView(null);

//            e.Property(x => x.DayTarget).HasPrecision(18, 3);
//            e.Property(x => x.MonthTarget).HasPrecision(18, 3);
//        });

//        modelBuilder.Entity<Calendar2026Entity>(e =>
//        {
//            e.ToTable("Calendar2026");
//            e.HasKey(x => x.FullDate);
//            e.Property(x => x.FullDate).HasColumnType("date");

//            e.HasIndex(x => x.FullDate).HasDatabaseName("IX_Calendar2026_FullDate");
//            e.HasIndex(x => new { x.YearNumber, x.MonthNumber }).HasDatabaseName("IX_Calendar2026_Year_Month");
//        });

//        modelBuilder.Entity<Target02Entity>(e =>
//        {
//            e.ToTable("Target02");
//            e.HasNoKey();

//            e.Property(x => x.PersNo).HasColumnName("Pers#No#");
//            e.Property(x => x.SOrg).HasColumnName("SOrg#");
//            e.Property(x => x.SOff).HasColumnName("SOff#");

//            e.Property(x => x.Target).HasPrecision(18, 3);

//            e.Property(x => x.MonthInt)
//                .HasComputedColumnSql("TRY_CONVERT(int, LTRIM(RTRIM([MONTHT])))", stored: false);

//            e.HasIndex(x => x.MonthInt).HasDatabaseName("IX_Target02_MonthInt");
//        });

//        modelBuilder.Entity<AppUser>(entity =>
//        {
//            entity.ToTable("AppUsers");
//            entity.HasKey(e => e.Id);
//            entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
//            entity.Property(e => e.Password).IsRequired().HasMaxLength(255);
//            entity.Property(e => e.FullName).HasMaxLength(100);
//            entity.Property(e => e.Email).HasMaxLength(100);
//            entity.Property(e => e.IsActive).HasDefaultValue(true);
//            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
//            entity.HasIndex(e => e.Username).IsUnique();
//        });

//        modelBuilder.Entity<AppUser>().HasData(
//            new AppUser
//            {
//                Id = 1,
//                Username = "admin",
//                Password = "admin123",
//                FullName = "Administrator",
//                Email = "admin@example.com",
//                IsActive = true,
//                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
//            }
//        );

//        modelBuilder.Entity<ZVA05Entity>(entity =>
//        {
//            entity.ToTable("ZVA05Data");

//            entity.HasKey(e => e.Id);
//            entity.Property(e => e.Id).ValueGeneratedOnAdd();

//            entity.Property(e => e.Vbeln).HasMaxLength(50);
//            entity.Property(e => e.Posnr).HasMaxLength(10);
//            entity.Property(e => e.Netwr).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.Audat);
//            entity.Property(e => e.Erzet).HasMaxLength(50);
//            entity.Property(e => e.Pernr).HasMaxLength(20);
//            entity.Property(e => e.Parvw).HasMaxLength(20);
//            entity.Property(e => e.Bstnk).HasMaxLength(50);

//            entity.Property(e => e.Kbmeng).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.Kwmeng).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.Netpr).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbapNetwr).HasColumnType("decimal(18,3)");

//            entity.Property(e => e.VbrkVbeln).HasMaxLength(50);
//            entity.Property(e => e.VbrpPosnr).HasMaxLength(10);
//            entity.Property(e => e.VbrkNetwr).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpNetwr).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpMwsbp).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpFkimg).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpPrsfd).HasMaxLength(5);
//            entity.Property(e => e.VbrpUepos).HasMaxLength(10);

//            entity.Property(e => e.VbrkFkart).HasMaxLength(20);
//            entity.Property(e => e.VbrkFkdat);
//            entity.Property(e => e.VbrkRfbsk).HasMaxLength(5);
//            entity.Property(e => e.VbrkClrst).HasMaxLength(5);
//            entity.Property(e => e.VbrkFksto);
//            entity.Property(e => e.VbrkErdat);

//            entity.Property(e => e.Ernam).HasMaxLength(50);
//            entity.Property(e => e.Werks).HasMaxLength(20);
//            entity.Property(e => e.T001wName1).HasMaxLength(200);
//            entity.Property(e => e.Vkbur).HasMaxLength(50);
//            entity.Property(e => e.TvkbtBezei).HasMaxLength(200);
//            entity.Property(e => e.Vkorg).HasMaxLength(20);
//            entity.Property(e => e.Vtweg).HasMaxLength(20);
//            entity.Property(e => e.VtwegT).HasMaxLength(100);

//            entity.Property(e => e.Kunnr).HasMaxLength(20);
//            entity.Property(e => e.NameKunag).HasMaxLength(200);
//            entity.Property(e => e.Matnr).HasMaxLength(50);
//            entity.Property(e => e.Arktx).HasMaxLength(250);
//            entity.Property(e => e.VbapMatkl).HasMaxLength(50);
//            entity.Property(e => e.T023tWgbez).HasMaxLength(200);
//            entity.Property(e => e.VbrpCharg).HasMaxLength(50);
//            entity.Property(e => e.VbapKdgrpAna).HasMaxLength(20);
//            entity.Property(e => e.T151tKtext).HasMaxLength(200);
//            entity.Property(e => e.Vbtyp).HasMaxLength(5);
//            entity.Property(e => e.Vrkme).HasMaxLength(20);
//            entity.Property(e => e.VbrkBzirk).HasMaxLength(20);
//            entity.Property(e => e.VbrkBzirkName).HasMaxLength(200);

//            entity.Property(e => e.Prsdt);
//            entity.Property(e => e.Edatu);
//            entity.Property(e => e.Wadat);
//            entity.Property(e => e.Mbdat);

//            entity.Property(e => e.Gbstk).HasMaxLength(5);
//            entity.Property(e => e.Lfgsk).HasMaxLength(5);
//            entity.Property(e => e.Gbsta).HasMaxLength(5);
//            entity.Property(e => e.Lfgsa).HasMaxLength(5);

//            entity.Property(e => e.GbstkT).HasMaxLength(50);
//            entity.Property(e => e.LfgskT).HasMaxLength(50);
//            entity.Property(e => e.GbstaT).HasMaxLength(50);
//            entity.Property(e => e.LfgsaT).HasMaxLength(50);

//            entity.Property(e => e.AuartT).HasMaxLength(200);
//            entity.Property(e => e.VbakZsMonth).HasMaxLength(20);
//            entity.Property(e => e.VbapKnumaAg).HasMaxLength(50);
//            entity.Property(e => e.VbapRoute).HasMaxLength(50);
//            entity.Property(e => e.VbapSpart).HasMaxLength(20);

//            entity.Property(e => e.VbrpKzwi1).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpKzwi2).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpKzwi3).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpKzwi4).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpKzwi5).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpKzwi6).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpKzwio).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpKzwip).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpKzwir).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpKzwit).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpKzwiv).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpKzwiw).HasColumnType("decimal(18,3)");

//            entity.Property(e => e.ZsdRbillsReceived).HasMaxLength(5);
//            entity.Property(e => e.ZsdRbillsReceivedDate);
//            entity.Property(e => e.ZsdRbillsReceivedNo).HasMaxLength(50);

//            entity.Property(e => e.ZsdMobDispatchInZone).HasMaxLength(50);
//            entity.Property(e => e.ZsdMobDispatchZoneDistance).HasColumnType("decimal(18,2)");
//            entity.Property(e => e.ZsdMobDispatchPernr).HasMaxLength(20);
//            entity.Property(e => e.ZsdMobDispatchDispatchBy).HasMaxLength(100);
//            entity.Property(e => e.ZsdMobDispatchDispatchDate);
//            entity.Property(e => e.ZsdMobDispatchDispatchTime).HasMaxLength(20);
//            entity.Property(e => e.DispatchDelStat).HasMaxLength(100);
//            entity.Property(e => e.ZsdMobDispatchRejectReason).HasMaxLength(100);
//            entity.Property(e => e.DisDeliverStatus).HasMaxLength(100);

//            entity.Property(e => e.VttkTknum).HasMaxLength(50);
//            entity.Property(e => e.VttkShtyp).HasMaxLength(20);
//            entity.Property(e => e.VttkShtypName).HasMaxLength(200);
//            entity.Property(e => e.VttkSdabw).HasMaxLength(20);
//            entity.Property(e => e.VttkRoute).HasMaxLength(50);
//            entity.Property(e => e.VttkRouteName).HasMaxLength(200);
//            entity.Property(e => e.VttkAdd01).HasMaxLength(50);
//            entity.Property(e => e.VttkText1).HasMaxLength(50);
//            entity.Property(e => e.VttkDptbg);
//            entity.Property(e => e.VttkUptbg).HasMaxLength(20);
//            entity.Property(e => e.VttkDatbg);
//            entity.Property(e => e.VttkUatbg).HasMaxLength(20);
//            entity.Property(e => e.VttkDpten);
//            entity.Property(e => e.VttkUpten).HasMaxLength(20);
//            entity.Property(e => e.VttkDaten);
//            entity.Property(e => e.VttkUaten).HasMaxLength(20);

//            entity.Property(e => e.TspatVtext).HasMaxLength(200);
//            entity.Property(e => e.ZsdMobAppRenInZone).HasMaxLength(50);
//            entity.Property(e => e.ZsdMobAppRenZoneDistance).HasColumnType("decimal(18,2)");

//            entity.Property(e => e.LipsVbeln).HasMaxLength(50);
//            entity.Property(e => e.LipsPosnr).HasMaxLength(10);

//            entity.Property(e => e.TotGross).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.TotOrder).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.TotInvoices).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.TotDiscount).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.TotReturn).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.RetailBl).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.SdBl).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.CosmoBl).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.PrvtHosptlBl).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.TendrBl).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.ExportBl).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.ClinicBl).HasColumnType("decimal(18,3)");

//            entity.Property(e => e.Svbeln).HasMaxLength(50);
//            entity.Property(e => e.Skunnr).HasMaxLength(20);
//            entity.Property(e => e.Smatnr).HasMaxLength(50);
//            entity.Property(e => e.SerdatBegin);
//            entity.Property(e => e.SerdatEnd);
//            entity.Property(e => e.Smatkl).HasMaxLength(50);
//            entity.Property(e => e.Svkorg).HasMaxLength(20);
//            entity.Property(e => e.Svtweg).HasMaxLength(20);
//            entity.Property(e => e.Sspart).HasMaxLength(20);
//            entity.Property(e => e.Svkbur).HasMaxLength(50);
//            entity.Property(e => e.S20fkart).HasMaxLength(20);
//            entity.Property(e => e.S20vbeln).HasMaxLength(50);
//            entity.Property(e => e.SfkdatBegin);
//            entity.Property(e => e.SfkdatEnd);
//            entity.Property(e => e.Sernam).HasMaxLength(50);
//            entity.Property(e => e.S20rfbsk).HasMaxLength(20);
//            entity.Property(e => e.S20clrst).HasMaxLength(20);
//            entity.Property(e => e.S20bzirk).HasMaxLength(20);
//            entity.Property(e => e.S20prsfd).HasMaxLength(20);
//            entity.Property(e => e.S20rec).HasMaxLength(20);
//            entity.Property(e => e.S22tknum).HasMaxLength(50);
//            entity.Property(e => e.S21knuma).HasMaxLength(50);
//            entity.Property(e => e.Skdgrp).HasMaxLength(50);
//            entity.Property(e => e.SbillErdatBegin);
//            entity.Property(e => e.SbillErdatEnd);

//            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
//            entity.Property(e => e.BatchId).HasMaxLength(100);

//            entity.HasIndex(e => new { e.Vbeln, e.Posnr, e.SbillErdatBegin })
//                .IsUnique()
//                .HasDatabaseName("IX_ZVA05_Vbeln_Posnr_SbillErdatBegin_Unique");

//            entity.HasIndex(e => e.Vbeln).HasDatabaseName("IX_ZVA05_Vbeln");
//            entity.HasIndex(e => e.Posnr).HasDatabaseName("IX_ZVA05_Posnr");
//            entity.HasIndex(e => e.VbrkVbeln).HasDatabaseName("IX_ZVA05_VbrkVbeln");
//            entity.HasIndex(e => e.VbrkFkdat).HasDatabaseName("IX_ZVA05_VbrkFkdat");
//            entity.HasIndex(e => e.VbrkErdat).HasDatabaseName("IX_ZVA05_VbrkErdat");
//            entity.HasIndex(e => e.Vtweg).HasDatabaseName("IX_ZVA05_Vtweg");
//            entity.HasIndex(e => e.Vkorg).HasDatabaseName("IX_ZVA05_Vkorg");
//            entity.HasIndex(e => e.Vkbur).HasDatabaseName("IX_ZVA05_Vkbur");
//            entity.HasIndex(e => e.Kunnr).HasDatabaseName("IX_ZVA05_Kunnr");
//            entity.HasIndex(e => e.Matnr).HasDatabaseName("IX_ZVA05_Matnr");
//            entity.HasIndex(e => e.Ernam).HasDatabaseName("IX_ZVA05_Ernam");
//            entity.HasIndex(e => e.VbapKdgrpAna).HasDatabaseName("IX_ZVA05_VbapKdgrpAna");
//            entity.HasIndex(e => e.Gbstk).HasDatabaseName("IX_ZVA05_Gbstk");
//            entity.HasIndex(e => e.Gbsta).HasDatabaseName("IX_ZVA05_Gbsta");
//            entity.HasIndex(e => e.Lfgsk).HasDatabaseName("IX_ZVA05_Lfgsk");
//            entity.HasIndex(e => e.Lfgsa).HasDatabaseName("IX_ZVA05_Lfgsa");
//            entity.HasIndex(e => e.VbrkRfbsk).HasDatabaseName("IX_ZVA05_VbrkRfbsk");
//            entity.HasIndex(e => e.VbrkClrst).HasDatabaseName("IX_ZVA05_VbrkClrst");
//            entity.HasIndex(e => e.VbrkFksto).HasDatabaseName("IX_ZVA05_VbrkFksto");
//            entity.HasIndex(e => e.SbillErdatBegin).HasDatabaseName("IX_ZVA05_SbillErdatBegin");
//            entity.HasIndex(e => e.BatchId).HasDatabaseName("IX_ZVA05_BatchId");
//            entity.HasIndex(e => e.CreatedAt).HasDatabaseName("IX_ZVA05_CreatedAt");
//        });

//        modelBuilder.Entity<SyncProgress>(entity =>
//        {
//            entity.HasKey(e => e.Id);
//            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
//            entity.HasIndex(e => e.BatchId).HasDatabaseName("IX_SyncProgress_BatchId");
//            entity.HasIndex(e => e.Status).HasDatabaseName("IX_SyncProgress_Status");
//            entity.HasIndex(e => e.CreatedAt).HasDatabaseName("IX_SyncProgress_CreatedAt");
//        });

//        modelBuilder.Entity<SoficoCosmeticsEntity>(e =>
//        {
//            e.ToTable("SoficoCosmetics");
//            e.HasKey(x => x.Customer);
//            e.Property(x => x.Customer).HasMaxLength(510);
//            e.Property(x => x.Name).HasMaxLength(510);
//            e.Property(x => x.DistributionChannel).HasMaxLength(510);

//            e.HasIndex(x => x.DistributionChannel);
//        });
//    }
//}

//using Microsoft.EntityFrameworkCore;
//using DBSales.DTOs;
//using DBSales.Models;

//public class AppDbContext : DbContext
//{
//    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

//    public DbSet<AppUser> AppUsers => Set<AppUser>();
//    public DbSet<ZVA05Entity> ZVA05Data => Set<ZVA05Entity>();
//    public DbSet<SyncProgress> SyncProgress => Set<SyncProgress>();
//    public DbSet<SyncMarker> SyncMarkers => Set<SyncMarker>();

//    public DbSet<SoficoCosmeticsEntity> SoficoCosmetics { get; set; } = null!;
//    public DbSet<TargetAggDto> TargetAgg => Set<TargetAggDto>();
//    public DbSet<Calendar2026Entity> Calendar2026 { get; set; } = null!;
//    public DbSet<Target02Entity> Target02 { get; set; } = null!;

//    protected override void OnModelCreating(ModelBuilder modelBuilder)
//    {
//        modelBuilder.Entity<SyncMarker>(e =>
//        {
//            e.HasIndex(x => new { x.MarkerKey, x.MarkerDate }).IsUnique();
//            e.Property(x => x.MarkerKey).HasMaxLength(50).IsRequired();
//            e.Property(x => x.Note).HasMaxLength(200);
//        });

//        modelBuilder.Entity<DayTargetDto>(e =>
//        {
//            e.HasNoKey();
//            e.ToView(null);

//            e.Property(x => x.DayTarget).HasPrecision(18, 3);
//            e.Property(x => x.MonthTarget).HasPrecision(18, 3);
//            e.Property(x => x.Pres).HasPrecision(18, 6);
//        });

//        modelBuilder.Entity<TargetAggDto>(e =>
//        {
//            e.HasNoKey();
//            e.ToView(null);

//            e.Property(x => x.DayTarget).HasPrecision(18, 3);
//            e.Property(x => x.MonthTarget).HasPrecision(18, 3);
//        });

//        modelBuilder.Entity<Calendar2026Entity>(e =>
//        {
//            e.ToTable("Calendar2026");
//            e.HasKey(x => x.FullDate);
//            e.Property(x => x.FullDate).HasColumnType("date");

//            e.HasIndex(x => x.FullDate).HasDatabaseName("IX_Calendar2026_FullDate");
//            e.HasIndex(x => new { x.YearNumber, x.MonthNumber }).HasDatabaseName("IX_Calendar2026_Year_Month");
//        });

//        modelBuilder.Entity<Target02Entity>(e =>
//        {
//            e.ToTable("Target02");
//            e.HasNoKey();

//            e.Property(x => x.PersNo).HasColumnName("Pers#No#");
//            e.Property(x => x.SOrg).HasColumnName("SOrg#");
//            e.Property(x => x.SOff).HasColumnName("SOff#");

//            e.Property(x => x.Target).HasPrecision(18, 3);

//            e.Property(x => x.MonthInt)
//                .HasComputedColumnSql("TRY_CONVERT(int, LTRIM(RTRIM([MONTHT])))", stored: false);

//            e.HasIndex(x => x.MonthInt).HasDatabaseName("IX_Target02_MonthInt");
//        });

//        modelBuilder.Entity<AppUser>(entity =>
//        {
//            entity.ToTable("AppUsers");
//            entity.HasKey(e => e.Id);
//            entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
//            entity.Property(e => e.Password).IsRequired().HasMaxLength(255);
//            entity.Property(e => e.FullName).HasMaxLength(100);
//            entity.Property(e => e.Email).HasMaxLength(100);
//            entity.Property(e => e.IsActive).HasDefaultValue(true);
//            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
//            entity.HasIndex(e => e.Username).IsUnique();
//        });

//        modelBuilder.Entity<AppUser>().HasData(
//            new AppUser
//            {
//                Id = 1,
//                Username = "admin",
//                Password = "admin123",
//                FullName = "Administrator",
//                Email = "admin@example.com",
//                IsActive = true,
//                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
//            }
//        );

//        modelBuilder.Entity<ZVA05Entity>(entity =>
//        {
//            entity.ToTable("ZVA05Data");

//            entity.HasKey(e => e.Id);
//            entity.Property(e => e.Id).ValueGeneratedOnAdd();

//            entity.Property(e => e.Vbeln).HasMaxLength(50);
//            entity.Property(e => e.Posnr).HasMaxLength(10);
//            entity.Property(e => e.Netwr).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.Audat);
//            entity.Property(e => e.Erzet).HasMaxLength(50);
//            entity.Property(e => e.Pernr).HasMaxLength(20);
//            entity.Property(e => e.Parvw).HasMaxLength(20);
//            entity.Property(e => e.Bstnk).HasMaxLength(50);

//            entity.Property(e => e.Kbmeng).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.Kwmeng).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.Netpr).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbapNetwr).HasColumnType("decimal(18,3)");

//            entity.Property(e => e.VbrkVbeln).HasMaxLength(50);
//            entity.Property(e => e.VbrpPosnr).HasMaxLength(10);
//            entity.Property(e => e.VbrkNetwr).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpNetwr).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpMwsbp).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpFkimg).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpPrsfd).HasMaxLength(5);
//            entity.Property(e => e.VbrpUepos).HasMaxLength(10);

//            entity.Property(e => e.VbrkFkart).HasMaxLength(20);
//            entity.Property(e => e.VbrkFkdat);
//            entity.Property(e => e.VbrkRfbsk).HasMaxLength(5);
//            entity.Property(e => e.VbrkClrst).HasMaxLength(5);
//            entity.Property(e => e.VbrkFksto);
//            entity.Property(e => e.VbrkErdat);

//            entity.Property(e => e.Ernam).HasMaxLength(50);
//            entity.Property(e => e.Werks).HasMaxLength(20);
//            entity.Property(e => e.T001wName1).HasMaxLength(200);
//            entity.Property(e => e.Vkbur).HasMaxLength(50);
//            entity.Property(e => e.TvkbtBezei).HasMaxLength(200);
//            entity.Property(e => e.Vkorg).HasMaxLength(20);
//            entity.Property(e => e.Vtweg).HasMaxLength(20);
//            entity.Property(e => e.VtwegT).HasMaxLength(100);

//            entity.Property(e => e.Kunnr).HasMaxLength(20);
//            entity.Property(e => e.NameKunag).HasMaxLength(200);
//            entity.Property(e => e.Matnr).HasMaxLength(50);
//            entity.Property(e => e.Arktx).HasMaxLength(250);
//            entity.Property(e => e.VbapMatkl).HasMaxLength(50);
//            entity.Property(e => e.T023tWgbez).HasMaxLength(200);
//            entity.Property(e => e.VbrpCharg).HasMaxLength(50);
//            entity.Property(e => e.VbapKdgrpAna).HasMaxLength(20);
//            entity.Property(e => e.T151tKtext).HasMaxLength(200);
//            entity.Property(e => e.Vbtyp).HasMaxLength(5);
//            entity.Property(e => e.Vrkme).HasMaxLength(20);
//            entity.Property(e => e.VbrkBzirk).HasMaxLength(20);
//            entity.Property(e => e.VbrkBzirkName).HasMaxLength(200);

//            entity.Property(e => e.Prsdt);
//            entity.Property(e => e.Edatu);
//            entity.Property(e => e.Wadat);
//            entity.Property(e => e.Mbdat);

//            entity.Property(e => e.Gbstk).HasMaxLength(5);
//            entity.Property(e => e.Lfgsk).HasMaxLength(5);
//            entity.Property(e => e.Gbsta).HasMaxLength(5);
//            entity.Property(e => e.Lfgsa).HasMaxLength(5);

//            entity.Property(e => e.GbstkT).HasMaxLength(50);
//            entity.Property(e => e.LfgskT).HasMaxLength(50);
//            entity.Property(e => e.GbstaT).HasMaxLength(50);
//            entity.Property(e => e.LfgsaT).HasMaxLength(50);

//            entity.Property(e => e.AuartT).HasMaxLength(200);
//            entity.Property(e => e.VbakZsMonth).HasMaxLength(20);
//            entity.Property(e => e.VbapKnumaAg).HasMaxLength(50);
//            entity.Property(e => e.VbapRoute).HasMaxLength(50);
//            entity.Property(e => e.VbapSpart).HasMaxLength(20);

//            entity.Property(e => e.VbrpKzwi1).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpKzwi2).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpKzwi3).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpKzwi4).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpKzwi5).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpKzwi6).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpKzwio).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpKzwip).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpKzwir).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpKzwit).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpKzwiv).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.VbrpKzwiw).HasColumnType("decimal(18,3)");

//            entity.Property(e => e.ZsdRbillsReceived).HasMaxLength(5);
//            entity.Property(e => e.ZsdRbillsReceivedDate);
//            entity.Property(e => e.ZsdRbillsReceivedNo).HasMaxLength(50);

//            entity.Property(e => e.ZsdMobDispatchInZone).HasMaxLength(50);
//            entity.Property(e => e.ZsdMobDispatchZoneDistance).HasColumnType("decimal(18,2)");
//            entity.Property(e => e.ZsdMobDispatchPernr).HasMaxLength(20);
//            entity.Property(e => e.ZsdMobDispatchDispatchBy).HasMaxLength(100);
//            entity.Property(e => e.ZsdMobDispatchDispatchDate);
//            entity.Property(e => e.ZsdMobDispatchDispatchTime).HasMaxLength(20);
//            entity.Property(e => e.DispatchDelStat).HasMaxLength(100);
//            entity.Property(e => e.ZsdMobDispatchRejectReason).HasMaxLength(100);
//            entity.Property(e => e.DisDeliverStatus).HasMaxLength(100);

//            entity.Property(e => e.VttkTknum).HasMaxLength(50);
//            entity.Property(e => e.VttkShtyp).HasMaxLength(20);
//            entity.Property(e => e.VttkShtypName).HasMaxLength(200);
//            entity.Property(e => e.VttkSdabw).HasMaxLength(20);
//            entity.Property(e => e.VttkRoute).HasMaxLength(50);
//            entity.Property(e => e.VttkRouteName).HasMaxLength(200);
//            entity.Property(e => e.VttkAdd01).HasMaxLength(50);
//            entity.Property(e => e.VttkText1).HasMaxLength(50);
//            entity.Property(e => e.VttkDptbg);
//            entity.Property(e => e.VttkUptbg).HasMaxLength(20);
//            entity.Property(e => e.VttkDatbg);
//            entity.Property(e => e.VttkUatbg).HasMaxLength(20);
//            entity.Property(e => e.VttkDpten);
//            entity.Property(e => e.VttkUpten).HasMaxLength(20);
//            entity.Property(e => e.VttkDaten);
//            entity.Property(e => e.VttkUaten).HasMaxLength(20);

//            entity.Property(e => e.TspatVtext).HasMaxLength(200);
//            entity.Property(e => e.ZsdMobAppRenInZone).HasMaxLength(50);
//            entity.Property(e => e.ZsdMobAppRenZoneDistance).HasColumnType("decimal(18,2)");

//            entity.Property(e => e.LipsVbeln).HasMaxLength(50);
//            entity.Property(e => e.LipsPosnr).HasMaxLength(10);

//            entity.Property(e => e.TotGross).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.TotOrder).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.TotInvoices).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.TotDiscount).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.TotReturn).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.RetailBl).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.SdBl).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.CosmoBl).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.PrvtHosptlBl).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.TendrBl).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.ExportBl).HasColumnType("decimal(18,3)");
//            entity.Property(e => e.ClinicBl).HasColumnType("decimal(18,3)");

//            entity.Property(e => e.Svbeln).HasMaxLength(50);
//            entity.Property(e => e.Skunnr).HasMaxLength(20);
//            entity.Property(e => e.Smatnr).HasMaxLength(50);
//            entity.Property(e => e.SerdatBegin);
//            entity.Property(e => e.SerdatEnd);
//            entity.Property(e => e.Smatkl).HasMaxLength(50);
//            entity.Property(e => e.Svkorg).HasMaxLength(20);
//            entity.Property(e => e.Svtweg).HasMaxLength(20);
//            entity.Property(e => e.Sspart).HasMaxLength(20);
//            entity.Property(e => e.Svkbur).HasMaxLength(50);
//            entity.Property(e => e.S20fkart).HasMaxLength(20);
//            entity.Property(e => e.S20vbeln).HasMaxLength(50);
//            entity.Property(e => e.SfkdatBegin);
//            entity.Property(e => e.SfkdatEnd);
//            entity.Property(e => e.Sernam).HasMaxLength(50);
//            entity.Property(e => e.S20rfbsk).HasMaxLength(20);
//            entity.Property(e => e.S20clrst).HasMaxLength(20);
//            entity.Property(e => e.S20bzirk).HasMaxLength(20);
//            entity.Property(e => e.S20prsfd).HasMaxLength(20);
//            entity.Property(e => e.S20rec).HasMaxLength(20);
//            entity.Property(e => e.S22tknum).HasMaxLength(50);
//            entity.Property(e => e.S21knuma).HasMaxLength(50);
//            entity.Property(e => e.Skdgrp).HasMaxLength(50);
//            entity.Property(e => e.SbillErdatBegin);
//            entity.Property(e => e.SbillErdatEnd);

//            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
//            entity.Property(e => e.BatchId).HasMaxLength(100);

//            // ✅ NEW UNIQUE KEY
//            entity.HasIndex(e => new { e.VbrkVbeln, e.VbrpPosnr, e.SbillErdatBegin })
//                .IsUnique()
//                .HasDatabaseName("IX_ZVA05_VbrkVbeln_VbrpPosnr_SbillErdatBegin_Unique");

//            entity.HasIndex(e => e.Vbeln).HasDatabaseName("IX_ZVA05_Vbeln");
//            entity.HasIndex(e => e.Posnr).HasDatabaseName("IX_ZVA05_Posnr");
//            entity.HasIndex(e => e.VbrkVbeln).HasDatabaseName("IX_ZVA05_VbrkVbeln");
//            entity.HasIndex(e => e.VbrpPosnr).HasDatabaseName("IX_ZVA05_VbrpPosnr");
//            entity.HasIndex(e => e.VbrkFkdat).HasDatabaseName("IX_ZVA05_VbrkFkdat");
//            entity.HasIndex(e => e.VbrkErdat).HasDatabaseName("IX_ZVA05_VbrkErdat");
//            entity.HasIndex(e => e.Vtweg).HasDatabaseName("IX_ZVA05_Vtweg");
//            entity.HasIndex(e => e.Vkorg).HasDatabaseName("IX_ZVA05_Vkorg");
//            entity.HasIndex(e => e.Vkbur).HasDatabaseName("IX_ZVA05_Vkbur");
//            entity.HasIndex(e => e.Kunnr).HasDatabaseName("IX_ZVA05_Kunnr");
//            entity.HasIndex(e => e.Matnr).HasDatabaseName("IX_ZVA05_Matnr");
//            entity.HasIndex(e => e.Ernam).HasDatabaseName("IX_ZVA05_Ernam");
//            entity.HasIndex(e => e.VbapKdgrpAna).HasDatabaseName("IX_ZVA05_VbapKdgrpAna");
//            entity.HasIndex(e => e.Gbstk).HasDatabaseName("IX_ZVA05_Gbstk");
//            entity.HasIndex(e => e.Gbsta).HasDatabaseName("IX_ZVA05_Gbsta");
//            entity.HasIndex(e => e.Lfgsk).HasDatabaseName("IX_ZVA05_Lfgsk");
//            entity.HasIndex(e => e.Lfgsa).HasDatabaseName("IX_ZVA05_Lfgsa");
//            entity.HasIndex(e => e.VbrkRfbsk).HasDatabaseName("IX_ZVA05_VbrkRfbsk");
//            entity.HasIndex(e => e.VbrkClrst).HasDatabaseName("IX_ZVA05_VbrkClrst");
//            entity.HasIndex(e => e.VbrkFksto).HasDatabaseName("IX_ZVA05_VbrkFksto");
//            entity.HasIndex(e => e.SbillErdatBegin).HasDatabaseName("IX_ZVA05_SbillErdatBegin");
//            entity.HasIndex(e => e.BatchId).HasDatabaseName("IX_ZVA05_BatchId");
//            entity.HasIndex(e => e.CreatedAt).HasDatabaseName("IX_ZVA05_CreatedAt");
//        });

//        modelBuilder.Entity<SyncProgress>(entity =>
//        {
//            entity.HasKey(e => e.Id);
//            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
//            entity.HasIndex(e => e.BatchId).HasDatabaseName("IX_SyncProgress_BatchId");
//            entity.HasIndex(e => e.Status).HasDatabaseName("IX_SyncProgress_Status");
//            entity.HasIndex(e => e.CreatedAt).HasDatabaseName("IX_SyncProgress_CreatedAt");
//        });

//        modelBuilder.Entity<SoficoCosmeticsEntity>(e =>
//        {
//            e.ToTable("SoficoCosmetics");
//            e.HasKey(x => x.Customer);
//            e.Property(x => x.Customer).HasMaxLength(510);
//            e.Property(x => x.Name).HasMaxLength(510);
//            e.Property(x => x.DistributionChannel).HasMaxLength(510);

//            e.HasIndex(x => x.DistributionChannel);
//        });
//    }
//}

using Microsoft.EntityFrameworkCore;
using DBSales.DTOs;
using DBSales.Models;
using ODataIntegration.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<ZVA05Entity> ZVA05Data => Set<ZVA05Entity>();
    public DbSet<SyncProgress> SyncProgress => Set<SyncProgress>();
    public DbSet<SyncMarker> SyncMarkers => Set<SyncMarker>();

    public DbSet<SoficoCosmeticsEntity> SoficoCosmetics { get; set; } = null!;
    public DbSet<TargetAggDto> TargetAgg => Set<TargetAggDto>();
    public DbSet<Calendar2026Entity> Calendar2026 { get; set; } = null!;
    public DbSet<Target02Entity> Target02 { get; set; } = null!;
    public DbSet<ZCollectionEntity> ZCollection { get; set; } = null!;
    public DbSet<ZStockEntity> ZStocks { get; set; } = null!;
    public DbSet<StockSummary> StockSummaries { get; set; } = null!;
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ZStockEntity>().HasNoKey();
        modelBuilder.Entity<StockSummary>().HasNoKey()
        .ToTable("Stock_Summary");

        modelBuilder.Entity<ZCollectionEntity>().HasNoKey().ToTable("z_collection");

        modelBuilder.Entity<SyncMarker>(e =>
        {
            e.HasIndex(x => new { x.MarkerKey, x.MarkerDate }).IsUnique();
            e.Property(x => x.MarkerKey).HasMaxLength(50).IsRequired();
            e.Property(x => x.Note).HasMaxLength(200);
        });

        modelBuilder.Entity<DayTargetDto>(e =>
        {
            e.HasNoKey();
            e.ToView(null);

            e.Property(x => x.DayTarget).HasPrecision(18, 3);
            e.Property(x => x.MonthTarget).HasPrecision(18, 3);
            e.Property(x => x.Pres).HasPrecision(18, 6);
        });

        modelBuilder.Entity<TargetAggDto>(e =>
        {
            e.HasNoKey();
            e.ToView(null);

            e.Property(x => x.DayTarget).HasPrecision(18, 3);
            e.Property(x => x.MonthTarget).HasPrecision(18, 3);
        });

        modelBuilder.Entity<Calendar2026Entity>(e =>
        {
            e.ToTable("Calendar2026");
            e.HasKey(x => x.FullDate);
            e.Property(x => x.FullDate).HasColumnType("date");

            e.HasIndex(x => x.FullDate).HasDatabaseName("IX_Calendar2026_FullDate");
            e.HasIndex(x => new { x.YearNumber, x.MonthNumber }).HasDatabaseName("IX_Calendar2026_Year_Month");
        });

        modelBuilder.Entity<Target02Entity>(e =>
        {
            e.ToTable("Target02");
            e.HasNoKey();

            e.Property(x => x.PersNo).HasColumnName("Pers#No#");
            e.Property(x => x.SOrg).HasColumnName("SOrg#");
            e.Property(x => x.SOff).HasColumnName("SOff#");

            e.Property(x => x.Target).HasPrecision(18, 3);

            e.Property(x => x.MonthInt)
                .HasComputedColumnSql("TRY_CONVERT(int, LTRIM(RTRIM([MONTHT])))", stored: false);

            e.HasIndex(x => x.MonthInt).HasDatabaseName("IX_Target02_MonthInt");
        });

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("AppUsers");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Password).IsRequired().HasMaxLength(255);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
            entity.HasIndex(e => e.Username).IsUnique();
        });

        modelBuilder.Entity<AppUser>().HasData(
            new AppUser
            {
                Id = 1,
                Username = "admin",
                Password = "admin123",
                FullName = "Administrator",
                Email = "admin@example.com",
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        modelBuilder.Entity<ZVA05Entity>(entity =>
        {
            entity.ToTable("ZVA05Data");

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.Property(e => e.Vbeln).HasMaxLength(50);
            entity.Property(e => e.Posnr).HasMaxLength(10);
            entity.Property(e => e.Netwr).HasColumnType("decimal(18,3)");
            entity.Property(e => e.Audat);
            entity.Property(e => e.Erzet).HasMaxLength(50);
            entity.Property(e => e.Pernr).HasMaxLength(20);
            entity.Property(e => e.Parvw).HasMaxLength(20);
            entity.Property(e => e.Bstnk).HasMaxLength(50);

            entity.Property(e => e.Kbmeng).HasColumnType("decimal(18,3)");
            entity.Property(e => e.Kwmeng).HasColumnType("decimal(18,3)");
            entity.Property(e => e.Netpr).HasColumnType("decimal(18,3)");
            entity.Property(e => e.VbapNetwr).HasColumnType("decimal(18,3)");

            entity.Property(e => e.VbrkVbeln).HasMaxLength(50);
            entity.Property(e => e.VbrpPosnr).HasMaxLength(10);
            entity.Property(e => e.VbrkNetwr).HasColumnType("decimal(18,3)");
            entity.Property(e => e.VbrpNetwr).HasColumnType("decimal(18,3)");
            entity.Property(e => e.VbrpMwsbp).HasColumnType("decimal(18,3)");
            entity.Property(e => e.VbrpFkimg).HasColumnType("decimal(18,3)");
            entity.Property(e => e.VbrpPrsfd).HasMaxLength(5);
            entity.Property(e => e.VbrpUepos).HasMaxLength(10);

            entity.Property(e => e.VbrkFkart).HasMaxLength(20);
            entity.Property(e => e.VbrkFkdat);
            entity.Property(e => e.VbrkRfbsk).HasMaxLength(5);
            entity.Property(e => e.VbrkClrst).HasMaxLength(5);
            entity.Property(e => e.VbrkFksto);
            entity.Property(e => e.VbrkErdat);

            entity.Property(e => e.Ernam).HasMaxLength(50);
            entity.Property(e => e.Werks).HasMaxLength(20);
            entity.Property(e => e.T001wName1).HasMaxLength(200);
            entity.Property(e => e.Vkbur).HasMaxLength(50);
            entity.Property(e => e.TvkbtBezei).HasMaxLength(200);
            entity.Property(e => e.Vkorg).HasMaxLength(20);
            entity.Property(e => e.Vtweg).HasMaxLength(20);
            entity.Property(e => e.VtwegT).HasMaxLength(100);

            entity.Property(e => e.Kunnr).HasMaxLength(20);
            entity.Property(e => e.NameKunag).HasMaxLength(200);
            entity.Property(e => e.Matnr).HasMaxLength(50);
            entity.Property(e => e.Arktx).HasMaxLength(250);
            entity.Property(e => e.VbapMatkl).HasMaxLength(50);
            entity.Property(e => e.T023tWgbez).HasMaxLength(200);
            entity.Property(e => e.VbrpCharg).HasMaxLength(50);
            entity.Property(e => e.VbapKdgrpAna).HasMaxLength(20);
            entity.Property(e => e.T151tKtext).HasMaxLength(200);
            entity.Property(e => e.Vbtyp).HasMaxLength(5);
            entity.Property(e => e.Vrkme).HasMaxLength(20);
            entity.Property(e => e.VbrkBzirk).HasMaxLength(20);
            entity.Property(e => e.VbrkBzirkName).HasMaxLength(200);

            entity.Property(e => e.Prsdt);
            entity.Property(e => e.Edatu);
            entity.Property(e => e.Wadat);
            entity.Property(e => e.Mbdat);

            entity.Property(e => e.Gbstk).HasMaxLength(5);
            entity.Property(e => e.Lfgsk).HasMaxLength(5);
            entity.Property(e => e.Gbsta).HasMaxLength(5);
            entity.Property(e => e.Lfgsa).HasMaxLength(5);

            entity.Property(e => e.GbstkT).HasMaxLength(50);
            entity.Property(e => e.LfgskT).HasMaxLength(50);
            entity.Property(e => e.GbstaT).HasMaxLength(50);
            entity.Property(e => e.LfgsaT).HasMaxLength(50);

            entity.Property(e => e.AuartT).HasMaxLength(200);
            entity.Property(e => e.Auart).HasMaxLength(10);
            entity.Property(e => e.VbakZsMonth).HasMaxLength(20);
            entity.Property(e => e.VbapKnumaAg).HasMaxLength(50);
            entity.Property(e => e.VbapRoute).HasMaxLength(50);
            entity.Property(e => e.VbapSpart).HasMaxLength(20);

            entity.Property(e => e.VbrpKzwi1).HasColumnType("decimal(18,3)");
            entity.Property(e => e.VbrpKzwi2).HasColumnType("decimal(18,3)");
            entity.Property(e => e.VbrpKzwi3).HasColumnType("decimal(18,3)");
            entity.Property(e => e.VbrpKzwi4).HasColumnType("decimal(18,3)");
            entity.Property(e => e.VbrpKzwi5).HasColumnType("decimal(18,3)");
            entity.Property(e => e.VbrpKzwi6).HasColumnType("decimal(18,3)");
            entity.Property(e => e.VbrpKzwio).HasColumnType("decimal(18,3)");
            entity.Property(e => e.VbrpKzwip).HasColumnType("decimal(18,3)");
            entity.Property(e => e.VbrpKzwir).HasColumnType("decimal(18,3)");
            entity.Property(e => e.VbrpKzwit).HasColumnType("decimal(18,3)");
            entity.Property(e => e.VbrpKzwiv).HasColumnType("decimal(18,3)");
            entity.Property(e => e.VbrpKzwiw).HasColumnType("decimal(18,3)");
            entity.Property(e => e.VbepBmeng).HasColumnName("VbepBmeng").HasPrecision(18, 3);
            entity.Property(e => e.ZsdRbillsReceived).HasMaxLength(5);
            entity.Property(e => e.ZsdRbillsReceivedDate);
            entity.Property(e => e.ZsdRbillsReceivedNo).HasMaxLength(50);

            entity.Property(e => e.ZsdMobDispatchInZone).HasMaxLength(50);
            entity.Property(e => e.ZsdMobDispatchZoneDistance).HasColumnType("decimal(18,2)");
            entity.Property(e => e.ZsdMobDispatchPernr).HasMaxLength(20);
            entity.Property(e => e.ZsdMobDispatchDispatchBy).HasMaxLength(100);
            entity.Property(e => e.ZsdMobDispatchDispatchDate);
            entity.Property(e => e.ZsdMobDispatchDispatchTime).HasMaxLength(20);
            entity.Property(e => e.DispatchDelStat).HasMaxLength(100);
            entity.Property(e => e.ZsdMobDispatchRejectReason).HasMaxLength(100);
            entity.Property(e => e.DisDeliverStatus).HasMaxLength(100);

            entity.Property(e => e.VttkTknum).HasMaxLength(50);
            entity.Property(e => e.VttkShtyp).HasMaxLength(20);
            entity.Property(e => e.VttkShtypName).HasMaxLength(200);
            entity.Property(e => e.VttkSdabw).HasMaxLength(20);
            entity.Property(e => e.VttkRoute).HasMaxLength(50);
            entity.Property(e => e.VttkRouteName).HasMaxLength(200);
            entity.Property(e => e.VttkAdd01).HasMaxLength(50);
            entity.Property(e => e.VttkText1).HasMaxLength(50);
            entity.Property(e => e.VttkDptbg);
            entity.Property(e => e.VttkUptbg).HasMaxLength(20);
            entity.Property(e => e.VttkDatbg);
            entity.Property(e => e.VttkUatbg).HasMaxLength(20);
            entity.Property(e => e.VttkDpten);
            entity.Property(e => e.VttkUpten).HasMaxLength(20);
            entity.Property(e => e.VttkDaten);
            entity.Property(e => e.VttkUaten).HasMaxLength(20);

            entity.Property(e => e.TspatVtext).HasMaxLength(200);
            entity.Property(e => e.ZsdMobAppRenInZone).HasMaxLength(50);
            entity.Property(e => e.ZsdMobAppRenZoneDistance).HasColumnType("decimal(18,2)");

            entity.Property(e => e.LipsVbeln).HasMaxLength(50);
            entity.Property(e => e.LipsPosnr).HasMaxLength(10);

            entity.Property(e => e.TotGross).HasColumnType("decimal(18,3)");
            entity.Property(e => e.TotOrder).HasColumnType("decimal(18,3)");
            entity.Property(e => e.TotInvoices).HasColumnType("decimal(18,3)");
            entity.Property(e => e.TotDiscount).HasColumnType("decimal(18,3)");
            entity.Property(e => e.TotReturn).HasColumnType("decimal(18,3)");
            entity.Property(e => e.RetailBl).HasColumnType("decimal(18,3)");
            entity.Property(e => e.SdBl).HasColumnType("decimal(18,3)");
            entity.Property(e => e.CosmoBl).HasColumnType("decimal(18,3)");
            entity.Property(e => e.PrvtHosptlBl).HasColumnType("decimal(18,3)");
            entity.Property(e => e.TendrBl).HasColumnType("decimal(18,3)");
            entity.Property(e => e.ExportBl).HasColumnType("decimal(18,3)");
            entity.Property(e => e.ClinicBl).HasColumnType("decimal(18,3)");

            entity.Property(e => e.Svbeln).HasMaxLength(50);
            entity.Property(e => e.Skunnr).HasMaxLength(20);
            entity.Property(e => e.Smatnr).HasMaxLength(50);
            entity.Property(e => e.SerdatBegin);
            entity.Property(e => e.SerdatEnd);
            entity.Property(e => e.Smatkl).HasMaxLength(50);
            entity.Property(e => e.Svkorg).HasMaxLength(20);
            entity.Property(e => e.Svtweg).HasMaxLength(20);
            entity.Property(e => e.Sspart).HasMaxLength(20);
            entity.Property(e => e.Svkbur).HasMaxLength(50);
            entity.Property(e => e.S20fkart).HasMaxLength(20);
            entity.Property(e => e.S20vbeln).HasMaxLength(50);
            entity.Property(e => e.SfkdatBegin);
            entity.Property(e => e.SfkdatEnd);
            entity.Property(e => e.Sernam).HasMaxLength(50);
            entity.Property(e => e.S20rfbsk).HasMaxLength(20);
            entity.Property(e => e.S20clrst).HasMaxLength(20);
            entity.Property(e => e.S20bzirk).HasMaxLength(20);
            entity.Property(e => e.S20prsfd).HasMaxLength(20);
            entity.Property(e => e.S20rec).HasMaxLength(20);
            entity.Property(e => e.S22tknum).HasMaxLength(50);
            entity.Property(e => e.S21knuma).HasMaxLength(50);
            entity.Property(e => e.Skdgrp).HasMaxLength(50);
            entity.Property(e => e.SbillErdatBegin);
            entity.Property(e => e.SbillErdatEnd);

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
            entity.Property(e => e.BatchId).HasMaxLength(100);

            // بدون uniqueness
            entity.HasIndex(e => new { e.VbrkVbeln, e.VbrpPosnr, e.SbillErdatBegin })
                .HasDatabaseName("IX_ZVA05_VbrkVbeln_VbrpPosnr_SbillErdatBegin");

            entity.HasIndex(e => e.Vbeln).HasDatabaseName("IX_ZVA05_Vbeln");
            entity.HasIndex(e => e.Posnr).HasDatabaseName("IX_ZVA05_Posnr");
            entity.HasIndex(e => e.VbrkVbeln).HasDatabaseName("IX_ZVA05_VbrkVbeln");
            entity.HasIndex(e => e.VbrpPosnr).HasDatabaseName("IX_ZVA05_VbrpPosnr");
            entity.HasIndex(e => e.VbrkFkdat).HasDatabaseName("IX_ZVA05_VbrkFkdat");
            entity.HasIndex(e => e.VbrkErdat).HasDatabaseName("IX_ZVA05_VbrkErdat");
            entity.HasIndex(e => e.Vtweg).HasDatabaseName("IX_ZVA05_Vtweg");
            entity.HasIndex(e => e.Vkorg).HasDatabaseName("IX_ZVA05_Vkorg");
            entity.HasIndex(e => e.Vkbur).HasDatabaseName("IX_ZVA05_Vkbur");
            entity.HasIndex(e => e.Kunnr).HasDatabaseName("IX_ZVA05_Kunnr");
            entity.HasIndex(e => e.Matnr).HasDatabaseName("IX_ZVA05_Matnr");
            entity.HasIndex(e => e.Ernam).HasDatabaseName("IX_ZVA05_Ernam");
            entity.HasIndex(e => e.VbapKdgrpAna).HasDatabaseName("IX_ZVA05_VbapKdgrpAna");
            entity.HasIndex(e => e.Gbstk).HasDatabaseName("IX_ZVA05_Gbstk");
            entity.HasIndex(e => e.Gbsta).HasDatabaseName("IX_ZVA05_Gbsta");
            entity.HasIndex(e => e.Lfgsk).HasDatabaseName("IX_ZVA05_Lfgsk");
            entity.HasIndex(e => e.Lfgsa).HasDatabaseName("IX_ZVA05_Lfgsa");
            entity.HasIndex(e => e.VbrkRfbsk).HasDatabaseName("IX_ZVA05_VbrkRfbsk");
            entity.HasIndex(e => e.VbrkClrst).HasDatabaseName("IX_ZVA05_VbrkClrst");
            entity.HasIndex(e => e.VbrkFksto).HasDatabaseName("IX_ZVA05_VbrkFksto");
            entity.HasIndex(e => e.SbillErdatBegin).HasDatabaseName("IX_ZVA05_SbillErdatBegin");
            entity.HasIndex(e => e.BatchId).HasDatabaseName("IX_ZVA05_BatchId");
            entity.HasIndex(e => e.CreatedAt).HasDatabaseName("IX_ZVA05_CreatedAt");
        });

        modelBuilder.Entity<SyncProgress>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
            entity.HasIndex(e => e.BatchId).HasDatabaseName("IX_SyncProgress_BatchId");
            entity.HasIndex(e => e.Status).HasDatabaseName("IX_SyncProgress_Status");
            entity.HasIndex(e => e.CreatedAt).HasDatabaseName("IX_SyncProgress_CreatedAt");
        });

        modelBuilder.Entity<SoficoCosmeticsEntity>(e =>
        {
            e.ToTable("SoficoCosmetics");
            e.HasKey(x => x.Customer);
            e.Property(x => x.Customer).HasMaxLength(510);
            e.Property(x => x.Name).HasMaxLength(510);
            e.Property(x => x.DistributionChannel).HasMaxLength(510);

            e.HasIndex(x => x.DistributionChannel);
        });
    }
}