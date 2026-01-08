using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Datacenter.Models;

public partial class DbDataCenter2021Context : DbContext
{
    public DbDataCenter2021Context()
    {
    }

    public DbDataCenter2021Context(DbContextOptions<DbDataCenter2021Context> options)
        : base(options)
    {
    }

    public virtual DbSet<AcBillingNoteDocHeader> AcBillingNoteDocHeaders { get; set; }

    public virtual DbSet<AcBillingNoteDocLine> AcBillingNoteDocLines { get; set; }

    public virtual DbSet<AcBillingNoteReceipt> AcBillingNoteReceipts { get; set; }

    public virtual DbSet<AcPhysicalInventoryCounter> AcPhysicalInventoryCounters { get; set; }

    public virtual DbSet<AcPhysicalInventoryPeriod> AcPhysicalInventoryPeriods { get; set; }

    public virtual DbSet<AcPhysicalInventoryRelateLocation> AcPhysicalInventoryRelateLocations { get; set; }

    public virtual DbSet<AcPhysicalInventoryTaskDetail> AcPhysicalInventoryTaskDetails { get; set; }

    public virtual DbSet<AcRunningNumberLog> AcRunningNumberLogs { get; set; }

    public virtual DbSet<CalSeqProductionHeader> CalSeqProductionHeaders { get; set; }

    public virtual DbSet<CalSeqProductionOrder> CalSeqProductionOrders { get; set; }

    public virtual DbSet<CalSeqProductionStockAdjust> CalSeqProductionStockAdjusts { get; set; }

    public virtual DbSet<CalSeqProductionStockOnhand> CalSeqProductionStockOnhands { get; set; }

    public virtual DbSet<CalSeqProductionSupplyOpen> CalSeqProductionSupplyOpens { get; set; }

    public virtual DbSet<DatacenterLogin> DatacenterLogins { get; set; }

    public virtual DbSet<DatacenterPageMaster> DatacenterPageMasters { get; set; }

    public virtual DbSet<DatacenterPageRole> DatacenterPageRoles { get; set; }

    public virtual DbSet<DumpdataProductionProposalModel> DumpdataProductionProposalModels { get; set; }

    public virtual DbSet<DumpdataSapAccount> DumpdataSapAccounts { get; set; }

    public virtual DbSet<DumpdataSapCostEstimate> DumpdataSapCostEstimates { get; set; }

    public virtual DbSet<DumpdataSapMaterialData> DumpdataSapMaterialDatas { get; set; }

    public virtual DbSet<DumpdataSapNotificationNotReleased> DumpdataSapNotificationNotReleaseds { get; set; }

    public virtual DbSet<DumpdataSapProductData> DumpdataSapProductDatas { get; set; }

    public virtual DbSet<DumpdataSapProductDataO> DumpdataSapProductDataOs { get; set; }

    public virtual DbSet<DumpdataSapProductionConfirmFgToWh06> DumpdataSapProductionConfirmFgToWh06s { get; set; }

    public virtual DbSet<DumpdataSapProductionLogOutsourcePo> DumpdataSapProductionLogOutsourcePos { get; set; }

    public virtual DbSet<DumpdataSapProductionOrderHeader> DumpdataSapProductionOrderHeaders { get; set; }

    public virtual DbSet<DumpdataSapProductionResourceReportingPoint> DumpdataSapProductionResourceReportingPoints { get; set; }

    public virtual DbSet<DumpdataSapProductionTaskMaterialConfirm> DumpdataSapProductionTaskMaterialConfirms { get; set; }

    public virtual DbSet<DumpdataSapPurchaseOrderLineStatusNotFinishRemainRm> DumpdataSapPurchaseOrderLineStatusNotFinishRemainRms { get; set; }

    public virtual DbSet<DumpdataSapPurchaseOrderMonitoring> DumpdataSapPurchaseOrderMonitorings { get; set; }

    public virtual DbSet<DumpdataSapTmpInboundForCal> DumpdataSapTmpInboundForCals { get; set; }

    public virtual DbSet<DumpdataSapTmpTaskOrder> DumpdataSapTmpTaskOrders { get; set; }

    public virtual DbSet<ExtDoorScannerLockLocation> ExtDoorScannerLockLocations { get; set; }

    public virtual DbSet<ExtDoorScannerLockSummarize> ExtDoorScannerLockSummarizes { get; set; }

    public virtual DbSet<ExtDoorScannerLockUseLog> ExtDoorScannerLockUseLogs { get; set; }

    public virtual DbSet<ExtSapMakerMaster> ExtSapMakerMasters { get; set; }

    public virtual DbSet<GetShopFloorError> GetShopFloorErrors { get; set; }

    public virtual DbSet<OsProductRelateLine> OsProductRelateLines { get; set; }

    public virtual DbSet<OsReceiveLocation> OsReceiveLocations { get; set; }

    public virtual DbSet<OsRecieveDocHeader> OsRecieveDocHeaders { get; set; }

    public virtual DbSet<OsRecieveDocLine> OsRecieveDocLines { get; set; }

    public virtual DbSet<OsRecieveDocLineDocStatusChange> OsRecieveDocLineDocStatusChanges { get; set; }

    public virtual DbSet<OsRecieveDocLineWeigh> OsRecieveDocLineWeighs { get; set; }

    public virtual DbSet<OsRecieveDocLineWeighGroupPrint> OsRecieveDocLineWeighGroupPrints { get; set; }

    public virtual DbSet<OsRecieveProcessControlHeader> OsRecieveProcessControlHeaders { get; set; }

    public virtual DbSet<OsRecieveProcessControlHeaderDocStatusChange> OsRecieveProcessControlHeaderDocStatusChanges { get; set; }

    public virtual DbSet<OsRecieveProcessControlLine> OsRecieveProcessControlLines { get; set; }

    public virtual DbSet<OsRecieveRunningNumberLog> OsRecieveRunningNumberLogs { get; set; }

    public virtual DbSet<PcBalanceMatConfirm> PcBalanceMatConfirms { get; set; }

    public virtual DbSet<PcBalanceMatForecast> PcBalanceMatForecasts { get; set; }

    public virtual DbSet<PcBalanceMatHeader> PcBalanceMatHeaders { get; set; }

    public virtual DbSet<PcBalanceMatPurchaseMonitor> PcBalanceMatPurchaseMonitors { get; set; }

    public virtual DbSet<PcBalanceMatQuantityConversion> PcBalanceMatQuantityConversions { get; set; }

    public virtual DbSet<PcBalanceMatStockOnhand> PcBalanceMatStockOnhands { get; set; }

    public virtual DbSet<PcBalanceMatSupply> PcBalanceMatSupplys { get; set; }

    public virtual DbSet<PcPrepareSupplyPrepareOrderLineAss> PcPrepareSupplyPrepareOrderLineAsses { get; set; }

    public virtual DbSet<PcPrepareSupplyScanTagPackingToShelf> PcPrepareSupplyScanTagPackingToShelfs { get; set; }

    public virtual DbSet<PcPrepareSupplyShelf> PcPrepareSupplyShelfs { get; set; }

    public virtual DbSet<PcPurchaseOrderConfirmDelivery> PcPurchaseOrderConfirmDeliverys { get; set; }

    public virtual DbSet<PdAutoMakeDetail> PdAutoMakeDetails { get; set; }

    public virtual DbSet<PdAutoMakeHeader> PdAutoMakeHeaders { get; set; }

    public virtual DbSet<PdConfirmNgByOrderDetail> PdConfirmNgByOrderDetails { get; set; }

    public virtual DbSet<PdConfirmNgByOrderHeader> PdConfirmNgByOrderHeaders { get; set; }

    public virtual DbSet<PdConfirmNgByOrderReserveLot> PdConfirmNgByOrderReserveLots { get; set; }

    public virtual DbSet<PdCrimpingMachinePlan> PdCrimpingMachinePlans { get; set; }

    public virtual DbSet<PdCrimpingMachinePlanLog> PdCrimpingMachinePlanLogs { get; set; }

    public virtual DbSet<PdCrimpingTmpStock> PdCrimpingTmpStocks { get; set; }

    public virtual DbSet<PdCrimpingTmpStockChangeLog> PdCrimpingTmpStockChangeLogs { get; set; }

    public virtual DbSet<PdCrimpingTmpStockLocation> PdCrimpingTmpStockLocations { get; set; }

    public virtual DbSet<PdProductionOrderRemark> PdProductionOrderRemarks { get; set; }

    public virtual DbSet<PdProductionOrderUpdateFieldDetail> PdProductionOrderUpdateFieldDetails { get; set; }

    public virtual DbSet<PdProductionOrderUpdateFieldHeader> PdProductionOrderUpdateFieldHeaders { get; set; }

    public virtual DbSet<PdProductionRequestMatSeq> PdProductionRequestMatSeqs { get; set; }

    public virtual DbSet<PnCustomerPackingTagGroupPrint> PnCustomerPackingTagGroupPrints { get; set; }

    public virtual DbSet<PnCustomerPackingTagGroupPrintRepack> PnCustomerPackingTagGroupPrintRepacks { get; set; }

    public virtual DbSet<PnCustomerPackingTagHeader> PnCustomerPackingTagHeaders { get; set; }

    public virtual DbSet<PnCustomerPackingTagImportLog> PnCustomerPackingTagImportLogs { get; set; }

    public virtual DbSet<PnCustomerPackingTagRunningNumberLog> PnCustomerPackingTagRunningNumberLogs { get; set; }

    public virtual DbSet<PnDeliveryPlan> PnDeliveryPlans { get; set; }

    public virtual DbSet<PnDeliveryPlanCal> PnDeliveryPlanCals { get; set; }

    public virtual DbSet<PnDeliveryPlanPairInvoice> PnDeliveryPlanPairInvoices { get; set; }

    public virtual DbSet<PnDeliveryPlanPairTag> PnDeliveryPlanPairTags { get; set; }

    public virtual DbSet<PnRouteCardConfirmationDetail> PnRouteCardConfirmationDetails { get; set; }

    public virtual DbSet<PnRouteCardHeader> PnRouteCardHeaders { get; set; }

    public virtual DbSet<PnRouteCardRunningNumberLog> PnRouteCardRunningNumberLogs { get; set; }

    public virtual DbSet<PnTmpCustomerInvoiceRinningTag> PnTmpCustomerInvoiceRinningTags { get; set; }

    public virtual DbSet<QaInspecActualHeader> QaInspecActualHeaders { get; set; }

    public virtual DbSet<QaInspecActualTopicData> QaInspecActualTopicDatas { get; set; }

    public virtual DbSet<QaInspecMeasuringResultList> QaInspecMeasuringResultLists { get; set; }

    public virtual DbSet<QaInspecMeasuringResultType> QaInspecMeasuringResultTypes { get; set; }

    public virtual DbSet<QaInspecMeasuringTool> QaInspecMeasuringTools { get; set; }

    public virtual DbSet<QaInspecTemplateHeader> QaInspecTemplateHeaders { get; set; }

    public virtual DbSet<QaInspecTemplateHeaderImage> QaInspecTemplateHeaderImages { get; set; }

    public virtual DbSet<QaInspecTemplateTopic> QaInspecTemplateTopics { get; set; }

    public virtual DbSet<QaPackingRefCustomer> QaPackingRefCustomers { get; set; }

    public virtual DbSet<QaPackingWeighFg> QaPackingWeighFgs { get; set; }

    public virtual DbSet<QaPackingWeighTag> QaPackingWeighTags { get; set; }

    public virtual DbSet<QaProblemDocLineLossMatPicking> QaProblemDocLineLossMatPickings { get; set; }

    public virtual DbSet<QaProblemDocLineLossMatPickingLine> QaProblemDocLineLossMatPickingLines { get; set; }

    public virtual DbSet<QaProblemDocLineNg> QaProblemDocLineNgs { get; set; }

    public virtual DbSet<QaProblemDocLineNgFine> QaProblemDocLineNgFines { get; set; }

    public virtual DbSet<QaProblemDocLineNgLine> QaProblemDocLineNgLines { get; set; }

    public virtual DbSet<QaProblemDocLineNgTask> QaProblemDocLineNgTasks { get; set; }

    public virtual DbSet<QaProblemDocLineReturn> QaProblemDocLineReturns { get; set; }

    public virtual DbSet<QaProblemHeader> QaProblemHeaders { get; set; }

    public virtual DbSet<QaProblemList> QaProblemLists { get; set; }

    public virtual DbSet<QaProblemRunningNumberLog> QaProblemRunningNumberLogs { get; set; }

    public virtual DbSet<SapAuthorization> SapAuthorizations { get; set; }

    public virtual DbSet<ShopfloorProductionOrderWorkingLog> ShopfloorProductionOrderWorkingLogs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=192.168.0.19;Database=dbDataCenter_2021;Persist Security Info=True;User ID=sa;Password=tlp72534%;MultipleActiveResultSets=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AcBillingNoteDocHeader>(entity =>
        {
            entity.ToTable("AC_BillingNote_DocHeaders");

            entity.HasIndex(e => e.DocId, "IX_AC_BillingNote_DocHeaders_DocId").IsUnique();

            entity.Property(e => e.AccountId).HasMaxLength(40);
            entity.Property(e => e.AccountName).HasMaxLength(80);
            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.DocId).HasMaxLength(25);
            entity.Property(e => e.ReffNo).HasMaxLength(25);
            entity.Property(e => e.Remark).HasMaxLength(250);
            entity.Property(e => e.ShortName).HasMaxLength(40);
            entity.Property(e => e.ThaiBahtText).HasMaxLength(250);
            entity.Property(e => e.TotalGrossPrice).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.TotalNetPrice).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.TotalVatPrice).HasColumnType("decimal(14, 4)");
        });

        modelBuilder.Entity<AcBillingNoteDocLine>(entity =>
        {
            entity.ToTable("AC_BillingNote_DocLines");

            entity.HasIndex(e => e.AcBillingNoteDocHeaderId, "IX_AC_BillingNote_DocLines_AC_BillingNote_DocHeaderId");

            entity.HasIndex(e => e.InvoiceId, "IX_AC_BillingNote_DocLines_InvoiceId").IsUnique();

            entity.Property(e => e.AcBillingNoteDocHeaderId).HasColumnName("AC_BillingNote_DocHeaderId");
            entity.Property(e => e.GrossPrice).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.InvoiceId).HasMaxLength(25);
            entity.Property(e => e.NetPrice).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.VatPrice).HasColumnType("decimal(14, 4)");

            entity.HasOne(d => d.AcBillingNoteDocHeader).WithMany(p => p.AcBillingNoteDocLines).HasForeignKey(d => d.AcBillingNoteDocHeaderId);
        });

        modelBuilder.Entity<AcBillingNoteReceipt>(entity =>
        {
            entity.ToTable("AC_BillingNote_Receipts");

            entity.HasIndex(e => e.AcBillingNoteDocHeaderId, "IX_AC_BillingNote_Receipts_AC_BillingNote_DocHeaderId").IsUnique();

            entity.HasIndex(e => e.DocId, "IX_AC_BillingNote_Receipts_DocId").IsUnique();

            entity.Property(e => e.AcBillingNoteDocHeaderId).HasColumnName("AC_BillingNote_DocHeaderId");
            entity.Property(e => e.BankCheque).HasMaxLength(25);
            entity.Property(e => e.BankTransfer).HasMaxLength(25);
            entity.Property(e => e.ChequeNo).HasMaxLength(25);
            entity.Property(e => e.DocId).HasMaxLength(25);
            entity.Property(e => e.ForPaymentOf).HasMaxLength(250);

            entity.HasOne(d => d.AcBillingNoteDocHeader).WithOne(p => p.AcBillingNoteReceipt).HasForeignKey<AcBillingNoteReceipt>(d => d.AcBillingNoteDocHeaderId);
        });

        modelBuilder.Entity<AcPhysicalInventoryCounter>(entity =>
        {
            entity.ToTable("AC_PhysicalInventory_Counters");

            entity.HasIndex(e => e.AcPhysicalInventoryTaskDetailId, "IX_AC_PhysicalInventory_Counters_AC_PhysicalInventory_TaskDetailId");

            entity.Property(e => e.AcPhysicalInventoryTaskDetailId).HasColumnName("AC_PhysicalInventory_TaskDetailId");
            entity.Property(e => e.CountedQuantity).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.Packing).HasColumnType("decimal(14, 4)");

            entity.HasOne(d => d.AcPhysicalInventoryTaskDetail).WithMany(p => p.AcPhysicalInventoryCounters).HasForeignKey(d => d.AcPhysicalInventoryTaskDetailId);
        });

        modelBuilder.Entity<AcPhysicalInventoryPeriod>(entity =>
        {
            entity.ToTable("AC_PhysicalInventory_Periods");

            entity.HasIndex(e => e.AuditGroupGuid, "IX_AC_PhysicalInventory_Periods_AuditGroupGUID").IsUnique();

            entity.Property(e => e.AuditGroupGuid).HasColumnName("AuditGroupGUID");
            entity.Property(e => e.AuditGroupName).HasMaxLength(50);
        });

        modelBuilder.Entity<AcPhysicalInventoryRelateLocation>(entity =>
        {
            entity.ToTable("AC_PhysicalInventory_RelateLocations");

            entity.HasIndex(e => new { e.AcPhysicalInventoryPeriodId, e.LogisticsAreaId }, "IX_AC_PhysicalInventory_RelateLocations_AC_PhysicalInventory_PeriodId_LogisticsAreaID").IsUnique();

            entity.Property(e => e.AcPhysicalInventoryPeriodId).HasColumnName("AC_PhysicalInventory_PeriodId");
            entity.Property(e => e.LogisticsAreaId)
                .HasMaxLength(40)
                .HasColumnName("LogisticsAreaID");

            entity.HasOne(d => d.AcPhysicalInventoryPeriod).WithMany(p => p.AcPhysicalInventoryRelateLocations).HasForeignKey(d => d.AcPhysicalInventoryPeriodId);
        });

        modelBuilder.Entity<AcPhysicalInventoryTaskDetail>(entity =>
        {
            entity.ToTable("AC_PhysicalInventory_TaskDetails");

            entity.HasIndex(e => e.AcPhysicalInventoryPeriodId, "IX_AC_PhysicalInventory_TaskDetails_AC_PhysicalInventory_PeriodId");

            entity.HasIndex(e => new { e.TaskId, e.ItemId }, "IX_AC_PhysicalInventory_TaskDetails_TaskID_ItemID").IsUnique();

            entity.Property(e => e.AcPhysicalInventoryPeriodId).HasColumnName("AC_PhysicalInventory_PeriodId");
            entity.Property(e => e.CountedQuantity).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.IdentifiedStockId)
                .HasMaxLength(40)
                .HasColumnName("IdentifiedStockID");
            entity.Property(e => e.ItemId).HasColumnName("ItemID");
            entity.Property(e => e.LogisticsAreaId)
                .HasMaxLength(40)
                .HasColumnName("LogisticsAreaID");
            entity.Property(e => e.LogisticsUnitId)
                .HasMaxLength(40)
                .HasColumnName("LogisticsUnitID");
            entity.Property(e => e.LogisticsUnitQuantity).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.ProductCategoryId)
                .HasMaxLength(40)
                .HasColumnName("ProductCategoryID");
            entity.Property(e => e.ProductDescription).HasMaxLength(80);
            entity.Property(e => e.ProductId)
                .HasMaxLength(40)
                .HasColumnName("ProductID");
            entity.Property(e => e.ResponsibleEmployeeId)
                .HasMaxLength(40)
                .HasColumnName("ResponsibleEmployeeID");
            entity.Property(e => e.SerialId)
                .HasMaxLength(40)
                .HasColumnName("SerialID");
            entity.Property(e => e.StdPacking).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.TaskId).HasColumnName("TaskID");
            entity.Property(e => e.UnitCode).HasMaxLength(40);

            entity.HasOne(d => d.AcPhysicalInventoryPeriod).WithMany(p => p.AcPhysicalInventoryTaskDetails).HasForeignKey(d => d.AcPhysicalInventoryPeriodId);
        });

        modelBuilder.Entity<AcRunningNumberLog>(entity =>
        {
            entity.ToTable("AC_RunningNumberLogs");

            entity.HasIndex(e => new { e.Year, e.Month, e.RunningNumber, e.RunningNumberText }, "IX_AC_RunningNumberLogs_Year_Month_RunningNumber_RunningNumberText").IsUnique();

            entity.Property(e => e.RunningKey).HasMaxLength(15);
            entity.Property(e => e.RunningNumberText).HasMaxLength(25);
        });

        modelBuilder.Entity<CalSeqProductionHeader>(entity =>
        {
            entity.ToTable("CAL_SeqProduction_Header");

            entity.Property(e => e.BomChangeRate).HasColumnType("decimal(16, 2)");
            entity.Property(e => e.CreateBy).HasMaxLength(10);
            entity.Property(e => e.SeqName).HasMaxLength(250);
            entity.Property(e => e.SeqPeriod).HasMaxLength(25);
            entity.Property(e => e.WhLevel1)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasColumnName("WH_Level1");
            entity.Property(e => e.WhLevel1DumpComplete).HasColumnName("WH_Level1_Dump_Complete");
            entity.Property(e => e.WhLevel2)
                .HasMaxLength(50)
                .HasColumnName("WH_Level2");
            entity.Property(e => e.WhLevel2DumpComplete).HasColumnName("WH_Level2_Dump_Complete");
        });

        modelBuilder.Entity<CalSeqProductionOrder>(entity =>
        {
            entity.ToTable("CAL_SeqProduction_Order");

            entity.HasIndex(e => new { e.CalSeqProductionHeaderId, e.DocId }, "IX_CAL_SeqProduction_Order_CAL_SeqProduction_HeaderId_DocID").IsUnique();

            entity.Property(e => e.CalSeqProductionHeaderId).HasColumnName("CAL_SeqProduction_HeaderId");
            entity.Property(e => e.CustomerName).HasMaxLength(25);
            entity.Property(e => e.DocId).HasColumnName("DocID");
            entity.Property(e => e.OrderProductType).HasMaxLength(1);
            entity.Property(e => e.TagLocation).HasMaxLength(50);

            entity.HasOne(d => d.CalSeqProductionHeader).WithMany(p => p.CalSeqProductionOrders).HasForeignKey(d => d.CalSeqProductionHeaderId);
        });

        modelBuilder.Entity<CalSeqProductionStockAdjust>(entity =>
        {
            entity.ToTable("CAL_SeqProduction_StockAdjust");

            entity.HasIndex(e => e.CalSeqProductionHeaderId, "IX_CAL_SeqProduction_StockAdjust_CAL_SeqProduction_HeaderId");

            entity.HasIndex(e => new { e.MaterialId, e.StorageLocation }, "IX_CAL_SeqProduction_StockAdjust_MaterialID_StorageLocation");

            entity.Property(e => e.AdjRemark).HasMaxLength(250);
            entity.Property(e => e.CalSeqProductionHeaderId).HasColumnName("CAL_SeqProduction_HeaderId");
            entity.Property(e => e.DocId).HasColumnName("DocID");
            entity.Property(e => e.MaterialId)
                .HasMaxLength(50)
                .HasColumnName("MaterialID");
            entity.Property(e => e.OnhandStock).HasColumnType("decimal(16, 2)");
            entity.Property(e => e.StorageLocation).HasMaxLength(50);

            entity.HasOne(d => d.CalSeqProductionHeader).WithMany(p => p.CalSeqProductionStockAdjusts).HasForeignKey(d => d.CalSeqProductionHeaderId);
        });

        modelBuilder.Entity<CalSeqProductionStockOnhand>(entity =>
        {
            entity.ToTable("CAL_SeqProduction_StockOnhand");

            entity.HasIndex(e => e.CalSeqProductionHeaderId, "IX_CAL_SeqProduction_StockOnhand_CAL_SeqProduction_HeaderId");

            entity.HasIndex(e => new { e.MaterialId, e.StorageLocation }, "IX_CAL_SeqProduction_StockOnhand_MaterialID_StorageLocation");

            entity.Property(e => e.CalSeqProductionHeaderId).HasColumnName("CAL_SeqProduction_HeaderId");
            entity.Property(e => e.MaterialId)
                .HasMaxLength(50)
                .HasColumnName("MaterialID");
            entity.Property(e => e.OnhandStock).HasColumnType("decimal(16, 2)");
            entity.Property(e => e.StorageLocation).HasMaxLength(50);

            entity.HasOne(d => d.CalSeqProductionHeader).WithMany(p => p.CalSeqProductionStockOnhands).HasForeignKey(d => d.CalSeqProductionHeaderId);
        });

        modelBuilder.Entity<CalSeqProductionSupplyOpen>(entity =>
        {
            entity.ToTable("CAL_SeqProduction_SupplyOpen");

            entity.HasIndex(e => new { e.CalSeqProductionHeaderId, e.DocId, e.InputMaterialId }, "IX_CAL_SeqProduction_SupplyOpen_CAL_SeqProduction_HeaderId_DocID_InputMaterialID").IsUnique();

            entity.Property(e => e.BomChangeCase1).HasColumnName("BomChange_Case1");
            entity.Property(e => e.BomChangeCase2).HasColumnName("BomChange_Case2");
            entity.Property(e => e.BomChangeInputMaterialId)
                .HasMaxLength(50)
                .HasColumnName("BomChangeInputMaterialID");
            entity.Property(e => e.BomChangeStockLevel1Balance)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("BomChange_StockLevel1_Balance");
            entity.Property(e => e.BomChangeStockLevel1Onhand)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("BomChange_StockLevel1_Onhand");
            entity.Property(e => e.BomChangeStockLevel1Remain)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("BomChange_StockLevel1_Remain");
            entity.Property(e => e.BomChangeStockLevel1Use)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("BomChange_StockLevel1_Use");
            entity.Property(e => e.BomChangeStockLevel1UsedBefore)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("BomChange_StockLevel1_UsedBefore");
            entity.Property(e => e.BomChangeStockLevel2Balance)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("BomChange_StockLevel2_Balance");
            entity.Property(e => e.BomChangeStockLevel2Onhand)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("BomChange_StockLevel2_Onhand");
            entity.Property(e => e.BomChangeStockLevel2Remain)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("BomChange_StockLevel2_Remain");
            entity.Property(e => e.BomChangeStockLevel2Use)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("BomChange_StockLevel2_Use");
            entity.Property(e => e.BomChangeStockLevel2UsedBefore)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("BomChange_StockLevel2_UsedBefore");
            entity.Property(e => e.BomRegularCase1).HasColumnName("BomRegular_Case1");
            entity.Property(e => e.BomRegularCase2).HasColumnName("BomRegular_Case2");
            entity.Property(e => e.BomRegularStockLevel1Balance)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("BomRegular_StockLevel1_Balance");
            entity.Property(e => e.BomRegularStockLevel1Onhand)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("BomRegular_StockLevel1_Onhand");
            entity.Property(e => e.BomRegularStockLevel1Remain)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("BomRegular_StockLevel1_Remain");
            entity.Property(e => e.BomRegularStockLevel1Use)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("BomRegular_StockLevel1_Use");
            entity.Property(e => e.BomRegularStockLevel1UsedBefore)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("BomRegular_StockLevel1_UsedBefore");
            entity.Property(e => e.BomRegularStockLevel2Balance)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("BomRegular_StockLevel2_Balance");
            entity.Property(e => e.BomRegularStockLevel2Onhand)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("BomRegular_StockLevel2_Onhand");
            entity.Property(e => e.BomRegularStockLevel2Remain)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("BomRegular_StockLevel2_Remain");
            entity.Property(e => e.BomRegularStockLevel2Use)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("BomRegular_StockLevel2_Use");
            entity.Property(e => e.BomRegularStockLevel2UsedBefore)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("BomRegular_StockLevel2_UsedBefore");
            entity.Property(e => e.CalSeqProductionHeaderId).HasColumnName("CAL_SeqProduction_HeaderId");
            entity.Property(e => e.DocId).HasColumnName("DocID");
            entity.Property(e => e.InputMaterialId)
                .HasMaxLength(50)
                .HasColumnName("InputMaterialID");
            entity.Property(e => e.NotEnough).HasColumnType("decimal(16, 2)");
            entity.Property(e => e.Open).HasColumnType("decimal(16, 2)");

            entity.HasOne(d => d.CalSeqProductionHeader).WithMany(p => p.CalSeqProductionSupplyOpens).HasForeignKey(d => d.CalSeqProductionHeaderId);
        });

        modelBuilder.Entity<DatacenterLogin>(entity =>
        {
            entity.ToTable("DATACENTER_Logins");

            entity.HasIndex(e => e.Username, "IX_DATACENTER_Logins_Username").IsUnique();

            entity.Property(e => e.EmployeeId)
                .HasMaxLength(25)
                .HasColumnName("EmployeeID");
            entity.Property(e => e.Username).HasMaxLength(25);
        });

        modelBuilder.Entity<DatacenterPageMaster>(entity =>
        {
            entity.ToTable("DATACENTER_PageMasters");

            entity.Property(e => e.Id)
                .HasMaxLength(25)
                .HasColumnName("ID");
            entity.Property(e => e.CreateBy).HasMaxLength(25);
            entity.Property(e => e.MenuName).HasMaxLength(250);
            entity.Property(e => e.PageDescription).HasMaxLength(500);
            entity.Property(e => e.PageName).HasMaxLength(250);
        });

        modelBuilder.Entity<DatacenterPageRole>(entity =>
        {
            entity.ToTable("DATACENTER_PageRoles");

            entity.HasIndex(e => new { e.DatacenterLoginId, e.DatacenterPageMasterId }, "IX_DATACENTER_PageRoles_DATACENTER_LoginId_DATACENTER_PageMasterId").IsUnique();

            entity.HasIndex(e => e.DatacenterPageMasterId, "IX_DATACENTER_PageRoles_DATACENTER_PageMasterId");

            entity.Property(e => e.CreateBy).HasMaxLength(25);
            entity.Property(e => e.DatacenterLoginId).HasColumnName("DATACENTER_LoginId");
            entity.Property(e => e.DatacenterPageMasterId)
                .HasMaxLength(25)
                .HasColumnName("DATACENTER_PageMasterId");

            entity.HasOne(d => d.DatacenterLogin).WithMany(p => p.DatacenterPageRoles).HasForeignKey(d => d.DatacenterLoginId);

            entity.HasOne(d => d.DatacenterPageMaster).WithMany(p => p.DatacenterPageRoles).HasForeignKey(d => d.DatacenterPageMasterId);
        });

        modelBuilder.Entity<DumpdataProductionProposalModel>(entity =>
        {
            entity.ToTable("DUMPDATA_ProductionProposal_Models");

            entity.Property(e => e.AxSo)
                .HasMaxLength(25)
                .HasColumnName("AX_SO");
            entity.Property(e => e.AxWo)
                .HasMaxLength(25)
                .HasColumnName("AX_WO");
            entity.Property(e => e.PlanningQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProductId).HasMaxLength(50);
            entity.Property(e => e.RpmVersion)
                .HasMaxLength(40)
                .HasColumnName("RPM_Version");
        });

        modelBuilder.Entity<DumpdataSapAccount>(entity =>
        {
            entity.HasKey(e => e.AccountId);

            entity.ToTable("DUMPDATA_SAP_Accounts");

            entity.Property(e => e.AccountId).HasMaxLength(40);
            entity.Property(e => e.AccountName).HasMaxLength(80);
            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.Address2).HasMaxLength(250);
            entity.Property(e => e.BranchId)
                .HasMaxLength(25)
                .HasColumnName("BranchID");
            entity.Property(e => e.BranchName).HasMaxLength(25);
            entity.Property(e => e.ShortName).HasMaxLength(40);
            entity.Property(e => e.TaxNumber).HasMaxLength(25);
        });

        modelBuilder.Entity<DumpdataSapCostEstimate>(entity =>
        {
            entity.ToTable("DUMPDATA_SAP_CostEstimates");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CostTypeId)
                .HasMaxLength(40)
                .HasColumnName("CostTypeID");
            entity.Property(e => e.CostTypeName).HasMaxLength(80);
            entity.Property(e => e.DumpDate).HasColumnName("DUMP_Date");
            entity.Property(e => e.MaterialCost).HasColumnType("decimal(12, 6)");
            entity.Property(e => e.MaterialCostCurrency).HasMaxLength(40);
            entity.Property(e => e.MaterialId)
                .HasMaxLength(40)
                .HasColumnName("MaterialID");
            entity.Property(e => e.MaterialName).HasMaxLength(80);
            entity.Property(e => e.OriginalGlid)
                .HasMaxLength(40)
                .HasColumnName("OriginalGLID");
            entity.Property(e => e.OriginalGlname)
                .HasMaxLength(80)
                .HasColumnName("OriginalGLName");
            entity.Property(e => e.OverHeadCost).HasColumnType("decimal(12, 6)");
            entity.Property(e => e.OverHeadCostCurrency).HasMaxLength(40);
            entity.Property(e => e.ProducId)
                .HasMaxLength(40)
                .HasColumnName("ProducID");
            entity.Property(e => e.ProductCatId)
                .HasMaxLength(40)
                .HasColumnName("ProductCatID");
            entity.Property(e => e.ProductCatName).HasMaxLength(80);
            entity.Property(e => e.ProductName).HasMaxLength(80);
            entity.Property(e => e.ServiceCost).HasColumnType("decimal(12, 6)");
            entity.Property(e => e.ServiceCostCurrency).HasMaxLength(40);
            entity.Property(e => e.TotalCost).HasColumnType("decimal(12, 6)");
            entity.Property(e => e.TotalCostCurrency).HasMaxLength(40);
            entity.Property(e => e.ValueQty).HasMaxLength(40);
        });

        modelBuilder.Entity<DumpdataSapMaterialData>(entity =>
        {
            entity.HasKey(e => e.ProductId);

            entity.ToTable("DUMPDATA_SAP_MaterialDatas");

            entity.Property(e => e.ProductId).HasMaxLength(40);
            entity.Property(e => e.AxPartNo).HasMaxLength(40);
            entity.Property(e => e.MaximumLotSizeQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MinimumLotSizeQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PlannedDeliveryDuration).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProductCatId).HasMaxLength(80);
            entity.Property(e => e.ProductCust).HasMaxLength(10);
            entity.Property(e => e.ProductDetail).HasMaxLength(80);
            entity.Property(e => e.ProductName).HasMaxLength(80);
            entity.Property(e => e.ProductPacking).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProductWeight).HasColumnType("decimal(12, 6)");
            entity.Property(e => e.RmMaximumLotSizeQuantity)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("RM_MaximumLotSizeQuantity");
            entity.Property(e => e.RmMinimumLotSizeQuantity)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("RM_MinimumLotSizeQuantity");
            entity.Property(e => e.RmPlannedDeliveryDuration)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("RM_PlannedDeliveryDuration");
            entity.Property(e => e.RmProductPacking)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("RM_ProductPacking");
            entity.Property(e => e.UnitCode).HasMaxLength(40);
        });

        modelBuilder.Entity<DumpdataSapNotificationNotReleased>(entity =>
        {
            entity.ToTable("DUMPDATA_SAP_Notification_NotReleaseds");

            entity.Property(e => e.DeliveredQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DocId).HasMaxLength(40);
            entity.Property(e => e.ItemId).HasMaxLength(80);
            entity.Property(e => e.NetPrice).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.NotificationId).HasMaxLength(80);
            entity.Property(e => e.NotificationLine).HasMaxLength(15);
            entity.Property(e => e.PurchaseOrderId).HasMaxLength(80);
            entity.Property(e => e.SupplierId)
                .HasMaxLength(40)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<DumpdataSapProductData>(entity =>
        {
            entity.HasKey(e => e.ProductId);

            entity.ToTable("DUMPDATA_SAP_ProductDatas");

            entity.Property(e => e.ProductId).HasMaxLength(40);
            entity.Property(e => e.AxPartNo).HasMaxLength(40);
            entity.Property(e => e.CartonSize).HasMaxLength(80);
            entity.Property(e => e.GroupOs)
                .HasMaxLength(15)
                .HasColumnName("GroupOS");
            entity.Property(e => e.Line).HasMaxLength(120);
            entity.Property(e => e.PackingWeight).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProductCatId).HasMaxLength(80);
            entity.Property(e => e.ProductCust).HasMaxLength(10);
            entity.Property(e => e.ProductDetail).HasMaxLength(80);
            entity.Property(e => e.ProductName).HasMaxLength(80);
            entity.Property(e => e.ProductPacking).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProductWeight).HasColumnType("decimal(12, 6)");
            entity.Property(e => e.UnitCode).HasMaxLength(40);
        });

        modelBuilder.Entity<DumpdataSapProductDataO>(entity =>
        {
            entity.HasKey(e => e.ProductId);

            entity.ToTable("DUMPDATA_SAP_ProductData_OS");

            entity.Property(e => e.ProductId).HasMaxLength(40);
            entity.Property(e => e.AxPartNo).HasMaxLength(40);
            entity.Property(e => e.ProductCatId).HasMaxLength(80);
            entity.Property(e => e.ProductCust).HasMaxLength(10);
            entity.Property(e => e.ProductDetail).HasMaxLength(80);
            entity.Property(e => e.ProductName).HasMaxLength(80);
            entity.Property(e => e.ProductWeight).HasColumnType("decimal(12, 6)");
            entity.Property(e => e.UnitCode).HasMaxLength(40);
        });

        modelBuilder.Entity<DumpdataSapProductionConfirmFgToWh06>(entity =>
        {
            entity.HasKey(e => e.ConfId);

            entity.ToTable("DUMPDATA_SAP_ProductionConfirmFg_To_WH06s");

            entity.Property(e => e.ConfId)
                .ValueGeneratedNever()
                .HasColumnName("ConfID");
            entity.Property(e => e.AxOrderNo).HasMaxLength(40);
            entity.Property(e => e.ConfTypeId).HasColumnName("ConfTypeID");
            entity.Property(e => e.ConfTypeText).HasMaxLength(80);
            entity.Property(e => e.ConfirmedQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ConfirmedScrapQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedOn).HasMaxLength(40);
            entity.Property(e => e.DecreasingQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EffectiveQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.IdentifiedStockId)
                .HasMaxLength(40)
                .HasColumnName("IdentifiedStockID");
            entity.Property(e => e.IncreasingQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.LogisticsAreaId)
                .HasMaxLength(40)
                .HasColumnName("LogisticsAreaID");
            entity.Property(e => e.ProductCategoryId)
                .HasMaxLength(40)
                .HasColumnName("ProductCategoryID");
            entity.Property(e => e.ProductCategoryText).HasMaxLength(80);
            entity.Property(e => e.ProductId)
                .HasMaxLength(40)
                .HasColumnName("ProductID");
            entity.Property(e => e.ProductText).HasMaxLength(80);
            entity.Property(e => e.ReversalStatusId).HasColumnName("ReversalStatusID");
            entity.Property(e => e.ReversalStatusText).HasMaxLength(80);
            entity.Property(e => e.ReversedConfirmationId).HasColumnName("ReversedConfirmationID");
            entity.Property(e => e.RouteCardId)
                .HasMaxLength(25)
                .HasColumnName("RouteCardID");
            entity.Property(e => e.SapProductionOrder).HasMaxLength(40);
            entity.Property(e => e.TaskId).HasColumnName("TaskID");
        });

        modelBuilder.Entity<DumpdataSapProductionLogOutsourcePo>(entity =>
        {
            entity.ToTable("DUMPDATA_SAP_ProductionLogOutsourcePOs");

            entity.HasIndex(e => e.ExtProductionOrder, "IX_DUMPDATA_SAP_ProductionLogOutsourcePOs_Ext_ProductionOrder");

            entity.HasIndex(e => e.ProductionOrderId, "IX_DUMPDATA_SAP_ProductionLogOutsourcePOs_ProductionOrderID");

            entity.HasIndex(e => new { e.PurchaseOrderId, e.PurchaseOrderLine }, "IX_DUMPDATA_SAP_ProductionLogOutsourcePOs_PurchaseOrderId_PurchaseOrderLine").IsUnique();

            entity.Property(e => e.AccountId).HasMaxLength(40);
            entity.Property(e => e.ExtProductionOrder)
                .HasMaxLength(40)
                .HasColumnName("Ext_ProductionOrder");
            entity.Property(e => e.OderQty).HasColumnType("decimal(16, 2)");
            entity.Property(e => e.ProductionOrderId).HasColumnName("ProductionOrderID");
            entity.Property(e => e.PurchaseOrderId).HasMaxLength(40);
            entity.Property(e => e.RecieveBeforeMonth11)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("RecieveBefore_Month11");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(14, 4)");
        });

        modelBuilder.Entity<DumpdataSapProductionOrderHeader>(entity =>
        {
            entity.HasKey(e => e.ProductionOrderId);

            entity.ToTable("DUMPDATA_SAP_ProductionOrderHeaders");

            entity.HasIndex(e => e.ChangedOn, "IX_DUMPDATA_SAP_ProductionOrderHeaders_ChangedOn");

            entity.HasIndex(e => e.DumpDateTime, "IX_DUMPDATA_SAP_ProductionOrderHeaders_DumpDateTime");

            entity.HasIndex(e => e.MainOrder, "IX_DUMPDATA_SAP_ProductionOrderHeaders_MainOrder");

            entity.HasIndex(e => new { e.ProductionOrderId, e.ProductionLotId }, "IX_DUMPDATA_SAP_ProductionOrderHeaders_ProductionOrderID_ProductionLotID").IsUnique();

            entity.HasIndex(e => new { e.Wo, e.ProductSpecificationId }, "IX_DUMPDATA_SAP_ProductionOrderHeaders_WO_ProductSpecificationID");

            entity.Property(e => e.ProductionOrderId)
                .ValueGeneratedNever()
                .HasColumnName("ProductionOrderID");
            entity.Property(e => e.AsConsumtionMatStatus).HasColumnName("AS_ConsumtionMatStatus");
            entity.Property(e => e.FullfillQty).HasColumnType("decimal(16, 2)");
            entity.Property(e => e.OpenQty).HasColumnType("decimal(16, 2)");
            entity.Property(e => e.PlanedQty).HasColumnType("decimal(16, 2)");
            entity.Property(e => e.ProductCategoryId)
                .HasMaxLength(40)
                .HasColumnName("ProductCategoryID");
            entity.Property(e => e.ProductId)
                .HasMaxLength(40)
                .HasColumnName("ProductID");
            entity.Property(e => e.ProductSpecificationId)
                .HasMaxLength(40)
                .HasColumnName("ProductSpecificationID");
            entity.Property(e => e.ProductText).HasMaxLength(80);
            entity.Property(e => e.ProductionLotId).HasColumnName("ProductionLotID");
            entity.Property(e => e.ProductionOrderIdSm).HasColumnName("ProductionOrderID_SM");
            entity.Property(e => e.ProductionOrderStatusId).HasColumnName("ProductionOrderStatusID");
            entity.Property(e => e.ProductionOrderStatusText).HasMaxLength(40);
            entity.Property(e => e.ProductionRequestId).HasColumnName("ProductionRequestID");
            entity.Property(e => e.ReleasedExecutionModelId)
                .HasMaxLength(40)
                .HasColumnName("ReleasedExecutionModelID");
            entity.Property(e => e.ReleasedExecutionModelVersionId)
                .HasMaxLength(15)
                .HasColumnName("ReleasedExecutionModelVersionID");
            entity.Property(e => e.ScrapFactor).HasColumnType("decimal(16, 2)");
            entity.Property(e => e.SmConsumtionMatStatus).HasColumnName("SM_ConsumtionMatStatus");
            entity.Property(e => e.SmFullfill)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("SM_Fullfill");
            entity.Property(e => e.So)
                .HasMaxLength(150)
                .HasColumnName("SO");
            entity.Property(e => e.StockWh06Common)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("Stock_WH06_Common");
            entity.Property(e => e.StockWh06Customer)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("Stock_WH06_Customer");
            entity.Property(e => e.Wo)
                .HasMaxLength(80)
                .HasColumnName("WO");
            entity.Property(e => e._5000ConfirmQty)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("_5000_ConfirmQty");
            entity.Property(e => e._5000StatusFinished).HasColumnName("_5000_StatusFinished");
            entity.Property(e => e._5500ConfirmQty)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("_5500_ConfirmQty");
            entity.Property(e => e._5500StatusFinished).HasColumnName("_5500_StatusFinished");
            entity.Property(e => e._7000ConfirmQty)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("_7000_ConfirmQty");
            entity.Property(e => e._7000StatusFinished).HasColumnName("_7000_StatusFinished");
            entity.Property(e => e._7100ConfirmQty)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("_7100_ConfirmQty");
            entity.Property(e => e._7100StatusFinished).HasColumnName("_7100_StatusFinished");
            entity.Property(e => e._7200ConfirmQty)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("_7200_ConfirmQty");
            entity.Property(e => e._7200StatusFinished).HasColumnName("_7200_StatusFinished");
            entity.Property(e => e._8000ConfirmQty)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("_8000_ConfirmQty");
            entity.Property(e => e._8000StatusFinished).HasColumnName("_8000_StatusFinished");
            entity.Property(e => e._8900ConfirmQty)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("_8900_ConfirmQty");
            entity.Property(e => e._8900StatusFinished).HasColumnName("_8900_StatusFinished");
            entity.Property(e => e._9000ConfirmQty)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("_9000_ConfirmQty");
            entity.Property(e => e._9000StatusFinished).HasColumnName("_9000_StatusFinished");
        });

        modelBuilder.Entity<DumpdataSapProductionResourceReportingPoint>(entity =>
        {
            entity.ToTable("DUMPDATA_SAP_ProductionResourceReportingPoints");

            entity.HasIndex(e => e.DumpDateTime, "IX_DUMPDATA_SAP_ProductionResourceReportingPoints_DumpDateTime");

            entity.HasIndex(e => new { e.ProductionOrderId, e.ProductionLotId }, "IX_DUMPDATA_SAP_ProductionResourceReportingPoints_ProductionOrderID_ProductionLotID");

            entity.HasIndex(e => new { e.Wo, e.ProductSpecificationId }, "IX_DUMPDATA_SAP_ProductionResourceReportingPoints_WO_ProductSpecificationID");

            entity.Property(e => e.ActualProcessingTime).HasColumnType("decimal(16, 2)");
            entity.Property(e => e.NumberOfResources).HasColumnType("decimal(16, 2)");
            entity.Property(e => e.OpenQuantity).HasColumnType("decimal(16, 2)");
            entity.Property(e => e.OperationId)
                .HasMaxLength(40)
                .HasColumnName("OperationID");
            entity.Property(e => e.PlannedProcessingTime).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PlannedQuantity).HasColumnType("decimal(16, 2)");
            entity.Property(e => e.ProductSpecificationId)
                .HasMaxLength(40)
                .HasColumnName("ProductSpecificationID");
            entity.Property(e => e.ProductionLotId).HasColumnName("ProductionLotID");
            entity.Property(e => e.ProductionOrderId).HasColumnName("ProductionOrderID");
            entity.Property(e => e.ReportingPointId)
                .HasMaxLength(40)
                .HasColumnName("ReportingPointID");
            entity.Property(e => e.ResourceId)
                .HasMaxLength(40)
                .HasColumnName("ResourceID");
            entity.Property(e => e.TaskId).HasColumnName("TaskID");
            entity.Property(e => e.TotalConfirmedScrap).HasColumnType("decimal(16, 2)");
            entity.Property(e => e.TotalConfirmedYield).HasColumnType("decimal(16, 2)");
            entity.Property(e => e.Wo)
                .HasMaxLength(80)
                .HasColumnName("WO");
        });

        modelBuilder.Entity<DumpdataSapProductionTaskMaterialConfirm>(entity =>
        {
            entity.ToTable("DUMPDATA_SAP_ProductionTaskMaterialConfirms");

            entity.HasIndex(e => e.DumpDateTime, "IX_DUMPDATA_SAP_ProductionTaskMaterialConfirms_DumpDateTime");

            entity.HasIndex(e => new { e.ProductionOrderId, e.ProductionLotId }, "IX_DUMPDATA_SAP_ProductionTaskMaterialConfirms_ProductionOrderID_ProductionLotID");

            entity.HasIndex(e => new { e.Wo, e.ProductSpecificationId }, "IX_DUMPDATA_SAP_ProductionTaskMaterialConfirms_WO_ProductSpecificationID");

            entity.Property(e => e.IdentifiedStockId)
                .HasMaxLength(40)
                .HasColumnName("IdentifiedStockID");
            entity.Property(e => e.InputProductId)
                .HasMaxLength(40)
                .HasColumnName("InputProductID");
            entity.Property(e => e.InputProductText).HasMaxLength(80);
            entity.Property(e => e.OpenQuantity).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.OpenQuantityUom).HasMaxLength(40);
            entity.Property(e => e.OperationId)
                .HasMaxLength(40)
                .HasColumnName("OperationID");
            entity.Property(e => e.OperationTypeText).HasMaxLength(40);
            entity.Property(e => e.PlannedQuantity).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.PlannedQuantityUom).HasMaxLength(40);
            entity.Property(e => e.ProductSpecificationId)
                .HasMaxLength(40)
                .HasColumnName("ProductSpecificationID");
            entity.Property(e => e.ProductionLotId).HasColumnName("ProductionLotID");
            entity.Property(e => e.ProductionOrderId).HasColumnName("ProductionOrderID");
            entity.Property(e => e.ResourceId)
                .HasMaxLength(40)
                .HasColumnName("ResourceID");
            entity.Property(e => e.ResourceText).HasMaxLength(80);
            entity.Property(e => e.StatusId).HasColumnName("StatusID");
            entity.Property(e => e.StatusText).HasMaxLength(40);
            entity.Property(e => e.TaskId).HasColumnName("TaskID");
            entity.Property(e => e.TotalConfirmedQuantity).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.TotalConfirmedQuantityUom).HasMaxLength(40);
            entity.Property(e => e.Wo)
                .HasMaxLength(80)
                .HasColumnName("WO");
        });

        modelBuilder.Entity<DumpdataSapPurchaseOrderLineStatusNotFinishRemainRm>(entity =>
        {
            entity.ToTable("DUMPDATA_SAP_PurchaseOrderLineStatusNotFinishRemain_RMs");

            entity.Property(e => e.CategoryName).HasMaxLength(80);
            entity.Property(e => e.OrderDelivered).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.OrderPlan).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.OrderRemain).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProductId)
                .HasMaxLength(40)
                .HasColumnName("ProductID");
            entity.Property(e => e.ProductName).HasMaxLength(80);
            entity.Property(e => e.PurchaseOrderId)
                .HasMaxLength(40)
                .HasColumnName("PurchaseOrderID");
            entity.Property(e => e.SupplierId)
                .HasMaxLength(40)
                .HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(150);
            entity.Property(e => e.Unit).HasMaxLength(40);
        });

        modelBuilder.Entity<DumpdataSapPurchaseOrderMonitoring>(entity =>
        {
            entity.ToTable("DUMPDATA_SAP_PurchaseOrderMonitorings");

            entity.Property(e => e.AccountId).HasMaxLength(40);
            entity.Property(e => e.AccountName).HasMaxLength(80);
            entity.Property(e => e.DeliveredQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ExtPo)
                .HasMaxLength(40)
                .HasColumnName("Ext_PO");
            entity.Property(e => e.ExtProductionOrder)
                .HasMaxLength(40)
                .HasColumnName("Ext_ProductionOrder");
            entity.Property(e => e.ExtSo)
                .HasMaxLength(40)
                .HasColumnName("Ext_SO");
            entity.Property(e => e.ItemDescription).HasMaxLength(80);
            entity.Property(e => e.ItemId).HasMaxLength(80);
            entity.Property(e => e.OderQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.OpenQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PurchaseOrderId).HasMaxLength(40);
            entity.Property(e => e.StatusName).HasMaxLength(80);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(14, 4)");
        });

        modelBuilder.Entity<DumpdataSapTmpInboundForCal>(entity =>
        {
            entity.ToTable("DUMPDATA_SAP_TmpInboundForCals");

            entity.Property(e => e.DeliveredQty).HasColumnType("decimal(12, 6)");
            entity.Property(e => e.InboundDeliveryId)
                .HasMaxLength(40)
                .HasColumnName("InboundDeliveryID");
            entity.Property(e => e.PurchaseOrderId)
                .HasMaxLength(40)
                .HasColumnName("PurchaseOrderID");
        });

        modelBuilder.Entity<DumpdataSapTmpTaskOrder>(entity =>
        {
            entity.ToTable("DUMPDATA_SAP_TmpTaskOrders");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ConfirmQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.InputProductId)
                .HasMaxLength(40)
                .HasColumnName("InputProductID");
            entity.Property(e => e.InputProductText).HasMaxLength(80);
            entity.Property(e => e.OpenQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.OperationType).HasMaxLength(40);
            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.OrderStatus).HasMaxLength(40);
            entity.Property(e => e.OutputProductId)
                .HasMaxLength(40)
                .HasColumnName("OutputProductID");
            entity.Property(e => e.OutputProductText).HasMaxLength(80);
            entity.Property(e => e.PlaneQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ResourceId)
                .HasMaxLength(40)
                .HasColumnName("ResourceID");
            entity.Property(e => e.ResourceText).HasMaxLength(80);
            entity.Property(e => e.TaskId).HasColumnName("TaskID");
            entity.Property(e => e.TaskStatus).HasMaxLength(40);
        });

        modelBuilder.Entity<ExtDoorScannerLockLocation>(entity =>
        {
            entity.ToTable("EXT_DoorScannerLock_Locations");

            entity.Property(e => e.LocationName).HasMaxLength(150);
        });

        modelBuilder.Entity<ExtDoorScannerLockSummarize>(entity =>
        {
            entity.ToTable("EXT_DoorScannerLock_Summarize");

            entity.HasIndex(e => e.ExtDoorScannerLockLocationId, "IX_EXT_DoorScannerLock_Summarize_EXT_DoorScannerLock_LocationId");

            entity.Property(e => e.EmpId).HasMaxLength(15);
            entity.Property(e => e.ExtDoorScannerLockLocationId).HasColumnName("EXT_DoorScannerLock_LocationId");

            entity.HasOne(d => d.ExtDoorScannerLockLocation).WithMany(p => p.ExtDoorScannerLockSummarizes).HasForeignKey(d => d.ExtDoorScannerLockLocationId);
        });

        modelBuilder.Entity<ExtDoorScannerLockUseLog>(entity =>
        {
            entity.ToTable("EXT_DoorScannerLock_UseLogs");

            entity.HasIndex(e => e.ExtDoorScannerLockLocationId, "IX_EXT_DoorScannerLock_UseLogs_EXT_DoorScannerLock_LocationId");

            entity.HasIndex(e => e.KeyUnique, "IX_EXT_DoorScannerLock_UseLogs_KeyUnique").IsUnique();

            entity.Property(e => e.EmpId).HasMaxLength(15);
            entity.Property(e => e.ExtDoorScannerLockLocationId).HasColumnName("EXT_DoorScannerLock_LocationId");
            entity.Property(e => e.Iomd)
                .HasMaxLength(10)
                .HasColumnName("IOMD");

            entity.HasOne(d => d.ExtDoorScannerLockLocation).WithMany(p => p.ExtDoorScannerLockUseLogs).HasForeignKey(d => d.ExtDoorScannerLockLocationId);
        });

        modelBuilder.Entity<ExtSapMakerMaster>(entity =>
        {
            entity.ToTable("EXT_SapMakerMasters");

            entity.HasIndex(e => e.MakerId, "IX_EXT_SapMakerMasters_MakerId")
                .IsUnique()
                .HasFilter("([MakerId] IS NOT NULL)");

            entity.Property(e => e.MakerForUse).HasMaxLength(15);
            entity.Property(e => e.MakerId).HasMaxLength(15);
            entity.Property(e => e.MakerName).HasMaxLength(25);
        });

        modelBuilder.Entity<GetShopFloorError>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Get_ShopFloorError");

            entity.Property(e => e.ActivityId).HasColumnName("ActivityID");
            entity.Property(e => e.AllocatedQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ConfirmedQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.IdentifiedStockId).HasColumnName("IdentifiedStockID");
            entity.Property(e => e.IssueQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.LineItemGroupId).HasColumnName("LineItemGroupID");
            entity.Property(e => e.LogisticsAreaId).HasColumnName("LogisticsAreaID");
            entity.Property(e => e.OperationId).HasColumnName("OperationID");
            entity.Property(e => e.PlannedQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PostedQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProductId).HasColumnName("ProductID");
            entity.Property(e => e.ProductionOrderId).HasColumnName("ProductionOrderID");
            entity.Property(e => e.ProductionOrderSupplyTransId).HasColumnName("ProductionOrderSupplyTransID");
            entity.Property(e => e.ProductionTaskId).HasColumnName("ProductionTaskID");
            entity.Property(e => e.ReplaceActivityId).HasColumnName("ReplaceActivityID");
            entity.Property(e => e.ReplaceOperationId).HasColumnName("ReplaceOperationID");
            entity.Property(e => e.ReplaceProductId).HasColumnName("ReplaceProductID");
            entity.Property(e => e.UserWorkingTransactionId).HasColumnName("UserWorkingTransactionID");
        });

        modelBuilder.Entity<OsProductRelateLine>(entity =>
        {
            entity.ToTable("OS_ProductRelateLines");

            entity.HasIndex(e => new { e.ProductId, e.ShortName, e.SendToLine }, "IX_OS_ProductRelateLines_ProductId_ShortName_SendToLine").IsUnique();

            entity.Property(e => e.ProductId).HasMaxLength(40);
            entity.Property(e => e.SendToLine).HasMaxLength(40);
            entity.Property(e => e.ShortName).HasMaxLength(40);
        });

        modelBuilder.Entity<OsReceiveLocation>(entity =>
        {
            entity.ToTable("OS_ReceiveLocations");

            entity.HasIndex(e => new { e.Zone, e.Location }, "IX_OS_ReceiveLocations_Zone_Location").IsUnique();

            entity.Property(e => e.Location).HasMaxLength(25);
            entity.Property(e => e.Zone).HasMaxLength(25);
        });

        modelBuilder.Entity<OsRecieveDocHeader>(entity =>
        {
            entity.ToTable("OS_Recieve_DocHeaders");

            entity.HasIndex(e => e.ShortName, "IX_OS_Recieve_DocHeaders_ShortName");

            entity.Property(e => e.DeliveredBy).HasMaxLength(10);
            entity.Property(e => e.Remark).HasMaxLength(80);
            entity.Property(e => e.ShortName).HasMaxLength(40);
        });

        modelBuilder.Entity<OsRecieveDocLine>(entity =>
        {
            entity.ToTable("OS_Recieve_DocLines");

            entity.HasIndex(e => e.DocId, "IX_OS_Recieve_DocLines_DocId").IsUnique();

            entity.HasIndex(e => e.DocLineStatus, "IX_OS_Recieve_DocLines_DocLineStatus");

            entity.HasIndex(e => e.OsRecieveDocHeaderId, "IX_OS_Recieve_DocLines_OS_Recieve_DocHeaderId");

            entity.HasIndex(e => new { e.PurchaseOrderId, e.PurchaseOrderLine }, "IX_OS_Recieve_DocLines_PurchaseOrderId_PurchaseOrderLine");

            entity.HasIndex(e => new { e.Year, e.Month, e.RunningNumber }, "IX_OS_Recieve_DocLines_Year_Month_RunningNumber");

            entity.Property(e => e.AccountId)
                .HasMaxLength(40)
                .HasDefaultValue("");
            entity.Property(e => e.ConfirmQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DeliveredQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ExtProductionOrder)
                .HasMaxLength(40)
                .HasColumnName("Ext_ProductionOrder");
            entity.Property(e => e.ExtPurchaseOrder)
                .HasMaxLength(40)
                .HasColumnName("Ext_PurchaseOrder");
            entity.Property(e => e.ItemDescription).HasMaxLength(80);
            entity.Property(e => e.ItemForCustomer).HasMaxLength(15);
            entity.Property(e => e.ItemId).HasMaxLength(80);
            entity.Property(e => e.OsRecieveDocHeaderId).HasColumnName("OS_Recieve_DocHeaderId");
            entity.Property(e => e.PurchaseOrderId).HasMaxLength(40);
            entity.Property(e => e.WeighedQty).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.OsRecieveDocHeader).WithMany(p => p.OsRecieveDocLines).HasForeignKey(d => d.OsRecieveDocHeaderId);
        });

        modelBuilder.Entity<OsRecieveDocLineDocStatusChange>(entity =>
        {
            entity.ToTable("OS_Recieve_DocLine_DocStatusChanges");

            entity.HasIndex(e => e.OsRecieveDocLineId, "IX_OS_Recieve_DocLine_DocStatusChanges_OS_Recieve_DocLineId");

            entity.Property(e => e.ChangeBy).HasMaxLength(10);
            entity.Property(e => e.OsRecieveDocLineId).HasColumnName("OS_Recieve_DocLineId");

            entity.HasOne(d => d.OsRecieveDocLine).WithMany(p => p.OsRecieveDocLineDocStatusChanges).HasForeignKey(d => d.OsRecieveDocLineId);
        });

        modelBuilder.Entity<OsRecieveDocLineWeigh>(entity =>
        {
            entity.ToTable("OS_Recieve_DocLineWeighs");

            entity.HasIndex(e => e.OsRecieveDocLineId, "IX_OS_Recieve_DocLineWeighs_OS_Recieve_DocLineId");

            entity.Property(e => e.GrossWeigh).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.NetWeigh).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.OsRecieveDocLineId).HasColumnName("OS_Recieve_DocLineId");
            entity.Property(e => e.Qty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TareWeigh).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.UnitWeigh).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.WeighedBy).HasMaxLength(10);

            entity.HasOne(d => d.OsRecieveDocLine).WithMany(p => p.OsRecieveDocLineWeighs).HasForeignKey(d => d.OsRecieveDocLineId);
        });

        modelBuilder.Entity<OsRecieveDocLineWeighGroupPrint>(entity =>
        {
            entity.ToTable("OS_Recieve_DocLineWeigh_GroupPrints");

            entity.HasIndex(e => e.GroupPrintId, "IX_OS_Recieve_DocLineWeigh_GroupPrints_GroupPrintId");

            entity.HasIndex(e => e.IssueDate, "IX_OS_Recieve_DocLineWeigh_GroupPrints_IssueDate");

            entity.HasIndex(e => e.OsRecieveDocLineId, "IX_OS_Recieve_DocLineWeigh_GroupPrints_OS_Recieve_DocLineId");

            entity.HasIndex(e => e.ReceiveDate, "IX_OS_Recieve_DocLineWeigh_GroupPrints_ReceiveDate");

            entity.HasIndex(e => new { e.Zone, e.Location }, "IX_OS_Recieve_DocLineWeigh_GroupPrints_Zone_Location");

            entity.Property(e => e.CreateBy).HasMaxLength(10);
            entity.Property(e => e.IssueBy).HasMaxLength(10);
            entity.Property(e => e.Location)
                .HasMaxLength(25)
                .HasDefaultValue("");
            entity.Property(e => e.LotQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.OsRecieveDocLineId).HasColumnName("OS_Recieve_DocLineId");
            entity.Property(e => e.PackingQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PageQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ReceiveBy).HasMaxLength(10);
            entity.Property(e => e.SumLastPage).HasMaxLength(25);
            entity.Property(e => e.Zone)
                .HasMaxLength(25)
                .HasDefaultValue("");

            entity.HasOne(d => d.OsRecieveDocLine).WithMany(p => p.OsRecieveDocLineWeighGroupPrints).HasForeignKey(d => d.OsRecieveDocLineId);
        });

        modelBuilder.Entity<OsRecieveProcessControlHeader>(entity =>
        {
            entity.ToTable("OS_Recieve_ProcessControl_Header", tb => tb.HasTrigger("tg_PostToSAP"));

            entity.HasIndex(e => e.DocId, "IX_OS_Recieve_ProcessControl_Header_DocId").IsUnique();

            entity.Property(e => e.AccountId)
                .HasMaxLength(40)
                .HasDefaultValue("");
            entity.Property(e => e.CreateBy).HasMaxLength(10);
            entity.Property(e => e.DocId).HasMaxLength(25);
            entity.Property(e => e.ErrorMsg).HasMaxLength(1000);
            entity.Property(e => e.Remark).HasMaxLength(100);
            entity.Property(e => e.ShortName)
                .HasMaxLength(40)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<OsRecieveProcessControlHeaderDocStatusChange>(entity =>
        {
            entity.ToTable("OS_Recieve_ProcessControl_Header_DocStatusChange");

            entity.HasIndex(e => e.OsRecieveProcessControlHeaderId, "IX_OS_Recieve_ProcessControl_Header_DocStatusChange_OS_Recieve_ProcessControl_HeaderId");

            entity.Property(e => e.OsRecieveProcessControlHeaderId).HasColumnName("OS_Recieve_ProcessControl_HeaderId");
            entity.Property(e => e.ProcessBy).HasMaxLength(10);

            entity.HasOne(d => d.OsRecieveProcessControlHeader).WithMany(p => p.OsRecieveProcessControlHeaderDocStatusChanges).HasForeignKey(d => d.OsRecieveProcessControlHeaderId);
        });

        modelBuilder.Entity<OsRecieveProcessControlLine>(entity =>
        {
            entity.ToTable("OS_Recieve_ProcessControl_Line");

            entity.HasIndex(e => e.OsRecieveDocLineId, "IX_OS_Recieve_ProcessControl_Line_OS_Recieve_DocLineId");

            entity.HasIndex(e => e.OsRecieveProcessControlHeaderId, "IX_OS_Recieve_ProcessControl_Line_OS_Recieve_ProcessControl_HeaderId");

            entity.Property(e => e.ErrorMsg).HasMaxLength(1000);
            entity.Property(e => e.OsRecieveDocLineId).HasColumnName("OS_Recieve_DocLineId");
            entity.Property(e => e.OsRecieveProcessControlHeaderId).HasColumnName("OS_Recieve_ProcessControl_HeaderId");
            entity.Property(e => e.RefNotificationId)
                .HasMaxLength(40)
                .HasColumnName("Ref_NotificationId");
            entity.Property(e => e.RefNotificationLineId)
                .HasMaxLength(40)
                .HasColumnName("Ref_NotificationLineId");

            entity.HasOne(d => d.OsRecieveDocLine).WithMany(p => p.OsRecieveProcessControlLines).HasForeignKey(d => d.OsRecieveDocLineId);

            entity.HasOne(d => d.OsRecieveProcessControlHeader).WithMany(p => p.OsRecieveProcessControlLines).HasForeignKey(d => d.OsRecieveProcessControlHeaderId);
        });

        modelBuilder.Entity<OsRecieveRunningNumberLog>(entity =>
        {
            entity.ToTable("OS_Recieve_RunningNumberLogs");

            entity.HasIndex(e => new { e.Customer, e.Year, e.Month }, "IX_OS_Recieve_RunningNumberLogs_Customer_Year_Month").IsUnique();

            entity.HasIndex(e => new { e.Customer, e.Year, e.Month, e.RunningNumber, e.RunningNumberText }, "IX_OS_Recieve_RunningNumberLogs_Customer_Year_Month_RunningNumber_RunningNumberText").IsUnique();

            entity.Property(e => e.Customer).HasMaxLength(15);
            entity.Property(e => e.RunningNumberText).HasMaxLength(25);
        });

        modelBuilder.Entity<PcBalanceMatConfirm>(entity =>
        {
            entity.ToTable("PC_BalanceMat_Confirms");

            entity.HasIndex(e => new { e.PcBalanceMatHeaderId, e.ProductId, e.PeriodWeek, e.UnitId }, "IX_PC_BalanceMat_Confirms_PC_BalanceMat_HeaderId_ProductId_PeriodWeek_UnitId");

            entity.Property(e => e.ConfirmQuantity).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.PcBalanceMatHeaderId).HasColumnName("PC_BalanceMat_HeaderId");
            entity.Property(e => e.PeriodWeek).HasMaxLength(40);
            entity.Property(e => e.ProductId).HasMaxLength(80);
            entity.Property(e => e.PurchaseOrderId).HasMaxLength(40);
            entity.Property(e => e.UnitId).HasMaxLength(40);

            entity.HasOne(d => d.PcBalanceMatHeader).WithMany(p => p.PcBalanceMatConfirms).HasForeignKey(d => d.PcBalanceMatHeaderId);
        });

        modelBuilder.Entity<PcBalanceMatForecast>(entity =>
        {
            entity.ToTable("PC_BalanceMat_Forecasts");

            entity.HasIndex(e => new { e.PcBalanceMatHeaderId, e.ProductId, e.PeriodWeek, e.UnitId }, "IX_PC_BalanceMat_Forecasts_PC_BalanceMat_HeaderId_ProductId_PeriodWeek_UnitId");

            entity.Property(e => e.PcBalanceMatHeaderId).HasColumnName("PC_BalanceMat_HeaderId");
            entity.Property(e => e.PeriodWeek).HasMaxLength(40);
            entity.Property(e => e.ProductId).HasMaxLength(80);
            entity.Property(e => e.UnConfirmQuantity).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.UnitId).HasMaxLength(40);

            entity.HasOne(d => d.PcBalanceMatHeader).WithMany(p => p.PcBalanceMatForecasts).HasForeignKey(d => d.PcBalanceMatHeaderId);
        });

        modelBuilder.Entity<PcBalanceMatHeader>(entity =>
        {
            entity.ToTable("PC_BalanceMat_Headers");

            entity.Property(e => e.Name).HasMaxLength(150);
        });

        modelBuilder.Entity<PcBalanceMatPurchaseMonitor>(entity =>
        {
            entity.ToTable("PC_BalanceMat_PurchaseMonitors");

            entity.HasIndex(e => new { e.PcBalanceMatHeaderId, e.ProductId, e.PeriodWeek, e.UnitId }, "IX_PC_BalanceMat_PurchaseMonitors_PC_BalanceMat_HeaderId_ProductId_PeriodWeek_UnitId");

            entity.HasIndex(e => new { e.PcBalanceMatHeaderId, e.PurchaseOrderId, e.PurchaseOrderItemId }, "IX_PC_BalanceMat_PurchaseMonitors_PC_BalanceMat_HeaderId_PurchaseOrderId_PurchaseOrderItemId").IsUnique();

            entity.Property(e => e.DeliveredQuantity).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.NetPrice).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.OrderedQuantity).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.PcBalanceMatHeaderId).HasColumnName("PC_BalanceMat_HeaderId");
            entity.Property(e => e.PeriodWeek).HasMaxLength(40);
            entity.Property(e => e.ProductId).HasMaxLength(80);
            entity.Property(e => e.PurchaseOrderId).HasMaxLength(40);
            entity.Property(e => e.RemainQuantity).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.SupplierId).HasMaxLength(40);
            entity.Property(e => e.UnitId).HasMaxLength(40);

            entity.HasOne(d => d.PcBalanceMatHeader).WithMany(p => p.PcBalanceMatPurchaseMonitors).HasForeignKey(d => d.PcBalanceMatHeaderId);
        });

        modelBuilder.Entity<PcBalanceMatQuantityConversion>(entity =>
        {
            entity.ToTable("PC_BalanceMat_QuantityConversions");

            entity.HasIndex(e => e.PcBalanceMatHeaderId, "IX_PC_BalanceMat_QuantityConversions_PC_BalanceMat_HeaderId");

            entity.Property(e => e.CorrespondingQuantity).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.CorrespondingUnitId)
                .HasMaxLength(40)
                .HasDefaultValue("");
            entity.Property(e => e.PcBalanceMatHeaderId).HasColumnName("PC_BalanceMat_HeaderId");
            entity.Property(e => e.ProductId)
                .HasMaxLength(80)
                .HasDefaultValue("");
            entity.Property(e => e.QuantityQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.QuantityUnitId)
                .HasMaxLength(40)
                .HasDefaultValue("");

            entity.HasOne(d => d.PcBalanceMatHeader).WithMany(p => p.PcBalanceMatQuantityConversions).HasForeignKey(d => d.PcBalanceMatHeaderId);
        });

        modelBuilder.Entity<PcBalanceMatStockOnhand>(entity =>
        {
            entity.ToTable("PC_BalanceMat_StockOnhands");

            entity.HasIndex(e => new { e.PcBalanceMatHeaderId, e.ProductId, e.UnitId }, "IX_PC_BalanceMat_StockOnhands_PC_BalanceMat_HeaderId_ProductId_UnitId");

            entity.Property(e => e.OnhandQuantity).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.PcBalanceMatHeaderId).HasColumnName("PC_BalanceMat_HeaderId");
            entity.Property(e => e.ProductId).HasMaxLength(80);
            entity.Property(e => e.StorageLocation).HasMaxLength(40);
            entity.Property(e => e.UnitId).HasMaxLength(40);

            entity.HasOne(d => d.PcBalanceMatHeader).WithMany(p => p.PcBalanceMatStockOnhands).HasForeignKey(d => d.PcBalanceMatHeaderId);
        });

        modelBuilder.Entity<PcBalanceMatSupply>(entity =>
        {
            entity.ToTable("PC_BalanceMat_Supplys");

            entity.HasIndex(e => new { e.PcBalanceMatHeaderId, e.ProductId, e.PeriodWeek, e.UnitId }, "IX_PC_BalanceMat_Supplys_PC_BalanceMat_HeaderId_ProductId_PeriodWeek_UnitId");

            entity.Property(e => e.FulfilledQuantity).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.OpenQuantity).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.PcBalanceMatHeaderId).HasColumnName("PC_BalanceMat_HeaderId");
            entity.Property(e => e.PeriodWeek).HasMaxLength(40);
            entity.Property(e => e.PlannedQuantity).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.ProductId).HasMaxLength(80);
            entity.Property(e => e.ReffKey).HasMaxLength(80);
            entity.Property(e => e.UnitId).HasMaxLength(40);

            entity.HasOne(d => d.PcBalanceMatHeader).WithMany(p => p.PcBalanceMatSupplies).HasForeignKey(d => d.PcBalanceMatHeaderId);
        });

        modelBuilder.Entity<PcPrepareSupplyPrepareOrderLineAss>(entity =>
        {
            entity.ToTable("PC_PrepareSupply_PrepareOrder_LineASs");

            entity.HasIndex(e => e.ProductionOrderId, "IX_PC_PrepareSupply_PrepareOrder_LineASs_ProductionOrderID").IsUnique();

            entity.Property(e => e.OsPoStatus).HasColumnName("OS_PoStatus");
            entity.Property(e => e.PcIssueBy)
                .HasMaxLength(15)
                .HasColumnName("PC_IssueBy");
            entity.Property(e => e.PcIssueDateTime).HasColumnName("PC_IssueDateTime");
            entity.Property(e => e.PlanedQty).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.PpIssueBy)
                .HasMaxLength(15)
                .HasColumnName("PP_IssueBy");
            entity.Property(e => e.PpIssueDateTime).HasColumnName("PP_IssueDateTime");
            entity.Property(e => e.PpIssueStatus).HasColumnName("PP_IssueStatus");
            entity.Property(e => e.PpReceiveBy)
                .HasMaxLength(15)
                .HasColumnName("PP_ReceiveBy");
            entity.Property(e => e.PpReceiveDateTime).HasColumnName("PP_ReceiveDateTime");
            entity.Property(e => e.PpReceiveToShelf)
                .HasMaxLength(40)
                .HasColumnName("PP_ReceiveToShelf");
            entity.Property(e => e.PpToLine).HasColumnName("PP_ToLine");
            entity.Property(e => e.ProductId)
                .HasMaxLength(40)
                .HasColumnName("ProductID");
            entity.Property(e => e.ProductText).HasMaxLength(80);
            entity.Property(e => e.ProductionOrderId).HasColumnName("ProductionOrderID");
        });

        modelBuilder.Entity<PcPrepareSupplyScanTagPackingToShelf>(entity =>
        {
            entity.ToTable("PC_PrepareSupply_ScanTagPackingToShelfs");

            entity.HasIndex(e => e.ProductionOrderId, "IX_PC_PrepareSupply_ScanTagPackingToShelfs_ProductionOrderID");

            entity.HasIndex(e => new { e.ProductionOrderId, e.InputProduct }, "IX_PC_PrepareSupply_ScanTagPackingToShelfs_ProductionOrderID_InputProduct");

            entity.Property(e => e.CreateBy).HasMaxLength(15);
            entity.Property(e => e.IdentifiedStockId)
                .HasMaxLength(40)
                .HasColumnName("IdentifiedStockID");
            entity.Property(e => e.InputProduct).HasMaxLength(40);
            entity.Property(e => e.PackingQty).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.ProductionOrderId).HasColumnName("ProductionOrderID");
            entity.Property(e => e.SourceAreaId)
                .HasMaxLength(40)
                .HasColumnName("SourceAreaID");
            entity.Property(e => e.ToShelf).HasMaxLength(40);
        });

        modelBuilder.Entity<PcPrepareSupplyShelf>(entity =>
        {
            entity.ToTable("PC_PrepareSupply_Shelfs");

            entity.HasIndex(e => new { e.Responsible, e.Shelf }, "IX_PC_PrepareSupply_Shelfs_Responsible_Shelf").IsUnique();

            entity.Property(e => e.CreateBy).HasMaxLength(15);
            entity.Property(e => e.LastChangeBy).HasMaxLength(15);
            entity.Property(e => e.Responsible).HasMaxLength(15);
            entity.Property(e => e.Shelf).HasMaxLength(40);
        });

        modelBuilder.Entity<PcPurchaseOrderConfirmDelivery>(entity =>
        {
            entity.ToTable("PC_PurchaseOrder_ConfirmDeliverys");

            entity.Property(e => e.BalanceInboundText).HasMaxLength(100);
            entity.Property(e => e.BalanceQty).HasColumnType("decimal(12, 6)");
            entity.Property(e => e.ChangeBy).HasMaxLength(15);
            entity.Property(e => e.ConfirmQty).HasColumnType("decimal(12, 6)");
            entity.Property(e => e.CreateBy).HasMaxLength(15);
            entity.Property(e => e.ProductId)
                .HasMaxLength(40)
                .HasColumnName("ProductID");
            entity.Property(e => e.ProductName).HasMaxLength(80);
            entity.Property(e => e.PurchaseOrderId)
                .HasMaxLength(40)
                .HasColumnName("PurchaseOrderID");
            entity.Property(e => e.RemainQty).HasColumnType("decimal(12, 6)");
            entity.Property(e => e.Remark).HasMaxLength(250);
            entity.Property(e => e.SupplierId)
                .HasMaxLength(40)
                .HasColumnName("SupplierID");
            entity.Property(e => e.SupplierName).HasMaxLength(150);
        });

        modelBuilder.Entity<PdAutoMakeDetail>(entity =>
        {
            entity.ToTable("PD_AutoMake_Details");

            entity.HasIndex(e => e.PdAutoMakeHeadeId, "IX_PD_AutoMake_Details_PD_AutoMake_HeadeID");

            entity.Property(e => e.ActivityId)
                .HasMaxLength(50)
                .HasColumnName("ActivityID");
            entity.Property(e => e.CompleteStep1).HasColumnName("CompleteStep_1");
            entity.Property(e => e.CompleteStep2).HasColumnName("CompleteStep_2");
            entity.Property(e => e.CompleteStep3).HasColumnName("CompleteStep_3");
            entity.Property(e => e.CompleteStep4).HasColumnName("CompleteStep_4");
            entity.Property(e => e.CompleteStep5).HasColumnName("CompleteStep_5");
            entity.Property(e => e.CompleteStep6).HasColumnName("CompleteStep_6");
            entity.Property(e => e.IdentifiedStock).HasMaxLength(50);
            entity.Property(e => e.LineItemGroupId).HasColumnName("LineItemGroupID");
            entity.Property(e => e.OperationId)
                .HasMaxLength(50)
                .HasColumnName("OperationID");
            entity.Property(e => e.PdAutoMakeHeadeId).HasColumnName("PD_AutoMake_HeadeID");
            entity.Property(e => e.ProcessedBy).HasMaxLength(50);
            entity.Property(e => e.ProductId)
                .HasMaxLength(50)
                .HasColumnName("ProductID");
            entity.Property(e => e.ProductName).HasMaxLength(150);
            entity.Property(e => e.ProductionOrderId).HasColumnName("ProductionOrderID");
            entity.Property(e => e.ProductionTaskId).HasColumnName("ProductionTaskID");
            entity.Property(e => e.Quantity).HasColumnType("decimal(26, 14)");
            entity.Property(e => e.SourceLogisticsAreaId)
                .HasMaxLength(50)
                .HasColumnName("SourceLogisticsAreaID");
            entity.Property(e => e.TargetLogisticsAreaId)
                .HasMaxLength(50)
                .HasColumnName("TargetLogisticsAreaID");
            entity.Property(e => e.UnitCode).HasMaxLength(50);

            entity.HasOne(d => d.PdAutoMakeHeade).WithMany(p => p.PdAutoMakeDetails).HasForeignKey(d => d.PdAutoMakeHeadeId);
        });

        modelBuilder.Entity<PdAutoMakeHeader>(entity =>
        {
            entity.ToTable("PD_AutoMake_Headers");

            entity.HasIndex(e => e.DocId, "IX_PD_AutoMake_Headers_DocId")
                .IsUnique()
                .HasFilter("([DocId] IS NOT NULL)");

            entity.HasIndex(e => e.DocumentName, "IX_PD_AutoMake_Headers_DocumentName").IsUnique();

            entity.Property(e => e.DocId).HasMaxLength(25);
            entity.Property(e => e.DocumentName).HasMaxLength(50);
            entity.Property(e => e.MatType)
                .HasMaxLength(25)
                .HasDefaultValue("");
            entity.Property(e => e.MoveConfirmationId).HasColumnName("MoveConfirmationID");
        });

        modelBuilder.Entity<PdConfirmNgByOrderDetail>(entity =>
        {
            entity.ToTable("PD_ConfirmNgByOrderDetail");

            entity.HasIndex(e => e.PdConfirmNgByOrderHeaderId, "IX_PD_ConfirmNgByOrderDetail_PD_ConfirmNgByOrderHeaderId");

            entity.HasIndex(e => e.ReffShopFloorId, "IX_PD_ConfirmNgByOrderDetail_ReffShopFloorID").IsUnique();

            entity.Property(e => e.ActivityId)
                .HasMaxLength(50)
                .HasColumnName("ActivityID");
            entity.Property(e => e.CompleteStep1).HasColumnName("CompleteStep_1");
            entity.Property(e => e.CompleteStep2).HasColumnName("CompleteStep_2");
            entity.Property(e => e.CompleteStep3).HasColumnName("CompleteStep_3");
            entity.Property(e => e.CompleteStep4).HasColumnName("CompleteStep_4");
            entity.Property(e => e.CompleteStep5).HasColumnName("CompleteStep_5");
            entity.Property(e => e.CompleteStep6).HasColumnName("CompleteStep_6");
            entity.Property(e => e.LineItemGroupId)
                .HasMaxLength(50)
                .HasColumnName("LineItemGroupID");
            entity.Property(e => e.OperationId)
                .HasMaxLength(50)
                .HasColumnName("OperationID");
            entity.Property(e => e.PdConfirmNgByOrderHeaderId).HasColumnName("PD_ConfirmNgByOrderHeaderId");
            entity.Property(e => e.ProcessedBy).HasMaxLength(50);
            entity.Property(e => e.ProductId)
                .HasMaxLength(50)
                .HasColumnName("ProductID");
            entity.Property(e => e.ProductName).HasMaxLength(150);
            entity.Property(e => e.ProductionOrderId).HasColumnName("ProductionOrderID");
            entity.Property(e => e.ProductionTaskId).HasColumnName("ProductionTaskID");
            entity.Property(e => e.ReffShopFloorId).HasColumnName("ReffShopFloorID");
            entity.Property(e => e.ScarpQty).HasColumnType("decimal(16, 4)");

            entity.HasOne(d => d.PdConfirmNgByOrderHeader).WithMany(p => p.PdConfirmNgByOrderDetails).HasForeignKey(d => d.PdConfirmNgByOrderHeaderId);
        });

        modelBuilder.Entity<PdConfirmNgByOrderHeader>(entity =>
        {
            entity.ToTable("PD_ConfirmNgByOrderHeader");

            entity.HasIndex(e => e.DocumentName, "IX_PD_ConfirmNgByOrderHeader_DocumentName").IsUnique();

            entity.Property(e => e.DocId).HasMaxLength(25);
            entity.Property(e => e.DocumentName).HasMaxLength(50);
            entity.Property(e => e.MoveConfirmationId).HasColumnName("MoveConfirmationID");
            entity.Property(e => e.Section).HasMaxLength(2);
        });

        modelBuilder.Entity<PdConfirmNgByOrderReserveLot>(entity =>
        {
            entity.ToTable("PD_ConfirmNgByOrderReserveLot");

            entity.HasIndex(e => e.PdConfirmNgByOrderDetailId, "IX_PD_ConfirmNgByOrderReserveLot_PD_ConfirmNgByOrderDetailId");

            entity.Property(e => e.IdentifiedStockId)
                .HasMaxLength(50)
                .HasColumnName("IdentifiedStockID");
            entity.Property(e => e.PdConfirmNgByOrderDetailId).HasColumnName("PD_ConfirmNgByOrderDetailId");
            entity.Property(e => e.ReserveQty).HasColumnType("decimal(16, 4)");
            entity.Property(e => e.SourceLogisticsAreaId)
                .HasMaxLength(50)
                .HasColumnName("SourceLogisticsAreaID");
            entity.Property(e => e.UnitCode).HasMaxLength(50);

            entity.HasOne(d => d.PdConfirmNgByOrderDetail).WithMany(p => p.PdConfirmNgByOrderReserveLots).HasForeignKey(d => d.PdConfirmNgByOrderDetailId);
        });

        modelBuilder.Entity<PdCrimpingMachinePlan>(entity =>
        {
            entity.ToTable("PD_CrimpingMachinePlans");

            entity.HasIndex(e => new { e.MachineId, e.PlanStatus }, "IX_PD_CrimpingMachinePlans_MachineID_PlanStatus");

            entity.Property(e => e.Cust).HasMaxLength(40);
            entity.Property(e => e.MachineId)
                .HasMaxLength(40)
                .HasColumnName("MachineID");
            entity.Property(e => e.OperationId).HasColumnName("OperationID");
            entity.Property(e => e.Planed).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProductName).HasMaxLength(80);
            entity.Property(e => e.ProductionOrderId).HasColumnName("ProductionOrderID");
            entity.Property(e => e.ProvokeRemark).HasMaxLength(150);
            entity.Property(e => e.Remark).HasMaxLength(150);
            entity.Property(e => e.RequestPlanEnd).HasColumnName("RequestPlanEND");
            entity.Property(e => e.TaskId).HasColumnName("TaskID");
        });

        modelBuilder.Entity<PdCrimpingMachinePlanLog>(entity =>
        {
            entity.ToTable("PD_CrimpingMachinePlan_Logs");

            entity.HasIndex(e => e.PdCrimpingMachinePlanId, "IX_PD_CrimpingMachinePlan_Logs_PD_CrimpingMachinePlanId");

            entity.Property(e => e.FromMachineId).HasColumnName("From_MachineID");
            entity.Property(e => e.FromPriorityIndex).HasColumnName("From_PriorityIndex");
            entity.Property(e => e.OhterChange).HasColumnName("Ohter_Change");
            entity.Property(e => e.PdCrimpingMachinePlanId).HasColumnName("PD_CrimpingMachinePlanId");
            entity.Property(e => e.ToMachineId).HasColumnName("To_MachineID");
            entity.Property(e => e.ToPriorityIndex).HasColumnName("To_PriorityIndex");

            entity.HasOne(d => d.PdCrimpingMachinePlan).WithMany(p => p.PdCrimpingMachinePlanLogs).HasForeignKey(d => d.PdCrimpingMachinePlanId);
        });

        modelBuilder.Entity<PdCrimpingTmpStock>(entity =>
        {
            entity.ToTable("PD_Crimping_TmpStocks");

            entity.HasIndex(e => new { e.ProductionOrderId, e.TaskId }, "IX_PD_Crimping_TmpStocks_ProductionOrderID_TaskID");

            entity.Property(e => e.OperationId)
                .HasMaxLength(40)
                .HasColumnName("OperationID");
            entity.Property(e => e.ProductionOrderId).HasColumnName("ProductionOrderID");
            entity.Property(e => e.RevieveBy).HasMaxLength(15);
            entity.Property(e => e.TaskId).HasColumnName("TaskID");
        });

        modelBuilder.Entity<PdCrimpingTmpStockChangeLog>(entity =>
        {
            entity.ToTable("PD_Crimping_TmpStock_ChangeLogs");

            entity.HasIndex(e => new { e.ProductionOrderId, e.ChangeDate }, "IX_PD_Crimping_TmpStock_ChangeLogs_ProductionOrderID_ChangeDate");

            entity.Property(e => e.Location).HasMaxLength(25);
            entity.Property(e => e.ProductionOrderId).HasColumnName("ProductionOrderID");
            entity.Property(e => e.Zone).HasMaxLength(25);
        });

        modelBuilder.Entity<PdCrimpingTmpStockLocation>(entity =>
        {
            entity.ToTable("PD_Crimping_TmpStock_Locations");

            entity.Property(e => e.Location).HasMaxLength(25);
            entity.Property(e => e.Zone).HasMaxLength(25);
            entity.Property(e => e.ZoneName).HasMaxLength(25);
        });

        modelBuilder.Entity<PdProductionOrderRemark>(entity =>
        {
            entity.ToTable("PD_ProductionOrder_Remarks");

            entity.Property(e => e.CreateBy).HasMaxLength(10);
            entity.Property(e => e.Dept).HasMaxLength(10);
            entity.Property(e => e.ProductionOrderId).HasColumnName("ProductionOrderID");
            entity.Property(e => e.Remark).HasMaxLength(500);
        });

        modelBuilder.Entity<PdProductionOrderUpdateFieldDetail>(entity =>
        {
            entity.ToTable("PD_ProductionOrderUpdateFieldDetails");

            entity.HasIndex(e => e.PdProductionOrderUpdateFieldHeaderId, "IX_PD_ProductionOrderUpdateFieldDetails_PD_ProductionOrderUpdateFieldHeaderId");

            entity.Property(e => e.BefLatestEnd).HasColumnName("Bef_LatestEnd");
            entity.Property(e => e.BefObjectId)
                .HasMaxLength(150)
                .HasColumnName("Bef_ObjectID");
            entity.Property(e => e.BefRemark)
                .HasMaxLength(50)
                .HasColumnName("Bef_Remark");
            entity.Property(e => e.BefWo)
                .HasMaxLength(50)
                .HasColumnName("Bef_WO");
            entity.Property(e => e.PdProductionOrderUpdateFieldHeaderId).HasColumnName("PD_ProductionOrderUpdateFieldHeaderId");
            entity.Property(e => e.ProductionOrderId).HasColumnName("ProductionOrderID");
            entity.Property(e => e.Remark).HasMaxLength(50);
            entity.Property(e => e.Wo)
                .HasMaxLength(50)
                .HasColumnName("WO");

            entity.HasOne(d => d.PdProductionOrderUpdateFieldHeader).WithMany(p => p.PdProductionOrderUpdateFieldDetails).HasForeignKey(d => d.PdProductionOrderUpdateFieldHeaderId);
        });

        modelBuilder.Entity<PdProductionOrderUpdateFieldHeader>(entity =>
        {
            entity.ToTable("PD_ProductionOrderUpdateFieldHeaders");

            entity.Property(e => e.DocumentName).HasMaxLength(50);
        });

        modelBuilder.Entity<PdProductionRequestMatSeq>(entity =>
        {
            entity.ToTable("PD_ProductionRequestMatSEQs");

            entity.Property(e => e.AsMaterialReadyToSupply).HasColumnName("AS_MaterialReadyToSupply");
            entity.Property(e => e.AsProductionOrderId).HasColumnName("AS_ProductionOrderID");
            entity.Property(e => e.AsRemark)
                .HasMaxLength(250)
                .HasColumnName("AS_Remark");
            entity.Property(e => e.ChangeBy).HasMaxLength(10);
            entity.Property(e => e.CreateBy).HasMaxLength(10);
            entity.Property(e => e.ProductionOrderId).HasColumnName("ProductionOrderID");
        });

        modelBuilder.Entity<PnCustomerPackingTagGroupPrint>(entity =>
        {
            entity.ToTable("PN_CustomerPackingTag_GroupPrints");

            entity.HasIndex(e => e.GroupPrintId, "IX_PN_CustomerPackingTag_GroupPrints_GroupPrintId");

            entity.HasIndex(e => e.PnCustomerPackingTagHeaderId, "IX_PN_CustomerPackingTag_GroupPrints_PN_CustomerPackingTag_HeaderId");

            entity.HasIndex(e => e.QrId, "IX_PN_CustomerPackingTag_GroupPrints_QrId").IsUnique();

            entity.HasIndex(e => new { e.Year, e.Month, e.RunningNumber }, "IX_PN_CustomerPackingTag_GroupPrints_Year_Month_RunningNumber").IsUnique();

            entity.Property(e => e.CreateBy).HasMaxLength(10);
            entity.Property(e => e.PackQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PageQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PnCustomerPackingTagHeaderId).HasColumnName("PN_CustomerPackingTag_HeaderId");
            entity.Property(e => e.QrId)
                .HasMaxLength(100)
                .HasDefaultValue("");
            entity.Property(e => e.RequestQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TagId).HasMaxLength(100);
            entity.Property(e => e.UniqueForCustomer).HasMaxLength(100);

            entity.HasOne(d => d.PnCustomerPackingTagHeader).WithMany(p => p.PnCustomerPackingTagGroupPrints).HasForeignKey(d => d.PnCustomerPackingTagHeaderId);
        });

        modelBuilder.Entity<PnCustomerPackingTagGroupPrintRepack>(entity =>
        {
            entity.ToTable("PN_CustomerPackingTag_GroupPrintRepacks");

            entity.HasIndex(e => e.GroupPrintId, "IX_PN_CustomerPackingTag_GroupPrintRepacks_GroupPrintId");

            entity.HasIndex(e => e.QrId, "IX_PN_CustomerPackingTag_GroupPrintRepacks_QrId").IsUnique();

            entity.HasIndex(e => new { e.Year, e.Month, e.RunningNumber }, "IX_PN_CustomerPackingTag_GroupPrintRepacks_Year_Month_RunningNumber").IsUnique();

            entity.Property(e => e.CreateBy).HasMaxLength(10);
            entity.Property(e => e.CustOrder).HasMaxLength(50);
            entity.Property(e => e.CustProductDetail).HasMaxLength(80);
            entity.Property(e => e.CustProductId).HasMaxLength(80);
            entity.Property(e => e.Customer).HasMaxLength(15);
            entity.Property(e => e.CustomerSeq).HasMaxLength(10);
            entity.Property(e => e.Line).HasMaxLength(10);
            entity.Property(e => e.PackQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PageQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProductType).HasMaxLength(15);
            entity.Property(e => e.ProductionOrder)
                .HasMaxLength(15)
                .HasDefaultValue("");
            entity.Property(e => e.QrId).HasMaxLength(100);
            entity.Property(e => e.RequestQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SaleOrderId).HasMaxLength(50);
            entity.Property(e => e.SapProductDescription).HasMaxLength(80);
            entity.Property(e => e.SapProductDetail).HasMaxLength(80);
            entity.Property(e => e.SapProductId).HasMaxLength(40);
            entity.Property(e => e.Shop).HasMaxLength(10);
            entity.Property(e => e.TagId).HasMaxLength(100);
            entity.Property(e => e.UniqueForCustomer).HasMaxLength(100);
        });

        modelBuilder.Entity<PnCustomerPackingTagHeader>(entity =>
        {
            entity.ToTable("PN_CustomerPackingTag_Headers");

            entity.HasIndex(e => new { e.CustProductId, e.SapProductId }, "IX_PN_CustomerPackingTag_Headers_CustProductId_SapProductId");

            entity.HasIndex(e => e.Customer, "IX_PN_CustomerPackingTag_Headers_Customer");

            entity.HasIndex(e => e.PnCustomerPackingTagImportLogId, "IX_PN_CustomerPackingTag_Headers_PN_CustomerPackingTag_ImportLogId");

            entity.HasIndex(e => e.ProdOrderId, "IX_PN_CustomerPackingTag_Headers_ProdOrderId");

            entity.Property(e => e.CreateBy).HasMaxLength(10);
            entity.Property(e => e.CustOrder).HasMaxLength(50);
            entity.Property(e => e.CustProductDetail).HasMaxLength(80);
            entity.Property(e => e.CustProductId).HasMaxLength(80);
            entity.Property(e => e.Customer).HasMaxLength(15);
            entity.Property(e => e.CustomerSeq).HasMaxLength(10);
            entity.Property(e => e.FullPack).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Line).HasMaxLength(10);
            entity.Property(e => e.LotQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PnCustomerPackingTagImportLogId).HasColumnName("PN_CustomerPackingTag_ImportLogId");
            entity.Property(e => e.ProdOrderId).HasMaxLength(50);
            entity.Property(e => e.ProdYyyymm).HasColumnName("ProdYYYYMM");
            entity.Property(e => e.ProductType).HasMaxLength(15);
            entity.Property(e => e.Remainpack).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.RequestQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SaleOrderId).HasMaxLength(50);
            entity.Property(e => e.SapProductDescription).HasMaxLength(80);
            entity.Property(e => e.SapProductDetail).HasMaxLength(80);
            entity.Property(e => e.SapProductId).HasMaxLength(40);
            entity.Property(e => e.Shop).HasMaxLength(10);
            entity.Property(e => e.SumPack).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UniqueRemark).HasMaxLength(15);
            entity.Property(e => e.UnitPack).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.PnCustomerPackingTagImportLog).WithMany(p => p.PnCustomerPackingTagHeaders).HasForeignKey(d => d.PnCustomerPackingTagImportLogId);
        });

        modelBuilder.Entity<PnCustomerPackingTagImportLog>(entity =>
        {
            entity.ToTable("PN_CustomerPackingTag_ImportLogs");

            entity.Property(e => e.CreateBy).HasMaxLength(10);
            entity.Property(e => e.Remark).HasMaxLength(50);
        });

        modelBuilder.Entity<PnCustomerPackingTagRunningNumberLog>(entity =>
        {
            entity.ToTable("PN_CustomerPackingTag_RunningNumberLogs");

            entity.HasIndex(e => new { e.Customer, e.Year, e.Month }, "IX_PN_CustomerPackingTag_RunningNumberLogs_Customer_Year_Month").IsUnique();

            entity.HasIndex(e => new { e.Customer, e.Year, e.Month, e.RunningNumber, e.RunningNumberText }, "IX_PN_CustomerPackingTag_RunningNumberLogs_Customer_Year_Month_RunningNumber_RunningNumberText").IsUnique();

            entity.Property(e => e.Customer).HasMaxLength(15);
            entity.Property(e => e.RunningNumberText).HasMaxLength(25);
        });

        modelBuilder.Entity<PnDeliveryPlan>(entity =>
        {
            entity.ToTable("PN_DeliveryPlans");

            entity.HasIndex(e => new { e.Cust, e.Dlvdate }, "IX_PN_DeliveryPlans_CUST_DLVDATE");

            entity.HasIndex(e => new { e.Cust, e.Dlvdate, e.Period }, "IX_PN_DeliveryPlans_CUST_DLVDATE_PERIOD");

            entity.HasIndex(e => new { e.Cust, e.Dlvdate, e.Period, e.Line }, "IX_PN_DeliveryPlans_CUST_DLVDATE_PERIOD_LINE");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreateDate).HasColumnName("CREATE_DATE");
            entity.Property(e => e.CreateUser)
                .HasMaxLength(15)
                .HasColumnName("CREATE_USER");
            entity.Property(e => e.Cust)
                .HasMaxLength(15)
                .HasColumnName("CUST");
            entity.Property(e => e.Dlvdate).HasColumnName("DLVDATE");
            entity.Property(e => e.Itemid)
                .HasMaxLength(50)
                .HasColumnName("ITEMID");
            entity.Property(e => e.Line)
                .HasMaxLength(15)
                .HasColumnName("LINE");
            entity.Property(e => e.Period)
                .HasMaxLength(15)
                .HasColumnName("PERIOD");
            entity.Property(e => e.Po)
                .HasMaxLength(25)
                .HasColumnName("PO");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasColumnName("REMARK");
            entity.Property(e => e.Request)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("REQUEST");
            entity.Property(e => e.Seq)
                .HasMaxLength(15)
                .HasColumnName("SEQ");
            entity.Property(e => e.SplitId).HasColumnName("SPLIT_ID");
            entity.Property(e => e.SplitRemark)
                .HasMaxLength(50)
                .HasColumnName("SPLIT_REMARK");
            entity.Property(e => e.SplitStatus).HasColumnName("SPLIT_STATUS");
        });

        modelBuilder.Entity<PnDeliveryPlanCal>(entity =>
        {
            entity.ToTable("PN_DeliveryPlanCals");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreateDate).HasColumnName("CREATE_DATE");
            entity.Property(e => e.CreateUser)
                .HasMaxLength(15)
                .HasColumnName("CREATE_USER");
            entity.Property(e => e.Dlvdate).HasColumnName("DLVDATE");
            entity.Property(e => e.Period)
                .HasMaxLength(15)
                .HasColumnName("PERIOD");
            entity.Property(e => e.Remark)
                .HasMaxLength(50)
                .HasColumnName("REMARK");
        });

        modelBuilder.Entity<PnDeliveryPlanPairInvoice>(entity =>
        {
            entity.ToTable("PN_DeliveryPlanPairInvoices");

            entity.HasIndex(e => e.PnDeliveryPlanId, "IX_PN_DeliveryPlanPairInvoices_PN_DeliveryPlanID");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreateDate).HasColumnName("CREATE_DATE");
            entity.Property(e => e.CreateUser)
                .HasMaxLength(15)
                .HasColumnName("CREATE_USER");
            entity.Property(e => e.DeleteDate).HasColumnName("DELETE_DATE");
            entity.Property(e => e.DeleteUser)
                .HasMaxLength(15)
                .HasColumnName("DELETE_USER");
            entity.Property(e => e.Importreff)
                .HasMaxLength(15)
                .HasColumnName("IMPORTREFF");
            entity.Property(e => e.Invoiceline).HasColumnName("INVOICELINE");
            entity.Property(e => e.Invoiceqty)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("INVOICEQTY");
            entity.Property(e => e.Invoicereff)
                .HasMaxLength(15)
                .HasColumnName("INVOICEREFF");
            entity.Property(e => e.PnDeliveryPlanCalId).HasColumnName("PN_DeliveryPlanCalID");
            entity.Property(e => e.PnDeliveryPlanId).HasColumnName("PN_DeliveryPlanID");

            entity.HasOne(d => d.PnDeliveryPlan).WithMany(p => p.PnDeliveryPlanPairInvoices).HasForeignKey(d => d.PnDeliveryPlanId);
        });

        modelBuilder.Entity<PnDeliveryPlanPairTag>(entity =>
        {
            entity.ToTable("PN_DeliveryPlanPairTags");

            entity.HasIndex(e => e.PnDeliveryPlanId, "IX_PN_DeliveryPlanPairTags_PN_DeliveryPlanID");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreateDate).HasColumnName("CREATE_DATE");
            entity.Property(e => e.CreateUser)
                .HasMaxLength(15)
                .HasColumnName("CREATE_USER");
            entity.Property(e => e.DeleteDate).HasColumnName("DELETE_DATE");
            entity.Property(e => e.DeleteUser)
                .HasMaxLength(15)
                .HasColumnName("DELETE_USER");
            entity.Property(e => e.Packqty)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("PACKQTY");
            entity.Property(e => e.PnDeliveryPlanCalId).HasColumnName("PN_DeliveryPlanCalID");
            entity.Property(e => e.PnDeliveryPlanId).HasColumnName("PN_DeliveryPlanID");
            entity.Property(e => e.Split)
                .HasMaxLength(10)
                .HasColumnName("SPLIT");
            entity.Property(e => e.Tagid)
                .HasMaxLength(50)
                .HasColumnName("TAGID");

            entity.HasOne(d => d.PnDeliveryPlan).WithMany(p => p.PnDeliveryPlanPairTags).HasForeignKey(d => d.PnDeliveryPlanId);
        });

        modelBuilder.Entity<PnRouteCardConfirmationDetail>(entity =>
        {
            entity.ToTable("PN_RouteCard_ConfirmationDetails");

            entity.HasIndex(e => e.PnRouteCardHeaderId, "IX_PN_RouteCard_ConfirmationDetails_PN_RouteCard_HeaderId");

            entity.Property(e => e.CancelBy).HasMaxLength(10);
            entity.Property(e => e.ConfId).HasColumnName("ConfID");
            entity.Property(e => e.PnRouteCardHeaderId).HasColumnName("PN_RouteCard_HeaderId");
            entity.Property(e => e.PostedErrorMessage).HasMaxLength(150);
            entity.Property(e => e.SampleConfirmedQty).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.PnRouteCardHeader).WithMany(p => p.PnRouteCardConfirmationDetails).HasForeignKey(d => d.PnRouteCardHeaderId);
        });

        modelBuilder.Entity<PnRouteCardHeader>(entity =>
        {
            entity.ToTable("PN_RouteCard_Headers");

            entity.HasIndex(e => e.RouteCardId, "IX_PN_RouteCard_Headers_RouteCardID").IsUnique();

            entity.Property(e => e.CreateBy).HasMaxLength(10);
            entity.Property(e => e.ProductionLineAssembly)
                .HasMaxLength(10)
                .HasColumnName("Production_LineAssembly");
            entity.Property(e => e.RouteCardId)
                .HasMaxLength(25)
                .HasColumnName("RouteCardID");
            entity.Property(e => e.SapTransferConfirmationDate).HasColumnName("SAP_TransferConfirmationDate");
            entity.Property(e => e.SapTransferConfirmationId).HasColumnName("SAP_TransferConfirmationID");
        });

        modelBuilder.Entity<PnRouteCardRunningNumberLog>(entity =>
        {
            entity.ToTable("PN_RouteCard_RunningNumberLogs");

            entity.HasIndex(e => new { e.Year, e.Month }, "IX_PN_RouteCard_RunningNumberLogs_Year_Month").IsUnique();

            entity.HasIndex(e => new { e.Year, e.Month, e.RunningNumber, e.RunningNumberText }, "IX_PN_RouteCard_RunningNumberLogs_Year_Month_RunningNumber_RunningNumberText").IsUnique();

            entity.Property(e => e.RunningNumberText).HasMaxLength(25);
        });

        modelBuilder.Entity<PnTmpCustomerInvoiceRinningTag>(entity =>
        {
            entity.ToTable("PN_TMP_CustomerInvoice_RinningTags");

            entity.HasIndex(e => e.GroupId, "IX_PN_TMP_CustomerInvoice_RinningTags_GroupId");

            entity.Property(e => e.InvoiceId)
                .HasMaxLength(40)
                .HasColumnName("InvoiceID");
            entity.Property(e => e.InvoiceLineId).HasColumnName("InvoiceLineID");
            entity.Property(e => e.ProductName).HasMaxLength(80);
        });

        modelBuilder.Entity<QaInspecActualHeader>(entity =>
        {
            entity.ToTable("QA_InspecActual_Headers");

            entity.HasIndex(e => e.ItemId, "IX_QA_InspecActual_Headers_ItemId");

            entity.HasIndex(e => e.QaInspecTemplateHeaderImageId, "IX_QA_InspecActual_Headers_QA_InspecTemplate_HeaderImageId");

            entity.Property(e => e.AqlQuantity).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.CreateBy).HasMaxLength(15);
            entity.Property(e => e.IdentifiStockId).HasMaxLength(50);
            entity.Property(e => e.ItemId).HasMaxLength(50);
            entity.Property(e => e.ItemName).HasMaxLength(150);
            entity.Property(e => e.ItemType).HasMaxLength(50);
            entity.Property(e => e.QaInspecSapIdReff).HasColumnName("QA_InspecSapIdReff");
            entity.Property(e => e.QaInspecTemplateHeaderImageId).HasColumnName("QA_InspecTemplate_HeaderImageId");
            entity.Property(e => e.QaInspecTemplateReff).HasColumnName("QA_InspecTemplateReff");
            entity.Property(e => e.Quantity).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.RoHsVersion)
                .HasMaxLength(15)
                .HasColumnName("RoHS_Version");
            entity.Property(e => e.SupplierId).HasMaxLength(40);
            entity.Property(e => e.SupplierName).HasMaxLength(150);

            entity.HasOne(d => d.QaInspecTemplateHeaderImage).WithMany(p => p.QaInspecActualHeaders).HasForeignKey(d => d.QaInspecTemplateHeaderImageId);
        });

        modelBuilder.Entity<QaInspecActualTopicData>(entity =>
        {
            entity.ToTable("QA_InspecActual_TopicDatas");

            entity.HasIndex(e => new { e.QaInspecActualHeaderId, e.GroupId, e.GroupLineNumber }, "IX_QA_InspecActual_TopicDatas_QA_InspecActual_HeaderId_GroupId_GroupLineNumber").IsUnique();

            entity.HasIndex(e => e.QaInspecMeasuringToolId, "IX_QA_InspecActual_TopicDatas_QA_InspecMeasuring_ToolId");

            entity.Property(e => e.Max).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.Min).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.QaInspecActualHeaderId).HasColumnName("QA_InspecActual_HeaderId");
            entity.Property(e => e.QaInspecMeasuringToolId).HasColumnName("QA_InspecMeasuring_ToolId");
            entity.Property(e => e.TopicDetail).HasMaxLength(150);
            entity.Property(e => e.Value1)
                .HasMaxLength(50)
                .HasColumnName("Value_1");
            entity.Property(e => e.Value2)
                .HasMaxLength(50)
                .HasColumnName("Value_2");
            entity.Property(e => e.Value3)
                .HasMaxLength(50)
                .HasColumnName("Value_3");
            entity.Property(e => e.Value4)
                .HasMaxLength(50)
                .HasColumnName("Value_4");
            entity.Property(e => e.Value5)
                .HasMaxLength(50)
                .HasColumnName("Value_5");
            entity.Property(e => e.ValueJudgement)
                .HasMaxLength(50)
                .HasColumnName("Value_Judgement");
            entity.Property(e => e.ValueRemark)
                .HasMaxLength(50)
                .HasColumnName("Value_Remark");

            entity.HasOne(d => d.QaInspecActualHeader).WithMany(p => p.QaInspecActualTopicData).HasForeignKey(d => d.QaInspecActualHeaderId);

            entity.HasOne(d => d.QaInspecMeasuringTool).WithMany(p => p.QaInspecActualTopicData).HasForeignKey(d => d.QaInspecMeasuringToolId);
        });

        modelBuilder.Entity<QaInspecMeasuringResultList>(entity =>
        {
            entity.ToTable("QA_InspecMeasuring_ResultLists");

            entity.HasIndex(e => new { e.QaInspecMeasuringResultTypeId, e.ListSortNum }, "IX_QA_InspecMeasuring_ResultLists_QA_InspecMeasuring_ResultTypeId_ListSortNum").IsUnique();

            entity.Property(e => e.CreateBy).HasMaxLength(15);
            entity.Property(e => e.LastModifyBy).HasMaxLength(15);
            entity.Property(e => e.QaInspecMeasuringResultTypeId).HasColumnName("QA_InspecMeasuring_ResultTypeId");
            entity.Property(e => e.Value).HasMaxLength(50);

            entity.HasOne(d => d.QaInspecMeasuringResultType).WithMany(p => p.QaInspecMeasuringResultLists).HasForeignKey(d => d.QaInspecMeasuringResultTypeId);
        });

        modelBuilder.Entity<QaInspecMeasuringResultType>(entity =>
        {
            entity.ToTable("QA_InspecMeasuring_ResultTypes");

            entity.Property(e => e.CreateBy).HasMaxLength(15);
            entity.Property(e => e.LastModifyBy).HasMaxLength(15);
            entity.Property(e => e.MeasuringResultTypeName).HasMaxLength(50);
            entity.Property(e => e.TypeDecimal4digit).HasColumnName("TypeDecimal_4Digit");
            entity.Property(e => e.TypeDecimal4digitList).HasColumnName("TypeDecimal_4Digit_List");
            entity.Property(e => e.TypeIntList).HasColumnName("TypeInt_List");
            entity.Property(e => e.TypeTextFreeList).HasColumnName("TypeTextFree_List");
        });

        modelBuilder.Entity<QaInspecMeasuringTool>(entity =>
        {
            entity.ToTable("QA_InspecMeasuring_Tools");

            entity.HasIndex(e => e.MeasuringToolId, "IX_QA_InspecMeasuring_Tools_MeasuringToolId").IsUnique();

            entity.HasIndex(e => e.QaInspecMeasuringResultTypeId, "IX_QA_InspecMeasuring_Tools_QA_InspecMeasuring_ResultTypeId");

            entity.Property(e => e.CreateBy).HasMaxLength(15);
            entity.Property(e => e.LastModifyBy).HasMaxLength(15);
            entity.Property(e => e.MeasuringToolId).HasMaxLength(15);
            entity.Property(e => e.MeasuringToolName).HasMaxLength(50);
            entity.Property(e => e.QaInspecMeasuringResultTypeId).HasColumnName("QA_InspecMeasuring_ResultTypeId");

            entity.HasOne(d => d.QaInspecMeasuringResultType).WithMany(p => p.QaInspecMeasuringTools).HasForeignKey(d => d.QaInspecMeasuringResultTypeId);
        });

        modelBuilder.Entity<QaInspecTemplateHeader>(entity =>
        {
            entity.ToTable("QA_InspecTemplate_Headers");

            entity.HasIndex(e => e.ItemId, "IX_QA_InspecTemplate_Headers_ItemId");

            entity.HasIndex(e => e.QaInspecTemplateHeaderImageId, "IX_QA_InspecTemplate_Headers_QA_InspecTemplate_HeaderImageId");

            entity.Property(e => e.ChangeActiveBy).HasMaxLength(15);
            entity.Property(e => e.ChangeActiveRemark).HasMaxLength(100);
            entity.Property(e => e.CreateBy).HasMaxLength(15);
            entity.Property(e => e.ItemId).HasMaxLength(50);
            entity.Property(e => e.ItemName).HasMaxLength(150);
            entity.Property(e => e.ItemType).HasMaxLength(50);
            entity.Property(e => e.LastModifyBy).HasMaxLength(15);
            entity.Property(e => e.QaInspecTemplateHeaderImageId).HasColumnName("QA_InspecTemplate_HeaderImageId");
            entity.Property(e => e.RoHsVersion)
                .HasMaxLength(15)
                .HasColumnName("RoHS_Version");

            entity.HasOne(d => d.QaInspecTemplateHeaderImage).WithMany(p => p.QaInspecTemplateHeaders).HasForeignKey(d => d.QaInspecTemplateHeaderImageId);
        });

        modelBuilder.Entity<QaInspecTemplateHeaderImage>(entity =>
        {
            entity.ToTable("QA_InspecTemplate_HeaderImages");

            entity.Property(e => e.ChangeActiveBy).HasMaxLength(15);
            entity.Property(e => e.CreateBy).HasMaxLength(15);
        });

        modelBuilder.Entity<QaInspecTemplateTopic>(entity =>
        {
            entity.ToTable("QA_InspecTemplate_Topics");

            entity.HasIndex(e => e.QaInspecMeasuringToolId, "IX_QA_InspecTemplate_Topics_QA_InspecMeasuring_ToolId");

            entity.HasIndex(e => new { e.QaInspecTemplateHeaderId, e.GroupId, e.GroupLineNumber }, "IX_QA_InspecTemplate_Topics_QA_InspecTemplate_HeaderId_GroupId_GroupLineNumber").IsUnique();

            entity.Property(e => e.CreateBy).HasMaxLength(15);
            entity.Property(e => e.LastModifyBy).HasMaxLength(15);
            entity.Property(e => e.Max).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.Min).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.QaInspecMeasuringToolId).HasColumnName("QA_InspecMeasuring_ToolId");
            entity.Property(e => e.QaInspecTemplateHeaderId).HasColumnName("QA_InspecTemplate_HeaderId");
            entity.Property(e => e.Remark).HasMaxLength(50);
            entity.Property(e => e.TopicDetail).HasMaxLength(150);

            entity.HasOne(d => d.QaInspecMeasuringTool).WithMany(p => p.QaInspecTemplateTopics).HasForeignKey(d => d.QaInspecMeasuringToolId);

            entity.HasOne(d => d.QaInspecTemplateHeader).WithMany(p => p.QaInspecTemplateTopics).HasForeignKey(d => d.QaInspecTemplateHeaderId);
        });

        modelBuilder.Entity<QaPackingRefCustomer>(entity =>
        {
            entity.ToTable("QA_PackingRefCustomers");

            entity.HasIndex(e => e.ProductId, "IX_QA_PackingRefCustomers_ProductId").IsUnique();

            entity.Property(e => e.CustLine).HasMaxLength(10);
            entity.Property(e => e.CustSeq).HasMaxLength(10);
            entity.Property(e => e.CustShop).HasMaxLength(10);
            entity.Property(e => e.ProductId).HasMaxLength(40);
        });

        modelBuilder.Entity<QaPackingWeighFg>(entity =>
        {
            entity.ToTable("QA_PackingWeighFGs");

            entity.HasIndex(e => e.ProductionOrderId, "IX_QA_PackingWeighFGs_ProductionOrderID");

            entity.HasIndex(e => new { e.ProductionOrderId, e.TaskId }, "IX_QA_PackingWeighFGs_ProductionOrderID_TaskID");

            entity.HasIndex(e => e.TaskId, "IX_QA_PackingWeighFGs_TaskID");

            entity.Property(e => e.CreateBy).HasMaxLength(15);
            entity.Property(e => e.ProductId).HasMaxLength(40);
            entity.Property(e => e.ProductionOrderId).HasColumnName("ProductionOrderID");
            entity.Property(e => e.QtyConvert).HasColumnName("Qty_Convert");
            entity.Property(e => e.TaskId).HasColumnName("TaskID");
            entity.Property(e => e.WeightGross)
                .HasColumnType("decimal(14, 4)")
                .HasColumnName("Weight_Gross");
            entity.Property(e => e.WeightNet)
                .HasColumnType("decimal(14, 4)")
                .HasColumnName("Weight_Net");
            entity.Property(e => e.WeightPackage)
                .HasColumnType("decimal(14, 4)")
                .HasColumnName("Weight_Package");
            entity.Property(e => e.WeightPerUnit)
                .HasColumnType("decimal(14, 4)")
                .HasColumnName("Weight_PerUnit");
            entity.Property(e => e.WeightTare)
                .HasColumnType("decimal(14, 4)")
                .HasColumnName("Weight_Tare");
        });

        modelBuilder.Entity<QaPackingWeighTag>(entity =>
        {
            entity.ToTable("QA_PackingWeighTags");

            entity.HasIndex(e => e.GroupPrintId, "IX_QA_PackingWeighTags_GroupPrintId");

            entity.HasIndex(e => e.QaPackingWeighFgid, "IX_QA_PackingWeighTags_QA_PackingWeighFGId").IsUnique();

            entity.HasIndex(e => e.QrId, "IX_QA_PackingWeighTags_QrId").IsUnique();

            entity.HasIndex(e => new { e.Year, e.Month, e.RunningNumber }, "IX_QA_PackingWeighTags_Year_Month_RunningNumber").IsUnique();

            entity.Property(e => e.ConfirmAdjBy).HasMaxLength(10);
            entity.Property(e => e.CreateBy).HasMaxLength(10);
            entity.Property(e => e.CustLine).HasMaxLength(10);
            entity.Property(e => e.CustPo)
                .HasMaxLength(20)
                .HasColumnName("CustPO");
            entity.Property(e => e.CustSeq).HasMaxLength(10);
            entity.Property(e => e.CustShop).HasMaxLength(10);
            entity.Property(e => e.Customer).HasMaxLength(15);
            entity.Property(e => e.ProductDescription).HasMaxLength(80);
            entity.Property(e => e.ProductDetail).HasMaxLength(80);
            entity.Property(e => e.QaPackingWeighFgid).HasColumnName("QA_PackingWeighFGId");
            entity.Property(e => e.QrId).HasMaxLength(100);
            entity.Property(e => e.TagId).HasMaxLength(100);
            entity.Property(e => e.UniqueForCustomer).HasMaxLength(100);
        });

        modelBuilder.Entity<QaProblemDocLineLossMatPicking>(entity =>
        {
            entity.ToTable("QA_Problem_DocLine_LossMatPickings");

            entity.HasIndex(e => e.DocId, "IX_QA_Problem_DocLine_LossMatPickings_DocId").IsUnique();

            entity.HasIndex(e => e.QaProblemHeaderId, "IX_QA_Problem_DocLine_LossMatPickings_QA_Problem_HeaderId");

            entity.Property(e => e.Cause).HasMaxLength(150);
            entity.Property(e => e.CreateBy).HasMaxLength(10);
            entity.Property(e => e.Department).HasMaxLength(25);
            entity.Property(e => e.DocId).HasMaxLength(25);
            entity.Property(e => e.LossBy).HasMaxLength(10);
            entity.Property(e => e.PassBy).HasMaxLength(10);
            entity.Property(e => e.QaProblemHeaderId).HasColumnName("QA_Problem_HeaderId");
            entity.Property(e => e.Remark).HasMaxLength(250);

            entity.HasOne(d => d.QaProblemHeader).WithMany(p => p.QaProblemDocLineLossMatPickings).HasForeignKey(d => d.QaProblemHeaderId);
        });

        modelBuilder.Entity<QaProblemDocLineLossMatPickingLine>(entity =>
        {
            entity.ToTable("QA_Problem_DocLine_LossMatPickingLines");

            entity.HasIndex(e => new { e.QaProblemDocLineLossMatPickingId, e.LineNum }, "IX_QA_Problem_DocLine_LossMatPickingLines_QA_Problem_DocLine_LossMatPickingId_LineNum").IsUnique();

            entity.Property(e => e.EditPrice).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.MatId).HasMaxLength(40);
            entity.Property(e => e.MatName).HasMaxLength(80);
            entity.Property(e => e.MatType).HasMaxLength(40);
            entity.Property(e => e.OriginPrice).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.QaProblemDocLineLossMatPickingId).HasColumnName("QA_Problem_DocLine_LossMatPickingId");
            entity.Property(e => e.Qty).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.Remark).HasMaxLength(250);
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(14, 4)");

            entity.HasOne(d => d.QaProblemDocLineLossMatPicking).WithMany(p => p.QaProblemDocLineLossMatPickingLines).HasForeignKey(d => d.QaProblemDocLineLossMatPickingId);
        });

        modelBuilder.Entity<QaProblemDocLineNg>(entity =>
        {
            entity.ToTable("QA_Problem_DocLine_Ngs");

            entity.HasIndex(e => e.DocId, "IX_QA_Problem_DocLine_Ngs_DocId").IsUnique();

            entity.HasIndex(e => e.QaProblemHeaderId, "IX_QA_Problem_DocLine_Ngs_QA_Problem_HeaderId");

            entity.Property(e => e.CreateBy).HasMaxLength(10);
            entity.Property(e => e.DocId).HasMaxLength(25);
            entity.Property(e => e.FromLine)
                .HasMaxLength(40)
                .HasDefaultValue("");
            entity.Property(e => e.NgQty).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.PassBy).HasMaxLength(10);
            entity.Property(e => e.PriceOfOverHeadHours)
                .HasColumnType("decimal(14, 4)")
                .HasColumnName("PriceOfOverHead_Hours");
            entity.Property(e => e.PriceOfStartCostFix)
                .HasColumnType("decimal(14, 4)")
                .HasColumnName("PriceOfStartCost_Fix");
            entity.Property(e => e.QaProblemHeaderId).HasColumnName("QA_Problem_HeaderId");
            entity.Property(e => e.Remark).HasMaxLength(150);
            entity.Property(e => e.TotalMaterialCost).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.TotalServicelCost).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.TotalSummarize).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.TotalfineCost).HasColumnType("decimal(14, 4)");

            entity.HasOne(d => d.QaProblemHeader).WithMany(p => p.QaProblemDocLineNgs).HasForeignKey(d => d.QaProblemHeaderId);
        });

        modelBuilder.Entity<QaProblemDocLineNgFine>(entity =>
        {
            entity.ToTable("QA_Problem_DocLine_NgFines");

            entity.HasIndex(e => e.QaProblemDocLineNgId, "IX_QA_Problem_DocLine_NgFines_QA_Problem_DocLine_NgId");

            entity.Property(e => e.FineQty).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.FineUnitPrice).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.QaProblemDocLineNgId).HasColumnName("QA_Problem_DocLine_NgId");
            entity.Property(e => e.Total).HasColumnType("decimal(14, 4)");

            entity.HasOne(d => d.QaProblemDocLineNg).WithMany(p => p.QaProblemDocLineNgFines).HasForeignKey(d => d.QaProblemDocLineNgId);
        });

        modelBuilder.Entity<QaProblemDocLineNgLine>(entity =>
        {
            entity.ToTable("QA_Problem_DocLine_NgLines");

            entity.HasIndex(e => e.QaProblemDocLineNgId, "IX_QA_Problem_DocLine_NgLines_QA_Problem_DocLine_NgId");

            entity.HasIndex(e => e.QaProblemListId, "IX_QA_Problem_DocLine_NgLines_QA_Problem_ListId");

            entity.Property(e => e.DetailNgQty).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.FixPassBy).HasMaxLength(10);
            entity.Property(e => e.QaProblemDocLineNgId).HasColumnName("QA_Problem_DocLine_NgId");
            entity.Property(e => e.QaProblemListId).HasColumnName("QA_Problem_ListId");

            entity.HasOne(d => d.QaProblemDocLineNg).WithMany(p => p.QaProblemDocLineNgLines).HasForeignKey(d => d.QaProblemDocLineNgId);

            entity.HasOne(d => d.QaProblemList).WithMany(p => p.QaProblemDocLineNgLines).HasForeignKey(d => d.QaProblemListId);
        });

        modelBuilder.Entity<QaProblemDocLineNgTask>(entity =>
        {
            entity.ToTable("QA_Problem_DocLine_NgTasks");

            entity.HasIndex(e => e.QaProblemDocLineNgId, "IX_QA_Problem_DocLine_NgTasks_QA_Problem_DocLine_NgId");

            entity.Property(e => e.CalTime).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.QaProblemDocLineNgId).HasColumnName("QA_Problem_DocLine_NgId");
            entity.Property(e => e.TaskBy).HasMaxLength(10);
            entity.Property(e => e.TaskQty).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.TotalTime).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.QaProblemDocLineNg).WithMany(p => p.QaProblemDocLineNgTasks).HasForeignKey(d => d.QaProblemDocLineNgId);
        });

        modelBuilder.Entity<QaProblemDocLineReturn>(entity =>
        {
            entity.ToTable("QA_Problem_DocLine_Returns");

            entity.HasIndex(e => e.DocId, "IX_QA_Problem_DocLine_Returns_DocId").IsUnique();

            entity.HasIndex(e => e.QaProblemHeaderId, "IX_QA_Problem_DocLine_Returns_QA_Problem_HeaderId");

            entity.Property(e => e.AccountId).HasMaxLength(40);
            entity.Property(e => e.CreateBy).HasMaxLength(10);
            entity.Property(e => e.DocId).HasMaxLength(25);
            entity.Property(e => e.PassBy).HasMaxLength(10);
            entity.Property(e => e.Po)
                .HasMaxLength(25)
                .HasColumnName("PO");
            entity.Property(e => e.ProductId).HasMaxLength(40);
            entity.Property(e => e.ProductionOrder).HasMaxLength(25);
            entity.Property(e => e.QaProblemHeaderId).HasColumnName("QA_Problem_HeaderId");
            entity.Property(e => e.ReceiveBy).HasMaxLength(10);
            entity.Property(e => e.Remark).HasMaxLength(150);
            entity.Property(e => e.ReturnBy).HasMaxLength(10);
            entity.Property(e => e.ReturnQty).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.ShortName).HasMaxLength(40);
            entity.Property(e => e.So)
                .HasMaxLength(25)
                .HasColumnName("SO");

            entity.HasOne(d => d.QaProblemHeader).WithMany(p => p.QaProblemDocLineReturns).HasForeignKey(d => d.QaProblemHeaderId);
        });

        modelBuilder.Entity<QaProblemHeader>(entity =>
        {
            entity.ToTable("QA_Problem_Headers");

            entity.HasIndex(e => e.DocId, "IX_QA_Problem_Headers_DocId").IsUnique();

            entity.Property(e => e.CreateBy).HasMaxLength(10);
            entity.Property(e => e.PassBy).HasMaxLength(10);
            entity.Property(e => e.ProductionOrder).HasMaxLength(25);
            entity.Property(e => e.ReffOsRecieveDocLineDocId).HasColumnName("Reff_OS_Recieve_DocLine_DocId");
            entity.Property(e => e.ReffOsRecieveProcessControlHeaderDocId)
                .HasMaxLength(25)
                .HasColumnName("Reff_OS_Recieve_ProcessControl_Header_DocId");
        });

        modelBuilder.Entity<QaProblemList>(entity =>
        {
            entity.ToTable("QA_Problem_Lists");

            entity.HasIndex(e => new { e.ProblemGroup, e.ProblemName }, "IX_QA_Problem_Lists_ProblemGroup_ProblemName").IsUnique();

            entity.Property(e => e.CreateBy).HasMaxLength(10);
            entity.Property(e => e.LastUpdateBy).HasMaxLength(10);
            entity.Property(e => e.ProblemGroup).HasMaxLength(50);
            entity.Property(e => e.ProblemName).HasMaxLength(150);
        });

        modelBuilder.Entity<QaProblemRunningNumberLog>(entity =>
        {
            entity.ToTable("QA_Problem_RunningNumberLogs");

            entity.HasIndex(e => new { e.Customer, e.Year, e.Month, e.RunningNumber, e.RunningNumberText }, "IX_QA_Problem_RunningNumberLogs_Customer_Year_Month_RunningNumber_RunningNumberText").IsUnique();

            entity.Property(e => e.Customer).HasMaxLength(15);
            entity.Property(e => e.RunningNumberText).HasMaxLength(25);
        });

        modelBuilder.Entity<SapAuthorization>(entity =>
        {
            entity.ToTable("SAP_Authorization");

            entity.Property(e => e.Authorization).HasMaxLength(500);
            entity.Property(e => e.Cookie).HasMaxLength(2500);
            entity.Property(e => e.Tenent).HasMaxLength(25);
        });

        modelBuilder.Entity<ShopfloorProductionOrderWorkingLog>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("shopfloor_ProductionOrder_WorkingLog");

            entity.Property(e => e.ConfirmMainResourceId).HasColumnName("ConfirmMainResourceID");
            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.OperationId).HasColumnName("OperationID");
            entity.Property(e => e.PlannedQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProductionOrderId).HasColumnName("ProductionOrderID");
            entity.Property(e => e.ProductionTaskId).HasColumnName("ProductionTaskID");
            entity.Property(e => e.Remain).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalConfirmQty).HasColumnType("decimal(18, 2)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
