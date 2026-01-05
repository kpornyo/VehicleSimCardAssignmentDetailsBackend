using Microsoft.EntityFrameworkCore;
using VehicleSimCardAssignmentDetailsBackend.Models;

namespace VehicleSimCardAssignmentDetailsBackend.Data;

public partial class VehicleSimCardAssignContext : DbContext
{
    public VehicleSimCardAssignContext(
        DbContextOptions<VehicleSimCardAssignContext> options
    ) : base(options)
    {
    }

    public virtual DbSet<TblGenUserAccount> TblGenUserAccounts { get; set; }
    public virtual DbSet<TblSimVendor> TblSimVendors { get; set; }
    public virtual DbSet<TblTracker> TblTrackers { get; set; }
    public virtual DbSet<TblVehicleRegisterationNumber> TblVehicleRegisterationNumbers { get; set; }
    public virtual DbSet<TblVehicleSimCardAssignment> TblVehicleSimCardAssignments { get; set; }
    public virtual DbSet<VwVehicleSimCardAssignment> VwVehicleSimCardAssignments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblGenUserAccount>(entity =>
        {
            entity.HasKey(e => e.UsaIdpk);

            entity.ToTable("tblGenUserAccount");

            entity.Property(e => e.UsaIdpk).HasColumnName("usaIDpk");
            entity.Property(e => e.UsaActive).HasColumnName("usaActive");
            entity.Property(e => e.UsaCreationDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("usaCreationDate");
            entity.Property(e => e.UsaEndDate)
                .HasColumnType("datetime")
                .HasColumnName("usaEndDate");
            entity.Property(e => e.UsaPassword)
                .HasMaxLength(50)
                .HasColumnName("usaPassword");
            entity.Property(e => e.UsaStartDate)
                .HasColumnType("datetime")
                .HasColumnName("usaStartDate");
            entity.Property(e => e.UsaUserName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("usaUserName");
        });

        modelBuilder.Entity<TblSimVendor>(entity =>
        {
            entity.HasKey(e => e.SvdIdpk);

            entity.ToTable("tblSimVendor");

            entity.Property(e => e.SvdIdpk).HasColumnName("svdIDpk");
            entity.Property(e => e.SvdActive).HasColumnName("svdActive");
            entity.Property(e => e.SvdCreatedByUserIdfk).HasColumnName("svdCreatedByUserIDfk");
            entity.Property(e => e.SvdCreationDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("svdCreationDate");
            entity.Property(e => e.SvdName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("svdName");
            entity.Property(e => e.SvdShortName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("svdShortName");
        });

        modelBuilder.Entity<TblTracker>(entity =>
        {
            entity.HasKey(e => e.TrkIdpk);

            entity.ToTable("tblTracker");

            entity.Property(e => e.TrkIdpk).HasColumnName("trkIDpk");
            entity.Property(e => e.TrkActive).HasColumnName("trkActive");
            entity.Property(e => e.TrkCreatedByUserIdfk).HasColumnName("trkCreatedByUserIDfk");
            entity.Property(e => e.TrkCreationDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("trkCreationDate");
            entity.Property(e => e.TrkModel)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("trkModel");
            entity.Property(e => e.TrkName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("trkName");
            entity.Property(e => e.TrkShortName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("trkShortName");
            entity.Property(e => e.TrkUrl)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("trkUrl");
            entity.Property(e => e.TrkVendor)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("trkVendor");
        });

        modelBuilder.Entity<TblVehicleRegisterationNumber>(entity =>
        {
            entity.HasKey(e => e.VrnIdpk);

            entity.ToTable("tblVehicleRegisterationNumber");

            entity.Property(e => e.VrnIdpk).HasColumnName("vrnIDpk");
            entity.Property(e => e.VrnActive).HasColumnName("vrnActive");
            entity.Property(e => e.VrnCreatedByUserIdfk).HasColumnName("vrnCreatedByUserIDfk");
            entity.Property(e => e.VrnCreationDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("vrnCreationDate");
            entity.Property(e => e.VrnName)
                .HasMaxLength(50)
                .HasColumnName("vrnName");
            entity.Property(e => e.VrnShortName)
                .HasMaxLength(50)
                .HasColumnName("vrnShortName");
        });

        modelBuilder.Entity<TblVehicleSimCardAssignment>(entity =>
        {
            entity.HasKey(e => e.VsaIdpk);

            entity.ToTable("tblVehicleSimCardAssignment");

            entity.Property(e => e.VsaIdpk).HasColumnName("vsaIDpk");
            entity.Property(e => e.VsaActive).HasColumnName("vsaActive");
            entity.Property(e => e.VsaCreatedByUserIdfk).HasColumnName("vsaCreatedByUserIDfk");
            entity.Property(e => e.VsaCreationDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("vsaCreationDate");
            entity.Property(e => e.VsaEndDate)
                .HasColumnType("datetime")
                .HasColumnName("vsaEndDate");
            entity.Property(e => e.VsaMobileNumber)
                .HasMaxLength(50)
                .HasColumnName("vsaMobileNumber");
            entity.Property(e => e.VsaRemarks)
                .HasMaxLength(200)
                .HasColumnName("vsaRemarks");
            entity.Property(e => e.VsaSimvendorIdfk).HasColumnName("vsaSimvendorIDfk");
            entity.Property(e => e.VsaStartDate)
                .HasColumnType("datetime")
                .HasColumnName("vsaStartDate");
            entity.Property(e => e.VsaTrackerUrlIdfk).HasColumnName("vsaTrackerUrlIDfk");
            entity.Property(e => e.VsaTrackerVendorIdfk).HasColumnName("vsaTrackerVendorIDfk");
            entity.Property(e => e.VsaVehicleRegisterationNumberIdfk).HasColumnName("vsaVehicleRegisterationNumberIDfk");
        });

        modelBuilder.Entity<VwVehicleSimCardAssignment>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwVehicleSimCardAssignment");
            entity.Property(e => e.VsaIDpk);            
            entity.Property(e => e.SvdName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("svdName");
            entity.Property(e => e.TrkUrl)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("trkUrl");
            entity.Property(e => e.TrkVendor)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("trkVendor");
            entity.Property(e => e.VrnName)
                .HasMaxLength(50)
                .HasColumnName("vrnName");
            entity.Property(e => e.VsaActive).HasColumnName("vsaActive");
            entity.Property(e => e.VsaEndDate)
                .HasColumnType("datetime")
                .HasColumnName("vsaEndDate");
            entity.Property(e => e.VsaMobileNumber)
                .HasMaxLength(50)
                .HasColumnName("vsaMobileNumber");
            entity.Property(e => e.VsaRemarks)
                .HasMaxLength(200)
                .HasColumnName("vsaRemarks");
            entity.Property(e => e.VsaStartDate)
                .HasColumnType("datetime")
                .HasColumnName("vsaStartDate");
        });

        //OnModelCreatingPartial(modelBuilder);
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
