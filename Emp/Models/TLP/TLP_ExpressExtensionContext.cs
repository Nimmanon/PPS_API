using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Emp.Models.TLP;

public partial class TLP_ExpressExtensionContext : DbContext
{
    public TLP_ExpressExtensionContext()
    {
    }

    public TLP_ExpressExtensionContext(DbContextOptions<TLP_ExpressExtensionContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AdjDetail> AdjDetails { get; set; }

    public virtual DbSet<AdjHeader> AdjHeaders { get; set; }

    public virtual DbSet<ExplainStatus> ExplainStatuses { get; set; }

    public virtual DbSet<InvDetail> InvDetails { get; set; }

    public virtual DbSet<InvHeader> InvHeaders { get; set; }

    public virtual DbSet<SetupEmpInformal> SetupEmpInformals { get; set; }

    public virtual DbSet<SetupUser> SetupUsers { get; set; }

    public virtual DbSet<StockAlertWarning> StockAlertWarnings { get; set; }

    public virtual DbSet<TrnMoneyLine> TrnMoneyLines { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=192.168.0.19;Database=TLP_ExpressExtension;Persist Security Info=True;User ID=sa;Password=tlp72534%;MultipleActiveResultSets=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AdjDetail>(entity =>
        {
            entity.ToTable("Adj_Detail", tb => tb.HasTrigger("trigInsert_AdjDetail"));

            entity.HasIndex(e => e.CheckId, "IX_Adj_DetailCheck").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AdjHeaderId).HasColumnName("Adj_HeaderID");
            entity.Property(e => e.CheckId).HasColumnName("CHECK_ID");
            entity.Property(e => e.EmpId)
                .HasMaxLength(10)
                .HasColumnName("EMP_ID");
            entity.Property(e => e.Posted).HasColumnName("POSTED");
            entity.Property(e => e.Refill)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("REFILL");
            entity.Property(e => e.Welfare)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("WELFARE");

            entity.HasOne(d => d.AdjHeader).WithMany(p => p.AdjDetails)
                .HasForeignKey(d => d.AdjHeaderId)
                .HasConstraintName("FK_Adj_Detail_Adj_Header");
        });

        modelBuilder.Entity<AdjHeader>(entity =>
        {
            entity.ToTable("Adj_Header");

            entity.HasIndex(e => e.CheckId, "IX_Adj_Check").IsUnique();

            entity.HasIndex(e => new { e.AdjPeriod, e.AdjNumber }, "IX_Adj_Code").IsUnique();

            entity.HasIndex(e => e.RefId, "IX_Adj_ID").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AdjNumber).HasColumnName("ADJ_NUMBER");
            entity.Property(e => e.AdjPeriod).HasColumnName("ADJ_PERIOD");
            entity.Property(e => e.CheckId).HasColumnName("CHECK_ID");
            entity.Property(e => e.CreateBy)
                .HasMaxLength(10)
                .HasColumnName("CREATE_BY");
            entity.Property(e => e.CreateDatetime)
                .HasColumnType("datetime")
                .HasColumnName("CREATE_DATETIME");
            entity.Property(e => e.Posted).HasColumnName("POSTED");
            entity.Property(e => e.RefId)
                .HasMaxLength(15)
                .HasColumnName("REF_ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(250)
                .HasColumnName("REMARK");
            entity.Property(e => e.Status).HasColumnName("STATUS");
        });

        modelBuilder.Entity<ExplainStatus>(entity =>
        {
            entity.ToTable("Explain_Status");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.Adj).HasColumnName("ADJ");
            entity.Property(e => e.Description)
                .HasMaxLength(50)
                .HasColumnName("DESCRIPTION");
        });

        modelBuilder.Entity<InvDetail>(entity =>
        {
            entity.ToTable("Inv_Detail");

            entity.HasIndex(e => new { e.InvHeaderId, e.Barcode }, "IX_Inv_DetailCode").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Barcode)
                .HasMaxLength(20)
                .HasColumnName("BARCODE");
            entity.Property(e => e.InvHeaderId).HasColumnName("Inv_HeaderID");
            entity.Property(e => e.Price)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("PRICE");
            entity.Property(e => e.Qty)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("QTY");

            entity.HasOne(d => d.InvHeader).WithMany(p => p.InvDetails)
                .HasForeignKey(d => d.InvHeaderId)
                .HasConstraintName("FK_Inv_Detail_Inv_Header");
        });

        modelBuilder.Entity<InvHeader>(entity =>
        {
            entity.ToTable("Inv_Header", tb => tb.HasTrigger("trigInsert_InvHeader"));

            entity.HasIndex(e => e.CheckId, "IX_Inv_Check").IsUnique();

            entity.HasIndex(e => new { e.InvPeriod, e.InvNumber }, "IX_Inv_Code").IsUnique();

            entity.HasIndex(e => e.RefId, "IX_Inv_ID").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CheckId).HasColumnName("CHECK_ID");
            entity.Property(e => e.CreateBy)
                .HasMaxLength(10)
                .HasColumnName("CREATE_BY");
            entity.Property(e => e.CreateDatetime)
                .HasColumnType("datetime")
                .HasColumnName("CREATE_DATETIME");
            entity.Property(e => e.EmpId)
                .HasMaxLength(10)
                .HasColumnName("EMP_ID");
            entity.Property(e => e.InvNumber).HasColumnName("INV_NUMBER");
            entity.Property(e => e.InvPeriod).HasColumnName("INV_PERIOD");
            entity.Property(e => e.RefId)
                .HasMaxLength(15)
                .HasColumnName("REF_ID");
            entity.Property(e => e.Status).HasColumnName("STATUS");
            entity.Property(e => e.SumPrice)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("SUM_PRICE");
        });

        modelBuilder.Entity<SetupEmpInformal>(entity =>
        {
            entity.HasKey(e => e.Empid);

            entity.ToTable("Setup_EmpInformal");

            entity.Property(e => e.Empid)
                .HasMaxLength(10)
                .HasColumnName("EMPID");
            entity.Property(e => e.Dept)
                .HasMaxLength(10)
                .HasColumnName("DEPT");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("NAME");
            entity.Property(e => e.Resignstatus).HasColumnName("RESIGNSTATUS");
        });

        modelBuilder.Entity<SetupUser>(entity =>
        {
            entity.ToTable("Setup_User");

            entity.Property(e => e.Id)
                .HasMaxLength(10)
                .HasColumnName("ID");
            entity.Property(e => e.Adj).HasColumnName("ADJ");
            entity.Property(e => e.AdjFf1).HasColumnName("ADJ_FF1");
            entity.Property(e => e.AdjFf2).HasColumnName("ADJ_FF2");
            entity.Property(e => e.AdjFf3).HasColumnName("ADJ_FF3");
            entity.Property(e => e.Admin).HasColumnName("ADMIN");
            entity.Property(e => e.Item).HasColumnName("ITEM");
            entity.Property(e => e.Password)
                .HasMaxLength(25)
                .HasColumnName("PASSWORD");
            entity.Property(e => e.Pos).HasColumnName("POS");
        });

        modelBuilder.Entity<StockAlertWarning>(entity =>
        {
            entity.ToTable("Stock_AlertWarning");

            entity.HasIndex(e => new { e.ExpBarcod, e.ExpLoccod }, "IX_ExpUnq").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Alert).HasColumnName("ALERT");
            entity.Property(e => e.ExpBarcod)
                .HasMaxLength(20)
                .HasColumnName("EXP_BARCOD");
            entity.Property(e => e.ExpLoccod)
                .HasMaxLength(4)
                .HasColumnName("EXP_LOCCOD");
            entity.Property(e => e.Favorite).HasColumnName("FAVORITE");
            entity.Property(e => e.MaxActive).HasColumnName("MAX_ACTIVE");
            entity.Property(e => e.MaxAlert)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("MAX_ALERT");
            entity.Property(e => e.MaxPer).HasColumnName("MAX_PER");
            entity.Property(e => e.MaxQty)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("MAX_QTY");
            entity.Property(e => e.MinActive).HasColumnName("MIN_ACTIVE");
            entity.Property(e => e.MinAlert)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("MIN_ALERT");
            entity.Property(e => e.MinPer).HasColumnName("MIN_PER");
            entity.Property(e => e.MinQty)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("MIN_QTY");
        });

        modelBuilder.Entity<TrnMoneyLine>(entity =>
        {
            entity.ToTable("Trn_MoneyLine");

            entity.HasIndex(e => e.FindId, "IX_FindID");

            entity.HasIndex(e => e.RefId, "IX_RefID");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Cash)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("CASH");
            entity.Property(e => e.CreateBy)
                .HasMaxLength(10)
                .HasColumnName("CREATE_BY");
            entity.Property(e => e.CreateDatetime)
                .HasColumnType("datetime")
                .HasColumnName("CREATE_DATETIME");
            entity.Property(e => e.Date).HasColumnName("DATE");
            entity.Property(e => e.EmpId)
                .HasMaxLength(10)
                .HasColumnName("EMP_ID");
            entity.Property(e => e.FindId).HasColumnName("FIND_ID");
            entity.Property(e => e.RefDetailId).HasColumnName("REF_DETAIL_ID");
            entity.Property(e => e.RefId)
                .HasMaxLength(15)
                .HasColumnName("REF_ID");
            entity.Property(e => e.Refill)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("REFILL");
            entity.Property(e => e.RefillBal)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("REFILL_BAL");
            entity.Property(e => e.Remark)
                .HasMaxLength(250)
                .HasColumnName("REMARK");
            entity.Property(e => e.Status).HasColumnName("STATUS");
            entity.Property(e => e.Welfare)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("WELFARE");
            entity.Property(e => e.WelfareBal)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("WELFARE_BAL");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
