using MDM.BVCR.Domain.ViewModels.AuditLogs;
using MDM.BVCR.Domain.ViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Files;
using MDM.BVCR.Domain.ViewModels.Hospitals;
using MDM.BVCR.Domain.ViewModels.Identity;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Menus;
using MDM.BVCR.Domain.ViewModels.Notifications;
using MDM.BVCR.Domain.ViewModels.Patients;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Suppliers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using System.Linq.Expressions;
using System.Reflection.Emit;
using MDM.BVCR.Domain.ViewModels.Expenses;
using MDM.BVCR.Domain.ViewModels.BiddingPackages;
using MDM.BVCR.Domain.ViewModels.Suppliers.SupplierLegals;
using MDM.BVCR.Core.Models.Suppliers.ViewModels;
using MDM.BVCR.Domain.ViewModels.GMDN;
using MDM.BVCR.Domain.ViewModels.Contracts;
using MDM.BVCR.Domain.ViewModels.Contracts.LiquidationContracts;
using MDM.BVCR.Domain.ViewModels.Contracts.Acceptances;
using MDM.BVCR.Domain.ViewModels.Payments;
using MDM.BVCR.Domain.ViewModels.Payments.Invoices;
using MDM.BVCR.Domain.ViewModels.Payments.AdvancePayments;

namespace MDM.BVCR.StartupConfig
{
    public static class EdmModelOdata
    {
        public static IEdmModel GetEdmModel()
        {
            var edmBuilder = new ODataConventionModelBuilder
            {
                Namespace = "ODataFunction"
            };

            edmBuilder.EntitySet<AuditLogViewModel>("AuditLogs");
            edmBuilder.EntitySet<UploadFileViewModel>("UploadFiles");
            edmBuilder.EntitySet<MenuViewModel>("Menus");
            edmBuilder.EntitySet<ApplicationUserViewModel>("Users");
            
            #region Hospital

            edmBuilder.EntitySet<HospitalViewModel>("Hospitals");
            edmBuilder.EntitySet<DepartmentViewModel>("Departments");
            edmBuilder.EntitySet<GroupViewModel>("Groups");
            edmBuilder.EntitySet<StaffViewModel>("Staffs");
            edmBuilder.EntityType<StaffViewModel>().Function("UpdateInfo").Returns<bool>();
            edmBuilder.EntitySet<PositionViewModel>("Positions");

            #endregion

            #region Role

            edmBuilder.EntityType<ApplicationUserViewModel>().Function("GetRoles").ReturnsFromEntitySet<RoleViewModel>("Roles");
            edmBuilder.EntityType<ApplicationUserViewModel>().Function("UpdateRoles").Returns<bool>();
            edmBuilder.EntitySet<RoleViewModel>("Roles");
            edmBuilder.EntityType<RoleViewModel>().Function("AddMenus").Returns<bool>();
            edmBuilder.EntityType<MenuViewModel>().Collection.Function("GetByRole").ReturnsCollectionFromEntitySet<MenuViewModel>("Menus");
            edmBuilder.EntitySet<MenuViewModel>("Menus");
            edmBuilder.EntitySet<ClaimViewModel>("RoleClaims");

            #endregion

            #region Supplier

            edmBuilder.EntitySet<SupplierLegalViewModel>("SupplierLegals");
            edmBuilder.EntitySet<SupplierViewModel>("Suppliers");
            edmBuilder.EntitySet<PlaceViewModel>("Places");
            edmBuilder.EntitySet<BankViewModel>("Banks");
            edmBuilder.EntitySet<SupplierBankAccountViewModel>("SupplierBankAccounts");

            #endregion

            #region Equipment

            edmBuilder.EntitySet<EquipmentGMDNViewModel>("EquipmentGMDNs");
            edmBuilder.EntitySet<EquipmentGroupViewModel>("EquipmentGroups");
            edmBuilder.EntitySet<EquipmentTypeViewModel>("EquipmentTypes");
            edmBuilder.EntitySet<FormingMethodViewModel>("FormingMethods");
            edmBuilder.EntitySet<UsageLayoutViewModel>("UsageLayouts");
            edmBuilder.EntitySet<FundingSourceViewModel>("FundingSources");
            edmBuilder.EntitySet<ChecklistViewModel>("Checklists");
            edmBuilder.EntitySet<EquipmentViewModel>("Equipments");
            edmBuilder.EntityType<EquipmentViewModel>().Function("GetLifecycles").ReturnsCollectionFromEntitySet<LifecycleViewModel>("Lifecycles");
            edmBuilder.EntityType<EquipmentViewModel>().Function("GetInventories").ReturnsCollectionFromEntitySet<InventoryEquipmentStatusViewModel>("InventoryEquipmentStatuses");
            edmBuilder.EntitySet<EquipmentChecklistViewModel>("EquipmentChecklists");
            edmBuilder.EntitySet<EquipmentManagementViewModel>("EquipmentManagements");
            edmBuilder.EntitySet<MaterialGroupViewModel>("MaterialGroups");
            edmBuilder.EntitySet<MaterialViewModel>("Materials");
            edmBuilder.EntitySet<MaterialManagementViewModel>("MaterialManagements");
            edmBuilder.EntitySet<ConsumableMaterialGroupViewModel>("ConsumableMaterialGroups");
            edmBuilder.EntitySet<ConsumableMaterialViewModel>("ConsumableMaterials");
            edmBuilder.EntitySet<LendingUnitViewModel>("LendingUnits");

            #endregion

            #region Storage

            edmBuilder.EntitySet<StorageViewModel>("Storages");
            edmBuilder.EntitySet<PurchaseProposalFormViewModel>("PurchaseProposalForms");
            edmBuilder.EntityType<PurchaseProposalFormViewModel>().Function("TTBYTApprove").Returns<bool>();
            edmBuilder.EntityType<PurchaseProposalFormViewModel>().Function("HospitalLeaderApprove").Returns<bool>();
            edmBuilder.EntityType<PurchaseProposalFormViewModel>().Function("Assign").Returns<bool>();
            edmBuilder.EntityType<PurchaseProposalFormViewModel>().Function("TTKTApproveDocument").Returns<bool>();
            edmBuilder.EntityType<PurchaseProposalFormViewModel>().Function("TTBYTLeaderApproveDocument").Returns<bool>();
            edmBuilder.EntityType<PurchaseProposalFormViewModel>().Function("HospitalLeaderApproveDocument").Returns<bool>();
            edmBuilder.EntityType<PurchaseProposalFormViewModel>().Function("UpdateBiddingContractStatus").Returns<bool>();
            edmBuilder.EntitySet<GoodsReceivedNoteViewModel>("GoodsReceivedNotes");
            edmBuilder.EntitySet<GoodsReceivedNoteTypeViewModel>("GoodsReceivedNoteTypes");
            edmBuilder.EntityType<GoodsReceivedNoteViewModel>().Function("Approve").Returns<bool>();
            edmBuilder.EntityType<GoodsReceivedNoteViewModel>().Function("Handover").Returns<bool>();
            edmBuilder.EntitySet<GoodsReceivedNoteEquipmentViewModel>("GoodsReceivedNoteEquipments");
            edmBuilder.EntitySet<GoodsReceivedNoteMaterialViewModel>("GoodsReceivedNoteMaterials");
            edmBuilder.EntitySet<GoodsReceivedNoteConsumableMaterialViewModel>("GoodsReceivedNoteConsumableMaterials");
            edmBuilder.EntitySet<GoodsDeliveryNoteViewModel>("GoodsDeliveryNotes");
            edmBuilder.EntitySet<GoodsDeliveryNoteTypeViewModel>("GoodsDeliveryNoteTypes");
            edmBuilder.EntityType<GoodsDeliveryNoteViewModel>().Function("Approve").Returns<bool>();
            edmBuilder.EntityType<GoodsDeliveryNoteViewModel>().Function("Handover").Returns<bool>();
            edmBuilder.EntitySet<GoodsDeliveryNoteEquipmentViewModel>("GoodsDeliveryNoteEquipments");
            edmBuilder.EntitySet<GoodsDeliveryNoteMaterialViewModel>("GoodsDeliveryNoteMaterials");
            edmBuilder.EntitySet<GoodsDeliveryNoteConsumableMaterialViewModel>("GoodsDeliveryNoteConsumableMaterials");
            edmBuilder.EntitySet<InventoryScheduleViewModel>("InventorySchedules");
            edmBuilder.EntityType<InventoryScheduleViewModel>().Function("Approve").Returns<bool>();
            edmBuilder.EntityType<InventoryScheduleViewModel>().Function("InProgress").Returns<bool>();
            edmBuilder.EntitySet<InventoryDepartmentViewModel>("InventoryDepartments");
            edmBuilder.EntitySet<InventoryEquipmentViewModel>("InventoryEquipments");
            edmBuilder.EntitySet<InventoryEquipmentStatusViewModel>("InventoryEquipmentStatuses");
            edmBuilder.EntitySet<LiquidationTypeViewModel>("LiquidationTypes");
            edmBuilder.EntitySet<LiquidationViewModel>("Liquidations");
            edmBuilder.EntityType<LiquidationViewModel>().Function("UpdateStatus").Returns<bool>();
            edmBuilder.EntityType<LiquidationViewModel>().Function("Liquidate").Returns<bool>();
            edmBuilder.EntityType<LiquidationViewModel>().Function("HandOver").Returns<bool>();
            edmBuilder.EntitySet<LiquidationEquipmentViewModel>("LiquidationEquipments");

            #endregion

            #region Lifecycle

            edmBuilder.EntitySet<WarrantyUnitViewModel>("WarrantyUnits");
            edmBuilder.EntitySet<MaintenanceUnitViewModel>("MaintenanceUnits");
            edmBuilder.EntitySet<InspectionUnitViewModel>("InspectionUnits");
            edmBuilder.EntitySet<WarrantyHitViewModel>("WarrantyHits");
            edmBuilder.EntitySet<MaintenanceHitViewModel>("MaintenanceHits");
            edmBuilder.EntitySet<MaintenanceHitChecklistViewModel>("MaintenanceHitChecklists");
            edmBuilder.EntityType<MaintenanceHitViewModel>().Function("DepartmentConfirm").Returns<bool>();
            edmBuilder.EntityType<MaintenanceHitViewModel>().Function("Complete").Returns<bool>();
            edmBuilder.EntityType<MaintenanceHitViewModel>().Function("Check").Returns<bool>();
            edmBuilder.EntitySet<InspectionHitViewModel>("InspectionHits");
            edmBuilder.EntityType<InspectionHitViewModel>().Function("DepartmentConfirm").Returns<bool>();
            edmBuilder.EntityType<InspectionHitViewModel>().Function("Complete").Returns<bool>();
            edmBuilder.EntitySet<RepairUnitViewModel>("RepairUnits");
            edmBuilder.EntitySet<RepairRequestViewModel>("RepairRequests");
            edmBuilder.EntityType<RepairRequestViewModel>().Function("Receive").Returns<bool>();
            edmBuilder.EntityType<RepairRequestViewModel>().Function("Assign").Returns<bool>();
            edmBuilder.EntityType<RepairRequestViewModel>().Function("Survey").Returns<bool>();
            edmBuilder.EntityType<RepairRequestViewModel>().Function("ApproveReview").Returns<bool>();
            edmBuilder.EntitySet<RepairHitViewModel>("RepairHits");
            edmBuilder.EntityType<RepairHitViewModel>().Function("DepartmentConfirm").Returns<bool>();
            edmBuilder.EntityType<RepairHitViewModel>().Function("Complete").Returns<bool>();
            edmBuilder.EntitySet<RepairPlanningViewModel>("RepairPlannings");
            edmBuilder.EntityType<RepairPlanningViewModel>().Function("Approve").Returns<bool>();
            edmBuilder.EntityType<RepairPlanningViewModel>().Function("CreatedPurchaseProfile").Returns<bool>();
            edmBuilder.EntitySet<EquipmentMovingViewModel>("EquipmentMovings");
            edmBuilder.EntityType<EquipmentMovingViewModel>().Function("Receive").Returns<bool>();
            edmBuilder.EntityType<EquipmentMovingViewModel>().Function("DepartmentConfirm").Returns<bool>();
            edmBuilder.EntitySet<PlanningMaterialViewModel>("PlanningMaterials");
            edmBuilder.EntitySet<LifecycleViewModel>("Lifecycles");

            #endregion

            #region Patient

            edmBuilder.EntitySet<ServiceGroupViewModel>("ServiceGroups");
            edmBuilder.EntitySet<ServiceTypeViewModel>("ServiceTypes");
            edmBuilder.EntitySet<ResultTemplateViewModel>("ResultTemplates");
            edmBuilder.EntitySet<ServiceViewModel>("Services");
            edmBuilder.EntitySet<PatientTypeViewModel>("PatientTypes");
            edmBuilder.EntitySet<PatientViewModel>("Patients");
            edmBuilder.EntitySet<PatientAssignedServiceViewModel>("PatientAssignedServices");
            edmBuilder.EntitySet<PatientServiceEquipmentViewModel>("PatientServiceEquipments");

            #endregion

            #region Notification

            edmBuilder.EntitySet<NotificationViewModel>("Notifications");
            edmBuilder.EntitySet<SeenNotificationViewModel>("SeenNotifications");
            edmBuilder.EntityType<SeenNotificationViewModel>().Function("Seen").Returns<bool>();
            edmBuilder.EntityType<SeenNotificationViewModel>().Function("Process").Returns<bool>();

            #endregion

            #region Expense

            edmBuilder.EntitySet<ExpenseGroupViewModel>("ExpenseGroups");

            #endregion

            #region BiddingPackage

            edmBuilder.EntitySet<BiddingPackageViewModel>("BiddingPackages");
            edmBuilder.EntitySet<BiddingPackageDetailViewModel>("BiddingPackageDetails");

            #endregion

            #region Contract
            edmBuilder.EntitySet<ContractViewModel>("Contracts");
            edmBuilder.EntitySet<ContractTypeViewModel>("ContractTypes");
            edmBuilder.EntitySet<ContractStatusViewModel>("ContractStatuss");
            edmBuilder.EntitySet<PartnerTypeViewModel>("PartnerTypes");
            edmBuilder.EntitySet<ContractDetailViewModel>("ContractDetails");
            edmBuilder.EntitySet<ContractFundingViewModel>("ContractFundings");
            edmBuilder.EntitySet<ContractSupplierViewModel>("ContractSuppliers");

            edmBuilder.EntitySet<LiquidationContractViewModel>("LiquidationContracts");
            edmBuilder.EntitySet<LiquidationContractDetailViewModel>("LiquidationContractDetails");
            edmBuilder.EntitySet<AcceptanceViewModel>("Acceptances");
            edmBuilder.EntitySet<AcceptanceDetailViewModel>("AcceptanceItems");
            #endregion

            #region Payment
            edmBuilder.EntitySet<PaymentMethodViewModel>("PaymentMethods");
            edmBuilder.EntitySet<PaymentRequestViewModel>("PaymentRequests");
            edmBuilder.EntitySet<PaymentRequestInvoiceViewModel>("PaymentRequestInvoices");

            edmBuilder.EntitySet<InvoiceViewModel>("Invoices");
            edmBuilder.EntitySet<InvoiceDetailViewModel>("InvoiceDetails");

            edmBuilder.EntitySet<AdvancePaymentRequestViewModel>("AdvancePaymentRequests");
            #endregion

            return edmBuilder.GetEdmModel();
        }
    }
}
