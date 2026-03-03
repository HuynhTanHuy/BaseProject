using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.BiddingPackages;
using MDM.BVCR.Core.Repositories;
using MDM.BVCR.Services;
using MDM.BVCR.Services.AuditLogs;
using MDM.BVCR.Services.BiddingPackages;
using MDM.BVCR.Services.Contracts;
using MDM.BVCR.Services.Contracts.Acceptances;
using MDM.BVCR.Services.Contracts.ContractFundings;
using MDM.BVCR.Services.Contracts.ContractSuppliers;
using MDM.BVCR.Services.Contracts.Detail;
using MDM.BVCR.Services.Contracts.LiquidationContracts;
using MDM.BVCR.Services.Dashboards.Equipments;
using MDM.BVCR.Services.Dashboards.Lifecycles;
using MDM.BVCR.Services.Dashboards.Storages;
using MDM.BVCR.Services.DataUpdate;
using MDM.BVCR.Services.Equipments;
using MDM.BVCR.Services.Equipments.Checklists;
using MDM.BVCR.Services.Equipments.ConsumableMaterialGroups;
using MDM.BVCR.Services.Equipments.ConsumableMaterials;
using MDM.BVCR.Services.Equipments.EquipmentChecklists;
using MDM.BVCR.Services.Equipments.EquipmentGroups;
using MDM.BVCR.Services.Equipments.EquipmentManagements;
using MDM.BVCR.Services.Equipments.EquipmentTypes;
using MDM.BVCR.Services.Equipments.FormingMethods;
using MDM.BVCR.Services.Equipments.FundingSources;
using MDM.BVCR.Services.Equipments.GMDN;
using MDM.BVCR.Services.Equipments.LendingUnits;
using MDM.BVCR.Services.Equipments.MaterialGroups;
using MDM.BVCR.Services.Equipments.MaterialManagements;
using MDM.BVCR.Services.Equipments.Materials;
using MDM.BVCR.Services.Equipments.UsageLayouts;
using MDM.BVCR.Services.Expenses.ExpenseGroups;
using MDM.BVCR.Services.ExportFile;
using MDM.BVCR.Services.ExportFile.GoodsDeliveryNotes;
using MDM.BVCR.Services.ExportFile.GoodsReviceNotes;
using MDM.BVCR.Services.ExportFile.RepairsNotes;
using MDM.BVCR.Services.ExportFile.ReturnAssetNotes;
using MDM.BVCR.Services.Files;
using MDM.BVCR.Services.Hospitals;
using MDM.BVCR.Services.Hospitals.Departments;
using MDM.BVCR.Services.Hospitals.Groups;
using MDM.BVCR.Services.Hospitals.Positions;
using MDM.BVCR.Services.Hospitals.Staffs;
using MDM.BVCR.Services.Identity.Claims;
using MDM.BVCR.Services.Identity.Roles;
using MDM.BVCR.Services.Lifecycles;
using MDM.BVCR.Services.Lifecycles.EquipmentMovings;
using MDM.BVCR.Services.Lifecycles.InspectionHits;
using MDM.BVCR.Services.Lifecycles.InspectionUnits;
using MDM.BVCR.Services.Lifecycles.MaintenanceHitChecklists;
using MDM.BVCR.Services.Lifecycles.MaintenanceHits;
using MDM.BVCR.Services.Lifecycles.MaintenanceUnits;
using MDM.BVCR.Services.Lifecycles.PlanningMaterials;
using MDM.BVCR.Services.Lifecycles.RepairHits;
using MDM.BVCR.Services.Lifecycles.RepairPlannings;
using MDM.BVCR.Services.Lifecycles.RepairRequests;
using MDM.BVCR.Services.Lifecycles.RepairUnits;
using MDM.BVCR.Services.Lifecycles.WarrantyHits;
using MDM.BVCR.Services.Lifecycles.WarrantyUnits;
using MDM.BVCR.Services.Menus;
using MDM.BVCR.Services.Notifications.SeenNotifications;
using MDM.BVCR.Services.Patients;
using MDM.BVCR.Services.Patients.PatientAssignedServices;
using MDM.BVCR.Services.Patients.PatientServiceEquipments;
using MDM.BVCR.Services.Patients.PatientTypes;
using MDM.BVCR.Services.Patients.ResultTemplates;
using MDM.BVCR.Services.Patients.ServiceGroups;
using MDM.BVCR.Services.Patients.Services;
using MDM.BVCR.Services.Patients.ServiceTypes;
using MDM.BVCR.Services.Payments;
using MDM.BVCR.Services.Payments.AdvancePayments;
using MDM.BVCR.Services.Payments.Invoices;
using MDM.BVCR.Services.Storages;
using MDM.BVCR.Services.Storages.GoodsDeliveryNoteConsumableMaterials;
using MDM.BVCR.Services.Storages.GoodsDeliveryNoteEquipments;
using MDM.BVCR.Services.Storages.GoodsDeliveryNoteMaterials;
using MDM.BVCR.Services.Storages.GoodsDeliveryNotes;
using MDM.BVCR.Services.Storages.GoodsDeliveryNoteTypes;
using MDM.BVCR.Services.Storages.GoodsReceivedNoteConsumableMaterials;
using MDM.BVCR.Services.Storages.GoodsReceivedNoteEquipments;
using MDM.BVCR.Services.Storages.GoodsReceivedNoteMaterials;
using MDM.BVCR.Services.Storages.GoodsReceivedNotes;
using MDM.BVCR.Services.Storages.GoodsReceivedNoteTypes;
using MDM.BVCR.Services.Storages.InventoryDepartments;
using MDM.BVCR.Services.Storages.InventoryEquipments;
using MDM.BVCR.Services.Storages.InventoryEquipmentStatuses;
using MDM.BVCR.Services.Storages.InventorySchedules;
using MDM.BVCR.Services.Storages.LiquidationEquipments;
using MDM.BVCR.Services.Storages.Liquidations;
using MDM.BVCR.Services.Storages.LiquidationTypes;
using MDM.BVCR.Services.Storages.PurchaseProposalForms;
using MDM.BVCR.Services.Suppliers;
using MDM.BVCR.Services.Suppliers.Banks;
using MDM.BVCR.Services.Suppliers.Places;
using MDM.BVCR.Services.Suppliers.SupplierLegals;
using MDM.BVCR.Services.Contracts.ContractTypes;
using MDM.BVCR.Services.Contracts.ContractStatus;
using MDM.BVCR.Services.Contracts.PartnerTypes;
using MDM.BVCR.Services.BiddingPackages.BiddingPackageDetails;
using MDM.BVCR.Services.ExportFile.PaymentRequests;
using MDM.BVCR.Services.ExportFile.AdvancePaymentRequests;
using MDM.BVCR.Services.ExportFile.LiquidationContracts;
using MDM.BVCR.Services.ExportFile.Acceptances;

namespace MDM.BVCR.StartupConfig
{
    public static class DependencyInjectionSetUp
    {
        public static void AddDependencyInjectionSetUp(this IServiceCollection services)
        {
            if (services == null)
            {
                throw new ArgumentException(null, nameof(services));
            }

            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IMDMBaseService, MDMBaseService>();
            services.AddScoped<IUploadFileService, UploadFileService>();
            services.AddScoped<IAuditLogService, AuditLogService>();
            //services.AddScoped<ICacheService, CacheService>();
            services.AddScoped<IMenuService, MenuService>();

            #region Hospital

            services.AddScoped<IHospitalService, HospitalService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<IGroupService, GroupService>();
            services.AddScoped<IStaffService, StaffService>();
            services.AddScoped<IPositionService, PositionService>();

            #endregion

            #region Role

            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IClaimService, ClaimService>();

            #endregion

            #region Supplier

            services.AddScoped<ISupplierService, SupplierService>();
            services.AddScoped<IPlaceService, PlaceService>();
            services.AddScoped<IBankService, BankService>();
            services.AddScoped<ISupplierBankAccountService, SupplierBankAccountService>();
            services.AddScoped<ISupplierLegalService, SupplierLegalService>();

            #endregion

            #region Contract
            services.AddScoped<IContractService, ContractService>();
            services.AddScoped<IContractTypeService, ContractTypeService>();
            services.AddScoped<IContractStatusService, ContractStatusService>();
            services.AddScoped<IPartnerTypeService, PartnerTypeService>();
            services.AddScoped<IContractFundingService, ContractFundingService>();
            services.AddScoped<IContractSupplierService, ContractSupplierService>();
            services.AddScoped<IContractDetailService, ContractDetailService>();
            services.AddScoped<ILiquidationContractService, LiquidationContractService>();
            services.AddScoped<ILiquidationContractDetailService, LiquidationContractDetailService>();
            services.AddScoped<IAcceptanceService, AcceptanceService>();
            services.AddScoped<IAcceptanceDetailService, AcceptanceDetailService>();
            #endregion

            #region Payment
            services.AddScoped<IPaymentMethodService, PaymentMethodService>();
            services.AddScoped<IPaymentRequestService, PaymentRequestService>();
            services.AddScoped<IPaymentRequestInvoiceService, PaymentRequestInvoiceService>();
            services.AddScoped<IInvoiceService, InvoiceService>();
            services.AddScoped<IInvoiceDetailService, InvoiceDetailService>();
            services.AddScoped<IAdvancePaymentRequestService, AdvancePaymentRequestService>();

            #endregion

            #region Equipment

            services.AddScoped<IEquipmentGroupService, EquipmentGroupService>();
            services.AddScoped<IEquipmentTypeService, EquipmentTypeService>();
            services.AddScoped<IEquipmentGroupService, EquipmentGroupService>();
            services.AddScoped<IFormingMethodService, FormingMethodService>();
            services.AddScoped<IUsageLayoutService, UsageLayoutService>();
            services.AddScoped<IFundingSourceService, FundingSourceService>();
            services.AddScoped<IChecklistService, ChecklistService>();
            services.AddScoped<IEquipmentService, EquipmentService>();
            services.AddScoped<IEquipmentChecklistService, EquipmentChecklistService>();
            services.AddScoped<IEquipmentManagementService, EquipmentManagementService>();
            services.AddScoped<IMaterialGroupService, MaterialGroupService>();
            services.AddScoped<IMaterialService, MaterialService>();
            services.AddScoped<IMaterialManagementService, MaterialManagementService>();
            services.AddScoped<IConsumableMaterialGroupService, ConsumableMaterialGroupService>();
            services.AddScoped<IConsumableMaterialService, ConsumableMaterialService>();
            services.AddScoped<ILendingUnitService, LendingUnitService>();

            #endregion

            #region Storage

            services.AddScoped<IStorageService, StorageService>();
            services.AddScoped<IPurchaseProposalFormService, PurchaseProposalFormService>();
            services.AddScoped<IGoodsReceivedNoteService, GoodsReceivedNoteService>();
            services.AddScoped<IGoodsReceivedNoteTypeService, GoodsReceivedNoteTypeService>();
            services.AddScoped<IGoodsReceivedNoteEquipmentService, GoodsReceivedNoteEquipmentService>();
            services.AddScoped<IGoodsReceivedNoteMaterialService, GoodsReceivedNoteMaterialService>();
            services.AddScoped<IGoodsReceivedNoteConsumableMaterialService, GoodsReceivedNoteConsumableMaterialService>();
            services.AddScoped<IGoodsDeliveryNoteTypeService, GoodsDeliveryNoteTypeService>();
            services.AddScoped<IGoodsDeliveryNoteService, GoodsDeliveryNoteService>();
            services.AddScoped<IGoodsDeliveryNoteEquipmentService, GoodsDeliveryNoteEquipmentService>();
            services.AddScoped<IGoodsDeliveryNoteMaterialService, GoodsDeliveryNoteMaterialService>();
            services.AddScoped<IGoodsDeliveryNoteConsumableMaterialService, GoodsDeliveryNoteConsumableMaterialService>();
            services.AddScoped<ILiquidationTypeService, LiquidationTypeService>();
            services.AddScoped<ILiquidationService, LiquidationService>();
            services.AddScoped<ILiquidationEquipmentService, LiquidationEquipmentService>();
            services.AddScoped<IInventoryScheduleService, InventoryScheduleService>();
            services.AddScoped<IInventoryDepartmentService, InventoryDepartmentService>();
            services.AddScoped<IInventoryEquipmentService, InventoryEquipmentService>();
            services.AddScoped<IInventoryEquipmentStatusService, InventoryEquipmentStatusService>();

            #endregion

            #region Lifecycle

            services.AddScoped<IWarrantyUnitService, WarrantyUnitService>();
            services.AddScoped<IWarrantyHitService, WarrantyHitService>();
            services.AddScoped<IMaintenanceUnitService, MaintenanceUnitService>();
            services.AddScoped<IMaintenanceHitService, MaintenanceHitService>();
            services.AddScoped<IMaintenanceHitChecklistService, MaintenanceHitChecklistService>();
            services.AddScoped<IInspectionUnitService, InspectionUnitService>();
            services.AddScoped<IInspectionHitService, InspectionHitService>();
            services.AddScoped<IRepairUnitService, RepairUnitService>();
            services.AddScoped<IRepairRequestService, RepairRequestService>();
            services.AddScoped<IRepairPlanningService, RepairPlanningService>();
            services.AddScoped<IPlanningMaterialService, PlanningMaterialService>();
            services.AddScoped<IEquipmentMovingService, EquipmentMovingService>();
            services.AddScoped<IRepairHitService, RepairHitService>();
            services.AddScoped<ILifecycleService, LifecycleService>();

            #endregion

            #region Patient

            services.AddScoped<IServiceGroupService, ServiceGroupService>();
            services.AddScoped<IServiceTypeService, ServiceTypeService>();
            services.AddScoped<IResultTemplateService, ResultTemplateService>();
            services.AddScoped<IServiceService, ServiceService>();
            services.AddScoped<IPatientTypeService, PatientTypeService>();
            services.AddScoped<IPatientService, PatientService>();
            services.AddScoped<IPatientAssignedServiceService, PatientAssignedServiceService>();
            services.AddScoped<IPatientServiceEquipmentService, PatientServiceEquipmentService>();

            #endregion

            #region Notification

            services.AddScoped<ISeenNotificationService, SeenNotificationService>();

            #endregion

            #region DataUpdate

            services.AddScoped<IDataUpdateService, DataUpdateService>();

            #endregion

            #region Dashboard
            services.AddScoped<IEquipmentDashboardService, EquipmentDashboardService>();
            services.AddScoped<ILifecycleDashboardService, LifecycleDashboardService>();
            services.AddScoped<IStorageDashboardService, StorageDashboardService>();

            #endregion

            #region Export
            services.AddScoped<IExportFileGoodsDeliveryNotesService, ExportFileGoodsDeliveryNotesService>();
            services.AddScoped<IExportFileGoodsReviceNotesService, ExportFileGoodsReviceNotesService>();
            services.AddScoped<IExportFileRepairsNotesService, ExportFileRepairsNotesService>();
            services.AddScoped<IExportFileReturnAssetNotesService, ExportFileReturnAssetNotesService>();
            services.AddScoped<IExportFilePaymentRequestsService, ExportFilePaymentRequestsService>();
            services.AddScoped<IExportFileAdvancePaymentRequestsService, ExportFileAdvancePaymentRequestsService>();
            services.AddScoped<IExportFileLiquidationContractsService, ExportFileLiquidationContractsService>();
            services.AddScoped<IExportFileAcceptancesService, ExportFileAcceptancesService>();

            services.AddScoped<ExportFileListService>();
            #endregion

            #region Expense
            services.AddScoped<IExpenseGroupService, ExpenseGroupService>();
            #endregion

            #region BiddingPackage

            services.AddScoped<IBiddingPackageService, BiddingPackageService>();
            services.AddScoped<IBiddingPackageDetailService, BiddingPackageDetailService>();

            #endregion

            #region GMDN
            services.AddScoped<IEquipmentGMDNService, EquipmentGMDNService>();
        

            #endregion
        }
    }
}
