using MDM.BVCR.Core.Models;
using MDM.BVCR.Core.Models.AuditLogs;
using MDM.BVCR.Core.Models.BiddingPackages;
using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Expenses;
using MDM.BVCR.Core.Models.Files;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Core.Models.Menus;
using MDM.BVCR.Core.Models.Monitor;
using MDM.BVCR.Core.Models.Notifications;
using MDM.BVCR.Core.Models.Patients;
using MDM.BVCR.Core.Models.Payment;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Core.Models.Suppliers;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Text;
using Liquidation = MDM.BVCR.Core.Models.Storages.Liquidation;

namespace MDM.BVCR.Core;

public class MDMDbContext(DbContextOptions options, IUserResolveService userService)
    : IdentityDbContext<ApplicationUser, AspNetRole, Guid>(options)
{
    private readonly Guid _userId = userService.GetCurrentSessionUserId();

    //Database sets
    public DbSet<Menu> Menus { get; set; }
    public DbSet<RoleMenu> RoleMenus { get; set; }
    public DbSet<Hospital> Hospitals { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Group> Groups { get; set; }
    public DbSet<Position> Positions { get; set; }
    public DbSet<Staff> Staffs { get; set; }
    public DbSet<Place> Places { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<SupplierLegal> SupplierLegals { get; set; }
    public DbSet<SupplierBankAccount> SupplierBankAccounts { get; set; }
    public DbSet<Bank> Banks { get; set; }
    public DbSet<Storage> Storages { get; set; }
    public DbSet<EquipmentGroup> EquipmentGroups { get; set; }
    public DbSet<EquipmentType> EquipmentTypes { get; set; }
    public DbSet<FormingMethod> FormingMethods { get; set; }
    public DbSet<UsageLayout> UsageLayouts { get; set; }
    public DbSet<FundingSource> FundingSources { get; set; }
    public DbSet<Checklist> Checklists { get; set; }
    public DbSet<UploadFile> Files { get; set; }
    public DbSet<Equipment> Equipments { get; set; }
    public DbSet<EquipmentFile> EquipmentFiles { get; set; }
    public DbSet<EquipmentChecklist> EquipmentChecklists { get; set; }
    public DbSet<EquipmentManagement> EquipmentManagements { get; set; }
    public DbSet<WarrantyUnit> WarrantyUnits { get; set; }
    public DbSet<MaintenanceUnit> MaintenanceUnits { get; set; }
    public DbSet<InspectionUnit> InspectionUnits { get; set; }
    public DbSet<RepairUnit> RepairUnits { get; set; }
    public DbSet<LendingUnit> LendingUnits { get; set; }
    public DbSet<PurchaseProposalForm> PurchaseProposalForms { get; set; }
    public DbSet<GoodsReceivedNote> GoodsReceivedNotes { get; set; }
    public DbSet<GoodsReceivedNoteType> GoodsReceivedNoteTypes { get; set; }
    public DbSet<GoodsReceivedNoteEquipment> GoodsReceivedNoteEquipments { get; set; }
    public DbSet<GoodsReceivedNoteMaterial> GoodsReceivedNoteMaterials { get; set; }
    public DbSet<GoodsReceivedNoteConsumableMaterial> GoodsReceivedNoteConsumableMaterials { get; set; }
    public DbSet<GoodsDeliveryNote> GoodsDeliveryNotes { get; set; }
    public DbSet<GoodsDeliveryNoteType> GoodsDeliveryNoteTypes { get; set; }
    public DbSet<GoodsDeliveryNoteEquipment> GoodsDeliveryNoteEquipments { get; set; }
    public DbSet<GoodsDeliveryNoteMaterial> GoodsDeliveryNoteMaterials { get; set; }
    public DbSet<GoodsDeliveryNoteConsumableMaterial> GoodsDeliveryNoteConsumableMaterials { get; set; }
    public DbSet<WarrantyHit> WarrantyHits { get; set; }
    public DbSet<MaintenanceHit> MaintenanceHits { get; set; }
    public DbSet<MaintenanceHitChecklist> MaintenanceHitChecklists { get; set; }
    public DbSet<InspectionHit> InspectionHits { get; set; }
    public DbSet<RepairRequest> RepairRequests { get; set; }
    public DbSet<RepairRequestFile> RepairRequestFiles { get; set; }
    public DbSet<RepairHit> RepairHits { get; set; }
    public DbSet<EquipmentMoving> EquipmentMovings { get; set; }
    public DbSet<RepairPlanning> RepairPlannings { get; set; }
    public DbSet<PlanningMaterial> PlanningMaterials { get; set; }
    public DbSet<InventorySchedule> InventorySchedules { get; set; }
    public DbSet<InventoryScheduleStaff> InventoryScheduleStaffs { get; set; }
    public DbSet<InventoryDepartment> InventoryDepartments { get; set; }
    public DbSet<InventoryEquipment> InventoryEquipments { get; set; }
    public DbSet<InventoryEquipmentStatus> InventoryEquipmentStatuses { get; set; }
    public DbSet<MaterialGroup> MaterialGroups { get; set; }
    public DbSet<Material> Materials { get; set; }
    public DbSet<MaterialManagement> MaterialManagements { get; set; }
    public DbSet<ConsumableMaterialGroup> ConsumableMaterialGroups { get; set; }
    public DbSet<ConsumableMaterial> ConsumableMaterials { get; set; }
    public DbSet<Liquidation> Liquidations { get; set; }
    public DbSet<LiquidationEquipment> LiquidationEquipments { get; set; }
    public DbSet<LiquidationFile> LiquidationFiles { get; set; }
    public DbSet<LiquidationType> LiquidationTypes { get; set; }
    public DbSet<ServiceType> ServiceTypes { get; set; }
    public DbSet<ServiceGroup> ServiceGroups { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<ResultTemplate> ResultTemplates { get; set; }
    public DbSet<PatientType> PatientTypes { get; set; }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<PatientAssignedService> PatientAssignedServices { get; set; }
    public DbSet<PatientServiceEquipment> PatientServiceEquipments { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<SeenNotification> SeenNotifications { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }

    public DbSet<FileWord> FileWords { get; set; }
    public DbSet<MonitorDevice> MonitorDevices { get; set; }
    public DbSet<FileWordMonitor> FileWordMonitors { get; set; }
    public DbSet<ExpenseGroup> ExpenseGroups { get; set; }
    public DbSet<BiddingPackage> BiddingPackages { get; set; }
    public DbSet<BiddingPackageDetail> BiddingPackageDetails { get; set; }
    public DbSet<ContractType> ContractTypes { get; set; }
    public DbSet<ContractStatus> ContractStatuss { get; set; }
    public DbSet<PaymentMethod> PaymentMethods { get; set; }
    public DbSet<Contract> Contracts { get; set; }
    public DbSet<ContractFunding> ContractFundings { get; set; }
    public DbSet<ContractSupplier> ContractSuppliers { get; set; }
    public DbSet<ContractDetail> ContractDetails { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<InvoiceDetail> InvoiceIDetails { get; set; }
    public DbSet<PaymentRequest> PaymentRequests { get; set; }
    public DbSet<PaymentRequestInvoice> PaymentRequestInvoices { get; set; }
    public DbSet<AdvancePaymentRequest> AdvancePaymentRequests { get; set; }
    public DbSet<Acceptance> Acceptances { get; set; }
    public DbSet<AcceptanceDetail> AcceptanceDetails { get; set; }
    public DbSet<LiquidationContract> LiquidationContracts { get; set; }
    public DbSet<LiquidationContractDetail> LiquidationContractDetails { get; set; }
    public DbSet<PurchaseProposalFormDetail> PurchaseProposalFormDetails { get; set; }

    // Relation Manager
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        #region Role - Menu
        modelBuilder.Entity<RoleMenu>().HasKey(uc => new
        {
            uc.MenuId,
            uc.RoleId,
            uc.Id
        });

        // Menu có nhiều Role
        modelBuilder.Entity<RoleMenu>()
            .HasOne(e => e.Menu)
            .WithMany(e => e.Roles)
            .HasForeignKey(e => e.MenuId)
            .OnDelete(DeleteBehavior.Restrict);

        //Role có nhiều Menu
        modelBuilder.Entity<RoleMenu>()
            .HasOne(e => e.Role)
            .WithMany(e => e.Menus)
            .HasForeignKey(e => e.RoleId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion

        #region Equipment
        modelBuilder.Entity<Equipment>()
            .HasOne(e => e.Parent)
            .WithMany()
            .HasForeignKey(e => e.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Equipment>()
            .HasOne(e => e.EquipmentGroup)
            .WithMany()
            .HasForeignKey(e => e.EquipmentGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Equipment>()
            .HasOne(e => e.FundingSource)
            .WithMany()
            .HasForeignKey(e => e.FundingSourceId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Equipment>()
            .HasOne(e => e.Supplier)
            .WithMany()
            .HasForeignKey(e => e.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Equipment>()
            .HasMany(e => e.Files)
            .WithOne()
            .HasForeignKey(e => e.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EquipmentChecklist>()
            .HasOne(x => x.Equipment)
            .WithMany(x => x.Checklists)
            .HasForeignKey(e => e.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EquipmentChecklist>()
            .HasOne(x => x.Checklist)
            .WithMany(x => x.EquipmentChecklists)
            .HasForeignKey(e => e.ChecklistId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LendingUnit>()
            .HasOne(e => e.Supplier)
            .WithMany()
            .HasForeignKey(e => e.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LendingUnit>()
            .HasOne(e => e.Equipment)
            .WithMany(e => e.LendingUnits)
            .HasForeignKey(e => e.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LendingUnit>()
            .HasOne(e => e.Creator)
            .WithMany()
            .HasForeignKey(e => e.CreatorId)
            .OnDelete(DeleteBehavior.Restrict);

        #region EquipmentManagement
        modelBuilder.Entity<EquipmentManagement>()
            .HasOne(e => e.Equipment)
            .WithMany(e => e.Managements)
            .HasForeignKey(e => e.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EquipmentManagement>()
            .HasOne(e => e.Management)
            .WithMany()
            .HasForeignKey(e => e.ManagementId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EquipmentManagement>()
            .HasOne(e => e.Group)
            .WithMany()
            .HasForeignKey(e => e.GroupId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EquipmentManagement>()
            .HasOne(e => e.Department)
            .WithMany()
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EquipmentManagement>()
            .HasOne(e => e.UsingStaff)
            .WithMany()
            .HasForeignKey(e => e.UsingStaffId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EquipmentManagement>()
            .HasOne(e => e.Storage)
            .WithMany()
            .HasForeignKey(e => e.StorageId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion

        #region Materials
        modelBuilder.Entity<Material>()
            .HasOne(e => e.Equipment)
            .WithMany(e => e.Materials)
            .HasForeignKey(e => e.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Material>()
            .HasOne(e => e.MaterialGroup)
            .WithMany()
            .HasForeignKey(e => e.MaterialGroupId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion

        #region MaterialManagements
        modelBuilder.Entity<MaterialManagement>()
            .HasOne(e => e.Material)
            .WithMany(e => e.Managements)
            .HasForeignKey(e => e.MaterialId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MaterialManagement>()
            .HasOne(e => e.Management)
            .WithMany()
            .HasForeignKey(e => e.ManagementId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MaterialManagement>()
            .HasOne(e => e.Group)
            .WithMany()
            .HasForeignKey(e => e.GroupId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MaterialManagement>()
            .HasOne(e => e.Department)
            .WithMany()
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MaterialManagement>()
            .HasOne(e => e.UsingStaff)
            .WithMany()
            .HasForeignKey(e => e.UsingStaffId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MaterialManagement>()
            .HasOne(e => e.Storage)
            .WithMany()
            .HasForeignKey(e => e.StorageId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion

        #region ConsumableMaterials
        modelBuilder.Entity<ConsumableMaterial>()
            .HasOne(x => x.Equipment)
            .WithMany(x => x.ConsumableMaterials)
            .HasForeignKey(e => e.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ConsumableMaterial>()
            .HasOne(x => x.Supplier)
            .WithMany()
            .HasForeignKey(e => e.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ConsumableMaterial>()
            .HasOne(x => x.ConsumableMaterialGroup)
            .WithMany()
            .HasForeignKey(e => e.ConsumableMaterialGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ConsumableMaterial>()
            .HasOne(x => x.Group)
            .WithMany()
            .HasForeignKey(e => e.GroupId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MaterialManagement>()
            .HasOne(e => e.Management)
            .WithMany()
            .HasForeignKey(e => e.ManagementId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ConsumableMaterial>()
            .HasOne(e => e.Storage)
            .WithMany()
            .HasForeignKey(e => e.StorageId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion
        #endregion

        #region Hospital
        modelBuilder.Entity<Department>()
            .HasOne(b => b.Hospital)
            .WithMany(b => b.Departments)
            .HasForeignKey(b => b.HospitalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Staff>()
            .HasOne(b => b.Department)
            .WithMany()
            .HasForeignKey(b => b.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Staff>()
            .HasOne(b => b.Group)
            .WithMany()
            .HasForeignKey(b => b.GroupId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Staff>()
            .HasOne(b => b.Position)
            .WithMany()
            .HasForeignKey(b => b.PositionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Staff>()
            .HasOne(b => b.User)
            .WithMany()
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Staff>()
            .HasOne(b => b.Creator)
            .WithMany()
            .HasForeignKey(b => b.CreatorId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion

        #region Supplier
        modelBuilder.Entity<Supplier>()
            .HasOne(b => b.Place)
            .WithMany()
            .HasForeignKey(b => b.PlaceId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Supplier>()
            .HasOne(b => b.Creator)
            .WithMany()
            .HasForeignKey(b => b.CreatorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Supplier>()
            .HasOne(b => b.Updator)
            .WithMany()
            .HasForeignKey(b => b.UpdatorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Supplier>()
            .HasOne(b => b.Deletor)
            .WithMany()
            .HasForeignKey(b => b.DeletorId)
            .OnDelete(DeleteBehavior.Restrict);

        // SupplierLegal 1 - N Supplier
        modelBuilder.Entity<Supplier>()
            .HasOne(x => x.SupplierLegal)
            .WithMany(x => x.Suppliers)
            .HasForeignKey(x => x.SupplierLegalId)
            .OnDelete(DeleteBehavior.Restrict);

        // Supplier 1 - N SupplierBankAccount
        modelBuilder.Entity<SupplierBankAccount>()
            .HasOne(x => x.Supplier)
            .WithMany(x => x.SupplierBankAccounts)
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Cascade);

        // Bank 1 - N SupplierBankAccount
        modelBuilder.Entity<SupplierBankAccount>()
            .HasOne(x => x.Bank)
            .WithMany()
            .HasForeignKey(x => x.BankId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion

        #region Storage
       
        #region GoodsReceivedNote
        modelBuilder.Entity<GoodsReceivedNote>()
            .HasOne(e => e.Type)
            .WithMany()
            .HasForeignKey(e => e.TypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsReceivedNote>()
            .HasOne(e => e.RequestDepartment)
            .WithMany()
            .HasForeignKey(e => e.RequestDepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsReceivedNote>()
            .HasOne(e => e.ApprovalStaff)
            .WithMany()
            .HasForeignKey(e => e.ApprovalStaffId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsReceivedNote>()
            .HasOne(e => e.HandoverStaff)
            .WithMany()
            .HasForeignKey(e => e.HandoverStaffId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsReceivedNote>()
            .HasOne(e => e.Assignee)
            .WithMany()
            .HasForeignKey(e => e.AssigneeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsReceivedNote>()
            .HasOne(e => e.Supplier)
            .WithMany()
            .HasForeignKey(e => e.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsReceivedNote>()
            .HasOne(e => e.Storage)
            .WithMany()
            .HasForeignKey(e => e.StorageId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsReceivedNote>()
            .HasMany(e => e.Equipments)
            .WithOne()
            .HasForeignKey(e => e.GoodsReceivedNoteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsReceivedNote>()
            .HasMany(e => e.Materials)
            .WithOne()
            .HasForeignKey(e => e.GoodsReceivedNoteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsReceivedNote>()
            .HasMany(e => e.ConsumableMaterials)
            .WithOne()
            .HasForeignKey(e => e.GoodsReceivedNoteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsReceivedNoteEquipment>()
            .HasOne(e => e.Equipment)
            .WithMany()
            .HasForeignKey(e => e.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsReceivedNoteMaterial>()
            .HasOne(e => e.Material)
            .WithMany()
            .HasForeignKey(e => e.MaterialId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsReceivedNoteConsumableMaterial>()
            .HasOne(e => e.ConsumableMaterial)
            .WithMany()
            .HasForeignKey(e => e.ConsumableMaterialId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion

        #region GoodsDeliveryNote
        modelBuilder.Entity<GoodsDeliveryNote>()
            .HasOne(e => e.Type)
            .WithMany()
            .HasForeignKey(e => e.TypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsDeliveryNote>()
            .HasOne(e => e.RequestDepartment)
            .WithMany()
            .HasForeignKey(e => e.RequestDepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsDeliveryNote>()
            .HasOne(e => e.ApprovalStaff)
            .WithMany()
            .HasForeignKey(e => e.ApprovalStaffId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsDeliveryNote>()
            .HasOne(e => e.HandoverStaff)
            .WithMany()
            .HasForeignKey(e => e.HandoverStaffId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsDeliveryNote>()
            .HasOne(e => e.Assignee)
            .WithMany()
            .HasForeignKey(e => e.AssigneeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsDeliveryNote>()
            .HasOne(e => e.Supplier)
            .WithMany()
            .HasForeignKey(e => e.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsDeliveryNote>()
            .HasOne(e => e.Storage)
            .WithMany()
            .HasForeignKey(e => e.StorageId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsDeliveryNote>()
            .HasMany(e => e.Equipments)
            .WithOne()
            .HasForeignKey(e => e.GoodsDeliveryNoteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsDeliveryNote>()
            .HasMany(e => e.Materials)
            .WithOne()
            .HasForeignKey(e => e.GoodsDeliveryNoteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsDeliveryNote>()
            .HasMany(e => e.ConsumableMaterials)
            .WithOne()
            .HasForeignKey(e => e.GoodsDeliveryNoteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsDeliveryNoteEquipment>()
            .HasOne(e => e.Equipment)
            .WithMany()
            .HasForeignKey(e => e.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsDeliveryNoteMaterial>()
            .HasOne(e => e.Material)
            .WithMany()
            .HasForeignKey(e => e.MaterialId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsDeliveryNoteConsumableMaterial>()
            .HasOne(e => e.ConsumableMaterial)
            .WithMany()
            .HasForeignKey(e => e.ConsumableMaterialId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion

        #region Inventory
        modelBuilder.Entity<InventorySchedule>()
            .HasOne(e => e.Leader)
            .WithMany()
            .HasForeignKey(e => e.LeaderId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InventorySchedule>()
            .HasMany(e => e.Departments)
            .WithOne(e => e.InventorySchedule)
            .HasForeignKey(e => e.InventoryScheduleId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InventoryScheduleStaff>()
            .HasOne(e => e.Staff)
            .WithMany()
            .HasForeignKey(e => e.StaffId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InventoryDepartment>()
            .HasOne(e => e.Department)
            .WithMany()
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InventoryDepartment>()
            .HasOne(e => e.Staff)
            .WithMany()
            .HasForeignKey(e => e.StaffId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InventoryDepartment>()
            .HasMany(e => e.Equipments)
            .WithOne(e => e.InventoryDepartment)
            .HasForeignKey(e => e.InventoryDepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InventoryDepartment>()
            .HasMany(e => e.Staffs)
            .WithOne()
            .HasForeignKey(e => e.InventoryDepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InventoryEquipment>()
            .HasMany(e => e.Statuses)
            .WithOne(e => e.InventoryEquipment)
            .HasForeignKey(e => e.InventoryEquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InventoryEquipment>()
            .HasOne(e => e.Equipment)
            .WithMany()
            .HasForeignKey(e => e.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InventoryEquipmentStatus>()
            .HasOne(e => e.Staff)
            .WithMany()
            .HasForeignKey(e => e.StaffId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion

        #region Liquidation
        modelBuilder.Entity<Liquidation>()
            .HasOne(b => b.DepartmentLeader)
            .WithMany()
            .HasForeignKey(b => b.DepartmentLeaderId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Liquidation>()
            .HasOne(b => b.LiquidationType)
            .WithMany()
            .HasForeignKey(b => b.LiquidationTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Liquidation>()
            .HasOne(b => b.Creator)
            .WithMany()
            .HasForeignKey(b => b.CreatorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Liquidation>()
            .HasMany(b => b.Equipments)
            .WithOne()
            .HasForeignKey(b => b.LiquidationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Liquidation>()
            .HasMany(b => b.Files)
            .WithOne(b => b.Liquidation)
            .HasForeignKey(b => b.LiquidationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LiquidationEquipment>()
            .HasOne(b => b.Equipment)
            .WithMany()
            .HasForeignKey(b => b.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LiquidationEquipment>()
            .HasOne(x => x.Liquidation)
            .WithMany(x => x.Equipments)
            .HasForeignKey(x => x.LiquidationId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion
        #endregion

        #region Lifecycle
        #region Warranty
        modelBuilder.Entity<WarrantyUnit>()
            .HasOne(e => e.PreviousUnit)
            .WithMany()
            .HasForeignKey(e => e.PreviousUnitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WarrantyUnit>()
            .HasOne(e => e.CurrentUnit)
            .WithMany()
            .HasForeignKey(e => e.CurrentUnitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WarrantyUnit>()
            .HasOne(e => e.Creator)
            .WithMany()
            .HasForeignKey(e => e.CreatorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WarrantyHit>()
            .HasOne(e => e.Equipment)
            .WithMany(e => e.WarrantyHits)
            .HasForeignKey(e => e.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WarrantyHit>()
            .HasOne(e => e.WarrantyUnit)
            .WithMany()
            .HasForeignKey(e => e.WarrantyUnitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WarrantyHit>()
            .HasOne(e => e.SupervisingEngineer)
            .WithMany()
            .HasForeignKey(e => e.SupervisingEngineerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WarrantyHit>()
            .HasOne(e => e.DepartmentStaff)
            .WithMany()
            .HasForeignKey(e => e.DepartmentStaffId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion

        #region Maintenance
        modelBuilder.Entity<MaintenanceUnit>()
            .HasOne(e => e.PreviousUnit)
            .WithMany()
            .HasForeignKey(e => e.PreviousUnitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MaintenanceUnit>()
            .HasOne(e => e.CurrentUnit)
            .WithMany()
            .HasForeignKey(e => e.CurrentUnitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MaintenanceUnit>()
            .HasOne(e => e.Creator)
            .WithMany()
            .HasForeignKey(e => e.CreatorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MaintenanceHit>()
            .HasOne(e => e.Equipment)
            .WithMany(e => e.MaintenanceHits)
            .HasForeignKey(e => e.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MaintenanceHit>()
            .HasOne(e => e.MaintenanceUnit)
            .WithMany()
            .HasForeignKey(e => e.MaintenanceUnitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MaintenanceHit>()
            .HasOne(e => e.SupervisingEngineer)
            .WithMany()
            .HasForeignKey(e => e.SupervisingEngineerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MaintenanceHit>()
            .HasOne(e => e.DepartmentStaff)
            .WithMany()
            .HasForeignKey(e => e.DepartmentStaffId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MaintenanceHit>()
            .HasMany(e => e.Checklists)
            .WithOne(c => c.MaintenanceHit)
            .HasForeignKey(e => e.MaintenanceHitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MaintenanceHitChecklist>()
            .HasOne(e => e.EquipmentChecklist)
            .WithMany()
            .HasForeignKey(e => e.EquipmentChecklistId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion

        #region Inspection
        modelBuilder.Entity<InspectionUnit>()
            .HasOne(e => e.PreviousUnit)
            .WithMany()
            .HasForeignKey(e => e.PreviousUnitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InspectionUnit>()
            .HasOne(e => e.CurrentUnit)
            .WithMany()
            .HasForeignKey(e => e.CurrentUnitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InspectionUnit>()
            .HasOne(e => e.Creator)
            .WithMany()
            .HasForeignKey(e => e.CreatorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InspectionHit>()
            .HasOne(e => e.Equipment)
            .WithMany(e => e.InspectionHits)
            .HasForeignKey(e => e.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InspectionHit>()
            .HasOne(e => e.InspectionUnit)
            .WithMany()
            .HasForeignKey(e => e.InspectionUnitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InspectionHit>()
            .HasOne(e => e.SupervisingEngineer)
            .WithMany()
            .HasForeignKey(e => e.SupervisingEngineerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InspectionHit>()
            .HasOne(e => e.DepartmentStaff)
            .WithMany()
            .HasForeignKey(e => e.DepartmentStaffId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion

        #region RepairRequest
        modelBuilder.Entity<RepairRequest>()
            .HasOne(e => e.Equipment)
            .WithMany()
            .HasForeignKey(e => e.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairRequest>()
            .HasOne(e => e.CreationStaff)
            .WithMany()
            .HasForeignKey(e => e.CreationStaffId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairRequest>()
            .HasOne(e => e.Creator)
            .WithMany()
            .HasForeignKey(e => e.CreatorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairRequest>()
            .HasOne(e => e.Receiver)
            .WithMany()
            .HasForeignKey(e => e.ReceiverId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairRequest>()
            .HasOne(e => e.SurveyEngineer)
            .WithMany()
            .HasForeignKey(e => e.SurveyEngineerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairRequest>()
            .HasMany(e => e.Hits)
            .WithOne()
            .HasForeignKey(e => e.RepairRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairRequest>()
            .HasMany(e => e.Plannings)
            .WithOne()
            .HasForeignKey(e => e.RepairRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairRequest>()
            .HasMany(e => e.Files)
            .WithOne(e => e.RepairRequest)
            .HasForeignKey(e => e.RepairRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairRequest>()
            .HasOne(e => e.GoodsDeliveryNote)
            .WithOne(e => e.RepairRequest)
            .HasForeignKey<RepairRequest>(e => e.GoodsDeliveryNoteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairRequest>()
            .HasOne(e => e.MaintenanceHit)
            .WithOne(e => e.RepairRequest)
            .HasForeignKey<RepairRequest>(e => e.MaintenanceHitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairRequest>()
            .HasOne(e => e.InspectionHit)
            .WithOne(e => e.RepairRequest)
            .HasForeignKey<RepairRequest>(e => e.InspectionHitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairHit>()
            .HasOne(e => e.Equipment)
            .WithMany()
            .HasForeignKey(e => e.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairHit>()
            .HasOne(e => e.RepairUnit)
            .WithMany()
            .HasForeignKey(e => e.RepairUnitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairHit>()
            .HasOne(e => e.SupervisingEngineer)
            .WithMany()
            .HasForeignKey(e => e.SupervisingEngineerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairHit>()
            .HasOne(e => e.DepartmentStaff)
            .WithMany()
            .HasForeignKey(e => e.DepartmentStaffId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairUnit>()
            .HasOne(e => e.Equipment)
            .WithMany(e => e.RepairUnits)
            .HasForeignKey(e => e.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairUnit>()
            .HasOne(e => e.CurrentUnit)
            .WithMany()
            .HasForeignKey(e => e.CurrentUnitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairHit>()
            .HasOne(e => e.Creator)
            .WithMany()
            .HasForeignKey(e => e.CreatorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairPlanning>()
            .HasMany(e => e.Materials)
            .WithOne(e=>e.RepairPlanning)
            .HasForeignKey(e => e.RepairPlanningId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairPlanning>()
            .HasOne(e => e.Creator)
            .WithMany()
            .HasForeignKey(e => e.CreatorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EquipmentMoving>()
            .HasOne(e => e.RepairUnit)
            .WithMany()
            .HasForeignKey(e => e.RepairUnitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EquipmentMoving>()
            .HasOne(e => e.Creator)
            .WithMany()
            .HasForeignKey(e => e.CreatorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EquipmentMoving>()
            .HasOne(e => e.DeliveredEngineer)
            .WithMany()
            .HasForeignKey(e => e.DeliveredEngineerId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion
        #endregion

        #region PlanningMaterial
           modelBuilder.Entity<PlanningMaterial>()
            .HasOne(e => e.MaterialGroup)
            .WithMany()
            .HasForeignKey(e => e.MaterialGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PlanningMaterial>()
           .HasOne(e => e.BiddingPackageDetail)
           .WithMany()
           .HasForeignKey(e => e.BiddingPackageDetailId)
           .OnDelete(DeleteBehavior.Restrict);
        #endregion


        #region Files
        modelBuilder.Entity<EquipmentFile>()
            .HasOne(e => e.UploadFile)
            .WithMany()
            .HasForeignKey(e => e.UploadFileId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairRequestFile>()
            .HasOne(e => e.UploadFile)
            .WithMany()
            .HasForeignKey(e => e.UploadFileId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LiquidationFile>()
            .HasOne(e => e.UploadFile)
            .WithMany()
            .HasForeignKey(e => e.UploadFileId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion

        #region Notification
        modelBuilder.Entity<SeenNotification>()
            .HasOne(x => x.Notification)
            .WithMany()
            .HasForeignKey(x => x.NotificationId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion

        #region FileWord - Monitor
        modelBuilder.Entity<FileWordMonitor>()
            .HasOne(fm => fm.FileWord)
            .WithMany(f => f.FileWordMonitors)
            .HasForeignKey(fm => fm.FileWordId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<FileWordMonitor>()
            .HasOne(fm => fm.MonitorDevice)
            .WithMany(m => m.FileWordMonitors)
            .HasForeignKey(fm => fm.MonitorDeviceId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion

        #region PurchaseProposalForm
        modelBuilder.Entity<PurchaseProposalForm>()
            .HasOne(e => e.Department)
            .WithMany()
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PurchaseProposalForm>()
            .HasOne(e => e.ProposalStaff)
            .WithMany()
            .HasForeignKey(e => e.ProposalStaffId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PurchaseProposalForm>()
            .HasOne(e => e.ApprovalStaff)
            .WithMany()
            .HasForeignKey(e => e.ApprovalStaffId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PurchaseProposalForm>()
            .HasOne(e => e.ApprovalProfileStaff)
            .WithMany()
            .HasForeignKey(e => e.ApprovalProfileStaffId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PurchaseProposalForm>()
            .HasMany(e => e.Details)
            .WithOne(e => e.PurchaseProposalForm)
            .HasForeignKey(e => e.PurchaseProposalFormId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion
        #region PurchaseProposalFormDetail

        modelBuilder.Entity<PurchaseProposalFormDetail>()
            .HasOne(e => e.EquipmentGroup)
            .WithMany()
            .HasForeignKey(e => e.EquipmentGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PurchaseProposalFormDetail>()
            .HasOne(e => e.MaterialGroup)
            .WithMany()
            .HasForeignKey(e => e.MaterialGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PurchaseProposalFormDetail>()
            .HasOne(e => e.ConsumableMaterialGroup)
            .WithMany()
            .HasForeignKey(e => e.ConsumableMaterialGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PurchaseProposalFormDetail>()
            .HasOne(e => e.ExpenseGroup)
            .WithMany()
            .HasForeignKey(e => e.ExpenseGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PurchaseProposalFormDetail>()
            .HasOne(e => e.BiddingPackageDetail)
            .WithMany()
            .HasForeignKey(e => e.BiddingPackageDetailId)
            .OnDelete(DeleteBehavior.Restrict);

        #endregion

        #region BiddingPackage

        modelBuilder.Entity<BiddingPackage>()
            .HasMany(e => e.Details)
            .WithOne(b => b.BiddingPackage)
            .HasForeignKey(b => b.BiddingPackageId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BiddingPackageDetail>()
            .HasOne(b => b.EquipmentGroup)
            .WithMany()
            .HasForeignKey(e => e.EquipmentGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BiddingPackageDetail>()
            .HasOne(b => b.MaterialGroup)
            .WithMany()
            .HasForeignKey(e => e.MaterialGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BiddingPackageDetail>()
            .HasOne(b => b.ConsumableMaterialGroup)
            .WithMany()
            .HasForeignKey(e => e.ConsumableMaterialGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BiddingPackageDetail>()
            .HasOne(b => b.ExpenseGroup)
            .WithMany()
            .HasForeignKey(e => e.ExpenseGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        #endregion

        #region Contract

        modelBuilder.Entity<Contract>()
            .HasMany(e => e.Fundings)
            .WithOne(b => b.Contract)
            .HasForeignKey(b => b.ContractId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Contract>()
            .HasMany(e => e.Suppliers)
            .WithOne(b => b.Contract)
            .HasForeignKey(b => b.ContractId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Contract>()
            .HasMany(e => e.Details)
            .WithOne(b => b.Contract)
            .HasForeignKey(b => b.ContractId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Contract>()
            .HasMany(e => e.LiquidationContracts)
            .WithOne(b => b.Contract)
            .HasForeignKey(b => b.ContractId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Contract>()
            .HasMany(e => e.Invoices)
            .WithOne(b => b.Contract)
            .HasForeignKey(b => b.ContractId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Contract>()
            .HasMany(e => e.PaymentRequests)
            .WithOne(b => b.Contract)
            .HasForeignKey(b => b.ContractId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Contract>()
            .HasMany(e => e.AdvancePaymentRequests)
            .WithOne(b => b.Contract)
            .HasForeignKey(b => b.ContractId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Contract>()
            .HasMany(e => e.Acceptances)
            .WithOne(b => b.Contract)
            .HasForeignKey(b => b.ContractId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Contract>()
           .HasOne(e => e.PartnerType)
           .WithMany()
           .HasForeignKey(e => e.PartnerTypeId)
           .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Contract>()
            .HasOne(e => e.Type)
            .WithMany()
            .HasForeignKey(e => e.TypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Contract>()
            .HasOne(e => e.Status)
            .WithMany()
            .HasForeignKey(e => e.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Contract>()
            .HasOne(e => e.SupplierBankAccount)
            .WithMany()
            .HasForeignKey(e => e.SupplierBankAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        #endregion

        #region Invoice
        modelBuilder.Entity<Invoice>()
            .HasMany(e => e.Details)
            .WithOne(b => b.Invoice)
            .HasForeignKey(b => b.InvoiceId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Invoice>()
            .HasMany(e => e.PaymentRequestInvoices)
            .WithOne(b => b.Invoice)
            .HasForeignKey(b => b.InvoiceId)
            .OnDelete(DeleteBehavior.Restrict);

        #endregion
        #region PaymentRequest
        modelBuilder.Entity<PaymentRequest>()
            .HasMany(e => e.PaymentRequestInvoices)
            .WithOne(b => b.PaymentRequest)
            .HasForeignKey(b => b.PaymentRequestId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion
        #region LiquidationContract
        modelBuilder.Entity<LiquidationContract>()
            .HasMany(e => e.Details)
            .WithOne(b => b.LiquidationContract)
            .HasForeignKey(b => b.LiquidationContractId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LiquidationContract>()
            .HasOne(x => x.Contract)
            .WithMany(c => c.LiquidationContracts)
            .HasForeignKey(x => x.ContractId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion

        #region Acceptance
        modelBuilder.Entity<Acceptance>()
            .HasMany(e => e.Details)
            .WithOne(b => b.Acceptance)
            .HasForeignKey(b => b.AcceptanceId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Acceptance>()
            .HasOne(x => x.Contract)
            .WithMany(c => c.Acceptances)
            .HasForeignKey(x => x.ContractId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion

        #region AdvancePaymentRequest

        modelBuilder.Entity<AdvancePaymentRequest>()
           .HasOne(e => e.Requester)
           .WithMany()
           .HasForeignKey(e => e.RequesterId)
           .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AdvancePaymentRequest>()
           .HasOne(e => e.SupplierBankAccount)
           .WithMany()
           .HasForeignKey(e => e.SupplierBankAccountId)
           .OnDelete(DeleteBehavior.Restrict);

        #endregion

        #region BiddingPackageDetail <=> ContractDetail (1 - 1)
        modelBuilder.Entity<ContractDetail>()
            .HasOne(cd => cd.BiddingPackageDetail)
            .WithOne(bpd => bpd.ContractDetail)
            .HasForeignKey<ContractDetail>(cd => cd.BiddingPackageDetailId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion
        #region ContractDetail <=> AcceptanceDetail (1 - 1)
        modelBuilder.Entity<AcceptanceDetail>()
            .HasOne(ad => ad.ContractDetail)
            .WithOne(cd => cd.AcceptanceDetail)
            .HasForeignKey<AcceptanceDetail>(ad => ad.ContractDetailId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion
        #region ContractDetail <=> LiquidationContractDetail (1 - 1)
        modelBuilder.Entity<LiquidationContractDetail>()
            .HasOne(ld => ld.ContractDetail)
            .WithOne(cd => cd.LiquidationContractDetail)
            .HasForeignKey<LiquidationContractDetail>(ld => ld.ContractDetailId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var modifiedEntities = ChangeTracker.Entries()
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .ToList();
        foreach (var auditLog in modifiedEntities.Select(modifiedEntity => new AuditLog
                 {
                     UserId = _userId,
                     EntityName = modifiedEntity.Entity.GetType().Name,
                     Action = modifiedEntity.State.ToString(),
                     Timestamp = DateTime.Now,
                     Changes = GetChanges(modifiedEntity)
                 }))
        {
            AuditLogs.Add(auditLog);
        }
        return base.SaveChangesAsync(cancellationToken);
    }

    private static string GetChanges(EntityEntry entity)
    {
        var changes = new StringBuilder();
        foreach (var property in entity.OriginalValues.Properties)
        {
            var originalValue = entity.OriginalValues[property];
            var currentValue = entity.CurrentValues[property];
            if (!Equals(originalValue, currentValue))
            {
                changes.AppendLine($"{property.Name}: From '{originalValue}' to '{currentValue}'");
            }
        }
        return changes.ToString();
    }
}
