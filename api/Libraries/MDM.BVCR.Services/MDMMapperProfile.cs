using AutoMapper;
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
using MDM.BVCR.Core.Models.Suppliers.ViewModels;
using MDM.BVCR.Domain.PostViewModels.BiddingPackages;
using MDM.BVCR.Domain.PostViewModels.Contracts;
using MDM.BVCR.Domain.PostViewModels.Contracts.Acceptances;
using MDM.BVCR.Domain.PostViewModels.Contracts.LiquidationContracts;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.PostViewModels.Expenses;
using MDM.BVCR.Domain.PostViewModels.Files;
using MDM.BVCR.Domain.PostViewModels.Hospitals;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.PostViewModels.Menus;
using MDM.BVCR.Domain.PostViewModels.Notifications;
using MDM.BVCR.Domain.PostViewModels.Patients;
using MDM.BVCR.Domain.PostViewModels.Payments;
using MDM.BVCR.Domain.PostViewModels.Payments.AdvancePayments;
using MDM.BVCR.Domain.PostViewModels.Payments.Invoices;
using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.PostViewModels.Suppliers;
using MDM.BVCR.Domain.PostViewModels.Suppliers.SupplierLegals;
using MDM.BVCR.Domain.ViewModels.AuditLogs;
using MDM.BVCR.Domain.ViewModels.BiddingPackages;
using MDM.BVCR.Domain.ViewModels.Contracts;
using MDM.BVCR.Domain.ViewModels.Contracts.Acceptances;
using MDM.BVCR.Domain.ViewModels.Contracts.LiquidationContracts;
using MDM.BVCR.Domain.ViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Expenses;
using MDM.BVCR.Domain.ViewModels.Files;
using MDM.BVCR.Domain.ViewModels.GMDN;
using MDM.BVCR.Domain.ViewModels.Hospitals;
using MDM.BVCR.Domain.ViewModels.Identity;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Menus;
using MDM.BVCR.Domain.ViewModels.Monitor;
using MDM.BVCR.Domain.ViewModels.Notifications;
using MDM.BVCR.Domain.ViewModels.Patients;
using MDM.BVCR.Domain.ViewModels.Payments;
using MDM.BVCR.Domain.ViewModels.Payments.AdvancePayments;
using MDM.BVCR.Domain.ViewModels.Payments.Invoices;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Suppliers;
using MDM.BVCR.Domain.ViewModels.Suppliers.SupplierLegals;
using MDM.BVCR.Services.Resolvers;
using MDM.BVCR.Utility.Enums.Files;
using MDM.BVCR.Utility.Enums.Lifecycles;
using Xceed.Document.NET;

namespace MDM.BVCR.Services;

public class MDMMapperProfile : Profile
{
    public MDMMapperProfile()
    {
        CreateMap<ApplicationUser, ApplicationUserViewModel>();

        CreateMap<AspNetRole, RoleViewModel>()
            .ForMember(dest => dest.Menus, opt => opt.MapFrom(src =>
                src.Menus.Select(m => m.Menu).OrderBy(c => c.Order).ToList()));

        CreateMap<AspNetRole, RolesViewModel>();

        CreateMap<Menu, MenuViewModel>()
            .ForMember(dest => dest.Children, opt => opt.MapFrom(src =>
                src.Children.OrderBy(c => c.Order).ToList()));
        CreateMap<PostMenuViewModel, Menu>();

        CreateMap<Hospital, HospitalViewModel>();
        CreateMap<PostHospitalViewModel, Hospital>();

        CreateMap<Department, DepartmentViewModel>()
            .ForMember(x => x.HospitalName, opt => opt.MapFrom(src => src.Hospital.Name));
        CreateMap<PostDepartmentViewModel, Department>();

        CreateMap<Group, GroupViewModel>();
        CreateMap<PostGroupViewModel, Group>();

        CreateMap<Position, PositionViewModel>();
        CreateMap<PostPositionViewModel, Position>();

        CreateMap<Staff, StaffViewModel>()
            .ForMember(x => x.DepartmentName, opt => opt.MapFrom(src => src.Department.Name))
            .ForMember(x => x.GroupName, opt => opt.MapFrom(src => src.Group != null ? src.Group.Name : null))
            .ForMember(x => x.PositionName, opt => opt.MapFrom(src => src.Position.Name))
            .ForMember(x => x.UserName, opt => opt.MapFrom(src => src.User.UserName))
            .ForMember(x => x.Email, opt => opt.MapFrom(src => src.User.Email))
            .ForMember(x => x.PhoneNumber, opt => opt.MapFrom(src => src.User.PhoneNumber));
        CreateMap<PostStaffViewModel, Staff>();

        CreateMap<Place, PlaceViewModel>();

        CreateMap<SupplierLegal, SupplierLegalViewModel>()
            .ForMember(x => x.SupplierName, opt => opt.MapFrom(src => src.Suppliers.FirstOrDefault(x => x.IsUsing).Name));

        CreateMap<Supplier, SupplierViewModel>()
            .ForMember(x => x.TaxCode, opt => opt.MapFrom(src => src.SupplierLegal.TaxCode))
            .ForMember(x => x.WardName, opt => opt.MapFrom(src => src.Place.WardName))
            .ForMember(x => x.ProvinceName, opt => opt.MapFrom(src => src.Place.ProvinceName));
        CreateMap<PostSupplierViewModel, Supplier>();

        CreateMap<EquipmentGroup, EquipmentGroupViewModel>();
        CreateMap<PostEquipmentGroupViewModel, EquipmentGroup>();

        CreateMap<EquipmentType, EquipmentTypeViewModel>();
        CreateMap<PostEquipmentTypeViewModel, EquipmentType>();

        CreateMap<FormingMethod, FormingMethodViewModel>();
        CreateMap<PostFormingMethodViewModel, FormingMethod>();

        CreateMap<UsageLayout, UsageLayoutViewModel>();
        CreateMap<PostUsageLayoutViewModel, UsageLayout>();

        CreateMap<FundingSource, FundingSourceViewModel>();
        CreateMap<PostFundingSourceViewModel, FundingSource>();

        CreateMap<Checklist, ChecklistViewModel>();
        CreateMap<PostChecklistViewModel, Checklist>();

        CreateMap<Equipment, EquipmentViewModel>()
            //.ForMember(x => x.BiddingPackageId, opt => opt.MapFrom(src => src.BiddingPackageItem.BiddingPackage.Id))
            //.ForMember(x => x.DecisionNumber, opt => opt.MapFrom(src => src.BiddingPackageItem.BiddingPackage.DecisionNumber))
            //.ForMember(x => x.ContractNumber, opt => opt.MapFrom(src => src.BiddingPackageItem.BiddingPackage.ContractNumber))
            //.ForMember(x => x.DecisionDate, opt => opt.MapFrom(src => src.BiddingPackageItem.BiddingPackage.DecisionDate))
            //.ForMember(x => x.ContractDate, opt => opt.MapFrom(src => src.BiddingPackageItem.BiddingPackage.ContractDate))
            //.ForMember(x => x.InvoiceNumber, opt => opt.MapFrom(src => src.BiddingPackageItem.InvoiceNumber))
            //.ForMember(x => x.InvoiceDate, opt => opt.MapFrom(src => src.BiddingPackageItem.InvoiceDate))
            .ForMember(x => x.EquipmentGroupName, opt => opt.MapFrom(src => src.EquipmentGroup.Name))
            .ForMember(x => x.EquipmentTypeName, opt => opt.MapFrom(src => src.EquipmentType.Name))
            .ForMember(x => x.FormingMethodName, opt => opt.MapFrom(src => src.FormingMethod.Name))
            .ForMember(x => x.UsageLayoutName, opt => opt.MapFrom(src => src.UsageLayout.Name))
            .ForMember(x => x.FundingSourceName, opt => opt.MapFrom(src => src.FundingSource.Name))
            .ForMember(x => x.SupplierName, opt => opt.MapFrom(src => src.Supplier.Name))
            .ForMember(x => x.Management, opt => opt.MapFrom(src => src.Managements.FirstOrDefault(x => !x.Delete && x.IsUsing)))
            .ForMember(x => x.EquipmentGMDNCode, opt => opt.MapFrom(src => src.EquipmentGMDN.Code))
            .ForMember(x => x.EquipmentGMDNName, opt => opt.MapFrom(src => src.EquipmentGMDN.Name))
            .ForMember(dest => dest.MainImagePath, opt => opt.MapFrom(src =>
    src.Files
       .Where(f => f.UploadFile.IsMain && !f.UploadFile.Delete)
       .Select(f => f.UploadFile.Path + "/" + f.UploadFile.Name)
       .FirstOrDefault()
));

        //.ForMember(x => x.PurchaseProposalForm, opt => opt.MapFrom(src => src.PurchaseProposalForm))
        //.ForMember(x => x.Managements, opt => opt.MapFrom(src => src.Managements.OrderByDescending(x => x.CreateDate)))
        //.ForMember(x => x.LegalDocuments, opt => opt.MapFrom(src => src.Files.Select(x => x.UploadFile).Where(x => !x.Delete && x.Type == UploadFileType.LegalDocument)))
        //.ForMember(x => x.TechnicalDocuments, opt => opt.MapFrom(src => src.Files.Select(x => x.UploadFile).Where(x => !x.Delete && x.Type == UploadFileType.TechnicalDocument)))
        //.ForMember(x => x.LiquidationFiles, opt => opt.MapFrom(src => src.Files.Select(x => x.UploadFile).Where(x => !x.Delete && x.Type == UploadFileType.Liquidation)))
        //.ForMember(x => x.OtherFiles, opt => opt.MapFrom(src => src.Files.Select(x => x.UploadFile).Where(x => !x.Delete && x.Type == UploadFileType.Other)))
        //.ForMember(x => x.Images, opt => opt.MapFrom(src => src.Files.Select(x => x.UploadFile).Where(x => !x.Delete && x.Type == UploadFileType.EquipmentImage)))
        //.ForMember(x => x.ErrorExpressionImages, opt => opt.MapFrom<ErrorExpressionImagesResolver>())
        //.ForMember(x => x.MainImagePath, opt => opt.MapFrom<MainImagePathResolver>());
        CreateMap<PostEquipmentViewModel, Equipment>()

        .ForMember(dest => dest.Managements, opt => opt.MapFrom(src => src.Management != null
            ? new List<PostEquipmentManagementViewModel> { src.Management }
            : new List<PostEquipmentManagementViewModel>()));

        CreateMap<UploadFile, UploadFileViewModel>()
            .ForMember(x => x.CreatorName, opt => opt.MapFrom(src => src.Creator.UserName));
        CreateMap<UploadFile, UploadFileInfoViewModel>()
            .ForMember(x => x.Uri, opt => opt.MapFrom<DocumentUriResolver>());
        CreateMap<PostUploadFileViewModel, UploadFile>();

        CreateMap<EquipmentChecklist, EquipmentChecklistViewModel>()
            .ForMember(x => x.EquipmentName, opt => opt.MapFrom(src => src.Equipment.Name))
            .ForMember(x => x.EquipmentCode, opt => opt.MapFrom(src => src.Equipment.Code))
            .ForMember(x => x.ChecklistNote, opt => opt.MapFrom(src => src.Checklist.Note))
         .ForMember(x => x.ChecklistCode, opt => opt.MapFrom(src => src.Checklist.Code))
         .ForMember(x => x.ChecklistId, opt => opt.MapFrom(src => src.ChecklistId)); ;


        CreateMap<PostEquipmentChecklistViewModel, EquipmentChecklist>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.EquipmentId, opt => opt.Ignore())

            .ForMember(dest => dest.CreateDate, opt => opt.Ignore())

            .ForMember(dest => dest.CreatorId, opt => opt.Ignore())
            .ForMember(dest => dest.UpdateDate, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatorId, opt => opt.Ignore())
            .ForMember(dest => dest.Delete, opt => opt.Ignore());


        CreateMap<EquipmentManagement, EquipmentManagementViewModel>()
            .ForMember(x => x.EquipmentName, opt => opt.MapFrom(src => src.Equipment.Name))
            .ForMember(x => x.GroupName, opt => opt.MapFrom(src => src.Group.Name))
            .ForMember(x => x.ManagementName, opt => opt.MapFrom(src => src.Management.Name))
            .ForMember(x => x.DepartmentName, opt => opt.MapFrom(src => src.Department.Name))
            .ForMember(x => x.UsingStaffName, opt => opt.MapFrom(src => src.UsingStaff.Name))
            .ForMember(x => x.StorageName, opt => opt.MapFrom(src => src.Storage.Name));
        CreateMap<PostEquipmentManagementViewModel, EquipmentManagement>();

        CreateMap<MaterialGroup, MaterialGroupViewModel>();
        CreateMap<PostMaterialGroupViewModel, MaterialGroup>();

        CreateMap<Material, MaterialViewModel>()
            .ForMember(x => x.EquipmentName, opt => opt.MapFrom(src => src.Equipment.Name))
            .ForMember(x => x.MaterialGroupName, opt => opt.MapFrom(src => src.MaterialGroup.Name));
        CreateMap<PostMaterialViewModel, Material>();

        CreateMap<MaterialManagement, MaterialManagementViewModel>()
            .ForMember(x => x.MaterialName, opt => opt.MapFrom(src => src.Material.Name))
            .ForMember(x => x.GroupName, opt => opt.MapFrom(src => src.Group.Name))
            .ForMember(x => x.ManagementName, opt => opt.MapFrom(src => src.Management.Name))
            .ForMember(x => x.DepartmentName, opt => opt.MapFrom(src => src.Department.Name))
            .ForMember(x => x.UsingStaffName, opt => opt.MapFrom(src => src.UsingStaff.Name));
        CreateMap<PostMaterialManagementViewModel, MaterialManagement>();

        CreateMap<ConsumableMaterialGroup, ConsumableMaterialGroupViewModel>();
        CreateMap<PostConsumableMaterialGroupViewModel, ConsumableMaterialGroup>();

        CreateMap<ConsumableMaterial, ConsumableMaterialViewModel>()
            .ForMember(x => x.EquipmentName, opt => opt.MapFrom(src => src.Equipment.Name))
            .ForMember(x => x.SupplierName, opt => opt.MapFrom(src => src.Supplier.Name))
            .ForMember(x => x.ConsumableMaterialGroupName, opt => opt.MapFrom(src => src.ConsumableMaterialGroup.Name))
            .ForMember(x => x.GroupName, opt => opt.MapFrom(src => src.Group.Name))
            .ForMember(x => x.ManagementName, opt => opt.MapFrom(src => src.Management.Name));
        CreateMap<PostConsumableMaterialViewModel, ConsumableMaterial>();

        CreateMap<Storage, StorageViewModel>();

        CreateMap<WarrantyUnit, WarrantyUnitViewModel>()
            .ForMember(x => x.EquipmentName, opt => opt.MapFrom(src => src.Equipment.Name))
            .ForMember(x => x.EquipmentCode, opt => opt.MapFrom(src => src.Equipment.Code))
            .ForMember(x => x.CurrentUnitCode, opt => opt.MapFrom(src => src.CurrentUnit.Code))
            .ForMember(x => x.CurrentUnitName, opt => opt.MapFrom(src => src.CurrentUnit.Name));
        CreateMap<PostWarrantyUnitViewModel, WarrantyUnit>();

        CreateMap<MaintenanceUnit, MaintenanceUnitViewModel>()
            .ForMember(x => x.EquipmentName, opt => opt.MapFrom(src => src.Equipment.Name))
            .ForMember(x => x.EquipmentCode, opt => opt.MapFrom(src => src.Equipment.Code))
            .ForMember(x => x.CurrentUnitCode, opt => opt.MapFrom(src => src.CurrentUnit.Code))
            .ForMember(x => x.CurrentUnitName, opt => opt.MapFrom(src => src.CurrentUnit.Name));
        CreateMap<PostMaintenanceUnitViewModel, MaintenanceUnit>();

        CreateMap<InspectionUnit, InspectionUnitViewModel>()
            .ForMember(x => x.EquipmentName, opt => opt.MapFrom(src => src.Equipment.Name))
            .ForMember(x => x.EquipmentCode, opt => opt.MapFrom(src => src.Equipment.Code))
            .ForMember(x => x.CurrentUnitCode, opt => opt.MapFrom(src => src.CurrentUnit.Code))
            .ForMember(x => x.CurrentUnitName, opt => opt.MapFrom(src => src.CurrentUnit.Name));
        CreateMap<PostInspectionUnitViewModel, InspectionUnit>();

        CreateMap<RepairUnit, RepairUnitViewModel>()
            .ForMember(x => x.EquipmentName, opt => opt.MapFrom(src => src.Equipment.Name))
            .ForMember(x => x.EquipmentCode, opt => opt.MapFrom(src => src.Equipment.Code))
            .ForMember(x => x.CurrentUnitName, opt => opt.MapFrom(src => src.CurrentUnit.Name));

        CreateMap<RepairUnit, RepairUnitInfoViewModel>()
           .ForMember(x => x.EquipmentName, opt => opt.MapFrom(src => src.Equipment.Name))
           .ForMember(x => x.EquipmentCode, opt => opt.MapFrom(src => src.Equipment.Code))
           .ForMember(x => x.Code, opt => opt.MapFrom(src => src.CurrentUnit.Code))
           .ForMember(x => x.Name, opt => opt.MapFrom(src => src.CurrentUnit.Name))
           .ForMember(x => x.Abbreviation, opt => opt.MapFrom(src => src.CurrentUnit.Abbreviation))
           .ForMember(x => x.Address, opt => opt.MapFrom(src => src.CurrentUnit.Address))
           .ForMember(x => x.Phone, opt => opt.MapFrom(src => src.CurrentUnit.Phone))
           .ForMember(x => x.Email, opt => opt.MapFrom(src => src.CurrentUnit.Email))
           .ForMember(x => x.ContactPerson, opt => opt.MapFrom(src => src.CurrentUnit.ContactPerson))
           .ForMember(x => x.ContactPhone, opt => opt.MapFrom(src => src.CurrentUnit.ContactPhone));

        CreateMap<PostRepairUnitViewModel, RepairUnit>();

        CreateMap<LendingUnit, LendingUnitViewModel>()
            .ForMember(x => x.EquipmentName, opt => opt.MapFrom(src => src.Equipment.Name))
            .ForMember(x => x.EquipmentCode, opt => opt.MapFrom(src => src.Equipment.Code))
            .ForMember(x => x.SupplierName, opt => opt.MapFrom(src => src.Supplier.Name));

        CreateMap<PurchaseProposalForm, PurchaseProposalFormViewModel>()
            .ForMember(x => x.DepartmentName, opt => opt.MapFrom(src => src.Department.Name))
            .ForMember(x => x.ProposalStaffName, opt => opt.MapFrom(src => src.ProposalStaff.Name))
            .ForMember(x => x.ApprovalStaffName, opt => opt.MapFrom(src => src.ApprovalStaff.Name))
            .ForMember(x => x.ApprovalProfileStaffName, opt => opt.MapFrom(src => src.ApprovalProfileStaff.Name))
            .ForMember(x => x.GroupLeaderName, opt => opt.MapFrom(src => src.GroupLeader.Name));
        CreateMap<PostPurchaseProposalFormViewModel, PurchaseProposalForm>();

        CreateMap<GoodsReceivedNoteType, GoodsReceivedNoteTypeViewModel>();
        CreateMap<PostGoodsReceivedNoteTypeViewModel, GoodsReceivedNoteType>();

        CreateMap<GoodsReceivedNote, GoodsReceivedNoteViewModel>()
            .ForMember(x => x.RequestDepartmentName, opt => opt.MapFrom(src => src.RequestDepartment.Name))
            .ForMember(x => x.ApprovalStaffName, opt => opt.MapFrom(src => src.ApprovalStaff.Name))
            .ForMember(x => x.HandoverStaffName, opt => opt.MapFrom(src => src.HandoverStaff.Name))
            .ForMember(x => x.AssigneeName, opt => opt.MapFrom(src => src.Assignee.Name))
            .ForMember(x => x.HandoverDepartmentName, opt => opt.MapFrom(src => src.HandoverDepartment.Name))
            .ForMember(x => x.DecisionNumber, opt => opt.MapFrom(src => src.BiddingPackage.DecisionNumber))
            .ForMember(x => x.SupplierName, opt => opt.MapFrom(src => src.Supplier.Name))
            .ForMember(x => x.StorageName, opt => opt.MapFrom(src => src.Storage.Name))
            .ForMember(x => x.TypeName, opt => opt.MapFrom(src => src.Type.Name))
        .ForMember(x => x.Equipments, opt => opt.MapFrom(src => src.Equipments))
        .ForMember(x => x.Materials, opt => opt.MapFrom(src => src.Materials))
        .ForMember(x => x.ConsumableMaterials, opt => opt.MapFrom(src => src.ConsumableMaterials));
        CreateMap<PostGoodsReceivedNoteViewModel, GoodsReceivedNote>();

        CreateMap<GoodsReceivedNoteEquipment, GoodsReceivedNoteEquipmentViewModel>()
            .ForMember(x => x.EquipmentCode, opt => opt.MapFrom(src => src.Equipment.Code))
            .ForMember(x => x.EquipmentName, opt => opt.MapFrom(src => src.Equipment.Name));
        CreateMap<PostGoodsReceivedNoteEquipmentViewModel, GoodsReceivedNoteEquipment>();

        CreateMap<GoodsReceivedNoteMaterial, GoodsReceivedNoteMaterialViewModel>()
            .ForMember(x => x.MaterialCode, opt => opt.MapFrom(src => src.Material.Code))
            .ForMember(x => x.MaterialName, opt => opt.MapFrom(src => src.Material.Name));
        CreateMap<PostGoodsReceivedNoteMaterialViewModel, GoodsReceivedNoteMaterial>();

        CreateMap<GoodsReceivedNoteConsumableMaterial, GoodsReceivedNoteConsumableMaterialViewModel>()
            .ForMember(x => x.ConsumableMaterialCode, opt => opt.MapFrom(src => src.ConsumableMaterial.Code))
            .ForMember(x => x.ConsumableMaterialName, opt => opt.MapFrom(src => src.ConsumableMaterial.Name));
        CreateMap<PostGoodsReceivedNoteConsumableMaterialViewModel, GoodsReceivedNoteConsumableMaterial>();

        CreateMap<GoodsDeliveryNoteType, GoodsDeliveryNoteTypeViewModel>();
        CreateMap<PostGoodsDeliveryNoteTypeViewModel, GoodsDeliveryNoteType>();

        CreateMap<GoodsDeliveryNote, GoodsDeliveryNoteViewModel>()
            .ForMember(x => x.RequestDepartmentName, opt => opt.MapFrom(src => src.RequestDepartment.Name))
            .ForMember(x => x.ApprovalStaffName, opt => opt.MapFrom(src => src.ApprovalStaff.Name))
            .ForMember(x => x.HandoverStaffName, opt => opt.MapFrom(src => src.HandoverStaff.Name))
            .ForMember(x => x.AssigneeName, opt => opt.MapFrom(src => src.Assignee.Name))
            .ForMember(x => x.HandoverDepartmentName, opt => opt.MapFrom(src => src.HandoverDepartment.Name))
            .ForMember(x => x.DecisionNumber, opt => opt.MapFrom(src => src.BiddingPackage.DecisionNumber))
            .ForMember(x => x.SupplierName, opt => opt.MapFrom(src => src.Supplier.Name))
            .ForMember(x => x.StorageName, opt => opt.MapFrom(src => src.Storage.Name))
            .ForMember(x => x.TypeName, opt => opt.MapFrom(src => src.Type.Name))
        .ForMember(x => x.Equipments, opt => opt.MapFrom(src => src.Equipments))
        .ForMember(x => x.Materials, opt => opt.MapFrom(src => src.Materials))
        .ForMember(x => x.ConsumableMaterials, opt => opt.MapFrom(src => src.ConsumableMaterials));
        CreateMap<PostGoodsDeliveryNoteViewModel, GoodsDeliveryNote>();

        CreateMap<GoodsDeliveryNoteEquipment, GoodsDeliveryNoteEquipmentViewModel>()
            .ForMember(x => x.EquipmentCode, opt => opt.MapFrom(src => src.Equipment.Code))
            .ForMember(x => x.EquipmentName, opt => opt.MapFrom(src => src.Equipment.Name));
        CreateMap<PostGoodsDeliveryNoteEquipmentViewModel, GoodsDeliveryNoteEquipment>();

        CreateMap<GoodsDeliveryNoteMaterial, GoodsDeliveryNoteMaterialViewModel>()
            .ForMember(x => x.MaterialCode, opt => opt.MapFrom(src => src.Material.Code))
            .ForMember(x => x.MaterialName, opt => opt.MapFrom(src => src.Material.Name));
        CreateMap<PostGoodsDeliveryNoteMaterialViewModel, GoodsDeliveryNoteMaterial>();

        CreateMap<GoodsDeliveryNoteConsumableMaterial, GoodsDeliveryNoteConsumableMaterialViewModel>()
            .ForMember(x => x.ConsumableMaterialCode, opt => opt.MapFrom(src => src.ConsumableMaterial.Code))
            .ForMember(x => x.ConsumableMaterialName, opt => opt.MapFrom(src => src.ConsumableMaterial.Name));
        CreateMap<PostGoodsDeliveryNoteConsumableMaterialViewModel, GoodsDeliveryNoteConsumableMaterial>();

        CreateMap<WarrantyHit, WarrantyHitViewModel>()
            .ForMember(x => x.EquipmentCode, opt => opt.MapFrom(src => src.Equipment.Code))
            .ForMember(x => x.EquipmentName, opt => opt.MapFrom(src => src.Equipment.Name))
            .ForMember(x => x.UnitCode, opt => opt.MapFrom(src => src.WarrantyUnit.CurrentUnit.Code))
            .ForMember(x => x.UnitName, opt => opt.MapFrom(src => src.WarrantyUnit.CurrentUnit.Name))
            .ForMember(x => x.SupervisingEngineerName, opt => opt.MapFrom(src => src.SupervisingEngineer.Name))
            .ForMember(x => x.DepartmentStaffName, opt => opt.MapFrom(src => src.DepartmentStaff.Name));
        CreateMap<PostWarrantyHitViewModel, WarrantyHit>();

        CreateMap<MaintenanceHit, MaintenanceHitViewModel>()
    .ForMember(x => x.EquipmentCode, opt => opt.MapFrom(src => src.Equipment.Code))
    .ForMember(x => x.EquipmentName, opt => opt.MapFrom(src => src.Equipment.Name))
    .ForMember(d => d.DepartmentId, m => m.MapFrom(s => s.Equipment.Managements.Where(x => !x.Delete && x.IsUsing).Select(x => x.DepartmentId).FirstOrDefault()))
    .ForMember(d => d.DepartmentCode, m => m.MapFrom(s => s.Equipment.Managements.Where(x => !x.Delete && x.IsUsing).Select(x => x.Department.Code).FirstOrDefault()))
    .ForMember(d => d.DepartmentName, m => m.MapFrom(s => s.Equipment.Managements.Where(x => !x.Delete && x.IsUsing).Select(x => x.Department.Name).FirstOrDefault()))
            .ForMember(x => x.EquipmentName, opt => opt.MapFrom(src => src.Equipment.Name))
            .ForMember(x => x.UnitCode, opt => opt.MapFrom(src => src.MaintenanceUnit.CurrentUnit.Code))
            .ForMember(x => x.UnitName, opt => opt.MapFrom(src => src.MaintenanceUnit.CurrentUnit.Name))
            .ForMember(x => x.SupervisingEngineerName, opt => opt.MapFrom(src => src.SupervisingEngineer.Name))
            .ForMember(x => x.DepartmentStaffName, opt => opt.MapFrom(src => src.DepartmentStaff.Name));
        CreateMap<PostMaintenanceHitViewModel, MaintenanceHit>();

        CreateMap<MaintenanceHitChecklist, MaintenanceHitChecklistViewModel>()
            .ForMember(x => x.EquipmentChecklistContent, opt => opt.MapFrom(src => src.EquipmentChecklist.Content))
            .ForMember(x => x.ChecklistName, opt => opt.MapFrom(src => src.EquipmentChecklist.Checklist.Name))
            .ForMember(x => x.ChecklistCode, opt => opt.MapFrom(src => src.EquipmentChecklist.Checklist.Code))
            .ForMember(x => x.ChecklistNote, opt => opt.MapFrom(src => src.EquipmentChecklist.Checklist.Note));

        CreateMap<PostMaintenanceHitChecklistViewModel, MaintenanceHitChecklist>();


        CreateMap<InspectionHit, InspectionHitViewModel>()
            .ForMember(x => x.EquipmentCode, opt => opt.MapFrom(src => src.Equipment.Code))
            .ForMember(x => x.EquipmentName, opt => opt.MapFrom(src => src.Equipment.Name))
            .ForMember(x => x.UnitCode, opt => opt.MapFrom(src => src.InspectionUnit.CurrentUnit.Code))
            .ForMember(x => x.UnitName, opt => opt.MapFrom(src => src.InspectionUnit.CurrentUnit.Name))
            .ForMember(x => x.SupervisingEngineerName, opt => opt.MapFrom(src => src.SupervisingEngineer.Name))
            .ForMember(x => x.DepartmentStaffName, opt => opt.MapFrom(src => src.DepartmentStaff.Name));
        CreateMap<PostInspectionHitViewModel, InspectionHit>();

        CreateMap<RepairRequest, RepairRequestViewModel>()
            .ForMember(x => x.EquipmentName, opt => opt.MapFrom(src => src.Equipment.Name))
            .ForMember(x => x.EquipmentCode, opt => opt.MapFrom(src => src.Equipment.Code))
            .ForMember(x => x.EquipmentStatus, opt => opt.MapFrom(src => src.Equipment.Status))
            .ForMember(x => x.EquipmentCondition, opt => opt.MapFrom(src => src.Equipment.Condition))
            .ForMember(x => x.CreationStaffName, opt => opt.MapFrom(src => src.CreationStaff.Name))
            .ForMember(x => x.CreationDepartment, opt => opt.MapFrom(src => src.CreationStaff.Department.Name))
            .ForMember(x => x.ReceiverName, opt => opt.MapFrom(src => src.Receiver.Name))
            .ForMember(x => x.AssignerName, opt => opt.MapFrom(src => src.Assigner.Name))
            .ForMember(x => x.ReviewApproverName, opt => opt.MapFrom(src => src.ReviewApprover.Name))
            .ForMember(x => x.SurveyEngineerName, opt => opt.MapFrom(src => src.SurveyEngineer.Name))
            .ForMember(x => x.Review1ApproverName, opt => opt.MapFrom(src => src.Review1Approver.Name))
            .ForMember(x => x.Survey1EngineerName, opt => opt.MapFrom(src => src.Survey1Engineer.Name))
            .ForMember(x => x.Survey1Content, otp => otp.MapFrom(src => src.Survey1Content))
            .ForMember(x => x.Survey2Content, otp => otp.MapFrom(src => src.Survey2Content))
            .ForMember(x => x.Review2ApproverName, opt => opt.MapFrom(src => src.Review2Approver.Name))
            .ForMember(x => x.Survey2EngineerName, opt => opt.MapFrom(src => src.Survey2Engineer.Name))
            .ForMember(x => x.EquipmentCountry, opt => opt.MapFrom(src => src.Equipment.Origin))
            .ForMember(x => x.EquipmentManufacture, otp => otp.MapFrom(src => src.Equipment.Brand))
           .ForMember(x => x.UseDate, otp => otp.MapFrom(src => src.Equipment.InServiceDate))
            .ForMember(dest => dest.Files, opt => opt.MapFrom(src => src.Files.Select(f => f.UploadFile).ToList()))
            .ForMember(x => x.EquipmentImage, opt => opt.MapFrom<RepairMainImagePathResolver>());
        CreateMap<PostRepairRequestViewModel, RepairRequest>();

        CreateMap<RepairHit, RepairHitViewModel>()
            .ForMember(x => x.EquipmentCode, opt => opt.MapFrom(src => src.Equipment.Code))
            .ForMember(x => x.EquipmentName, opt => opt.MapFrom(src => src.Equipment.Name))
            .ForMember(x => x.UnitName, opt => opt.MapFrom(src => src.RepairUnit.CurrentUnit.Name))
            .ForMember(x => x.SupervisingEngineerName, opt => opt.MapFrom(src => src.SupervisingEngineer.Name))
            .ForMember(x => x.DepartmentStaffName, opt => opt.MapFrom(src => src.DepartmentStaff.Name));
        CreateMap<PostRepairHitViewModel, RepairHit>();

        CreateMap<PlanningMaterial, PlanningMaterialViewModel>()
            .ForMember(x => x.MaterialName, opt => opt.MapFrom(src => src.Material.Name));
        CreateMap<PostPlanningMaterialViewModel, PlanningMaterial>();
        CreateMap<SettlementPlanningMaterialViewModel, PlanningMaterial>();

        CreateMap<InventorySchedule, InventoryScheduleViewModel>()
            .ForMember(x => x.LeaderName, opt => opt.MapFrom(src => src.Leader.Name));
        CreateMap<PostInventoryScheduleViewModel, InventorySchedule>()
            .ForMember(dest => dest.Departments, opt => opt.MapFrom(src => src.Departments));

        CreateMap<InventoryDepartment, InventoryDepartmentViewModel>()
            .ForMember(x => x.Staffs, opt => opt.MapFrom(src => src.Staffs))
            .ForMember(x => x.DepartmentName, opt => opt.MapFrom(src => src.Department.Name))
            .ForMember(x => x.StaffName, opt => opt.MapFrom(src => src.Staff.Name))
            .ForMember(x => x.EquipmentCount, opt => opt.MapFrom(src => src.Equipments.Count))
            .ForMember(x => x.StaffCount, opt => opt.MapFrom(src => src.Staffs.Count));
        CreateMap<PostInventoryDepartmentViewModel, InventoryDepartment>();

        CreateMap<PostInventoryScheduleDepartmentViewModel, InventoryDepartment>()
             .ForMember(dest => dest.InventoryScheduleId, opt => opt.Ignore())
            .ForMember(dest => dest.Staffs, opt => opt.MapFrom(src => src.Staffs))
            .ForMember(dest => dest.Equipments, opt => opt.MapFrom(src => src.Equipments));

        CreateMap<InventoryScheduleStaff, InventoryScheduleStaffViewModel>()
            .ForMember(x => x.StaffName, opt => opt.MapFrom(src => src.Staff.Name));
        CreateMap<PostInventoryScheduleStaffViewModel, InventoryScheduleStaff>();

        CreateMap<InventoryEquipment, InventoryEquipmentViewModel>()
            .ForMember(x => x.Staffs, opt => opt.MapFrom(src => src.InventoryDepartment.Staffs))
            .ForMember(x => x.DepartmentName, opt => opt.MapFrom(src => src.InventoryDepartment.Department.Name))
            .ForMember(x => x.EquipmentCode, opt => opt.MapFrom(src => src.Equipment.Code))
            .ForMember(x => x.EquipmentName, opt => opt.MapFrom(src => src.Equipment.Name))
            .ForMember(x => x.EquipmentImage, opt => opt.MapFrom<InventoryEquipmentMainImagePathResolver>())
        //    .ForMember(dest => dest.EquipmentImage, opt => opt.MapFrom(src =>
        //FileHelper.GetEquipmentImagePath(src.Equipment.Files)))
            .ForMember(x => x.InventoryScheduleId, opt => opt.MapFrom(src => src.InventoryDepartment.InventoryScheduleId));
        CreateMap<PostInventoryEquipmentViewModel, InventoryEquipment>();

        CreateMap<InventoryEquipmentStatus, InventoryEquipmentStatusViewModel>()
            .ForMember(x => x.ScheduleCode, opt => opt.MapFrom(src => src.InventoryEquipment.InventoryDepartment.InventorySchedule.Code))
            .ForMember(x => x.ScheduleName, opt => opt.MapFrom(src => src.InventoryEquipment.InventoryDepartment.InventorySchedule.Name))
            .ForMember(x => x.StaffName, opt => opt.MapFrom(src => src.Staff.Name));
        CreateMap<PostInventoryEquipmentStatusViewModel, InventoryEquipmentStatus>();

        CreateMap<LiquidationType, LiquidationTypeViewModel>();
        CreateMap<PostLiquidationTypeViewModel, LiquidationType>();

        CreateMap<Liquidation, LiquidationViewModel>()
            .ForMember(x => x.DepartmentLeaderName, opt => opt.MapFrom(src => src.DepartmentLeader.Name))
            .ForMember(x => x.LiquidationTypeName, opt => opt.MapFrom(src => src.LiquidationType.Name))
            .ForMember(x => x.Files, otp => otp.MapFrom(src => src.Files));

        CreateMap<PostLiquidationViewModel, Liquidation>();

        //CreateMap<LiquidationFile, UploadFileViewModel>();
        CreateMap<LiquidationFile, UploadFileInfoViewModel>()
            .ForMember(x => x.Summary, opt => opt.MapFrom(src => src.UploadFile.Summary))
            .ForMember(x => x.Uri, opt => opt.MapFrom(src => src.UploadFile.Path + "/" + src.UploadFile.Name));


        CreateMap<LiquidationEquipment, LiquidationEquipmentViewModel>()
            .ForMember(x => x.EquipmentName, opt => opt.MapFrom(src => src.Equipment.Name));


        CreateMap<PostLiquidationEquipmentViewModel, LiquidationEquipment>();

        CreateMap<EquipmentMoving, EquipmentMovingViewModel>()
            .ForMember(x => x.DeliveredEngineerName, opt => opt.MapFrom(src => src.DeliveredEngineer.Name))
            .ForMember(x => x.DeliveredDepartmentName, opt => opt.MapFrom(src => src.DeliveredDepartment.Name))
            .ForMember(x => x.ReceivedEngineerName, opt => opt.MapFrom(src => src.ReceivedEngineer.Name))
            .ForMember(x => x.ReceivedDepartmentName, opt => opt.MapFrom(src => src.ReceivedDepartment.Name));
        CreateMap<PostEquipmentMovingViewModel, EquipmentMoving>();

        CreateMap<RepairPlanning, RepairPlanningViewModel>()
            .ForMember(x => x.ApproverName, opt => opt.MapFrom(src => src.Approver.Name))
            .ForMember(dest => dest.PlanningMaterials, opt => opt.MapFrom(src => src.Materials));
        CreateMap<PostRepairPlanningViewModel, RepairPlanning>();

        CreateMap<ServiceGroup, ServiceGroupViewModel>();

        CreateMap<ServiceType, ServiceTypeViewModel>();

        CreateMap<ResultTemplate, ResultTemplateViewModel>();

        CreateMap<Service, ServiceViewModel>();

        CreateMap<PatientType, PatientTypeViewModel>();

        CreateMap<Patient, PatientViewModel>();
        CreateMap<PostPatientViewModel, Patient>();

        CreateMap<PatientAssignedService, PatientAssignedServiceViewModel>();
        CreateMap<PostPatientAssignedServiceViewModel, PatientAssignedService>();

        CreateMap<PatientServiceEquipment, PatientServiceEquipmentViewModel>();
        CreateMap<PostPatientServiceEquipmentViewModel, PatientServiceEquipment>();

        CreateMap<WarrantyHit, LifecycleViewModel>()
            .ForMember(x => x.Type, opt => opt.MapFrom(src => LifecycleType.Warranty))
            .ForMember(x => x.UnitName, opt => opt.MapFrom(src => src.WarrantyUnit.CurrentUnit.Name))
            .ForMember(x => x.SupervisingEngineerName, opt => opt.MapFrom(src => src.SupervisingEngineer.Name))
            .ForMember(x => x.DepartmentStaffName, opt => opt.MapFrom(src => src.DepartmentStaff.Name));

        CreateMap<MaintenanceHit, LifecycleViewModel>()
            .ForMember(x => x.Type, opt => opt.MapFrom(src => LifecycleType.Maintenance))
            .ForMember(x => x.UnitName, opt => opt.MapFrom(src => src.MaintenanceUnit.CurrentUnit.Name))
            .ForMember(x => x.SupervisingEngineerName, opt => opt.MapFrom(src => src.SupervisingEngineer.Name))
            .ForMember(x => x.DepartmentStaffName, opt => opt.MapFrom(src => src.DepartmentStaff.Name));

        CreateMap<RepairHit, LifecycleViewModel>()
            .ForMember(x => x.Type, opt => opt.MapFrom(src => LifecycleType.Repair))
            .ForMember(x => x.UnitName, opt => opt.MapFrom(src => src.RepairUnit.CurrentUnit.Name))
            .ForMember(x => x.SupervisingEngineerName, opt => opt.MapFrom(src => src.SupervisingEngineer.Name))
            .ForMember(x => x.DepartmentStaffName, opt => opt.MapFrom(src => src.DepartmentStaff.Name));

        CreateMap<InspectionHit, LifecycleViewModel>()
            .ForMember(x => x.Type, opt => opt.MapFrom(src => LifecycleType.Inspection))
            .ForMember(x => x.UnitName, opt => opt.MapFrom(src => src.InspectionUnit.CurrentUnit.Name))
            .ForMember(x => x.SupervisingEngineerName, opt => opt.MapFrom(src => src.SupervisingEngineer.Name))
            .ForMember(x => x.DepartmentStaffName, opt => opt.MapFrom(src => src.DepartmentStaff.Name));

        CreateMap<Equipment, AllInfoViewModel>()
            .ForMember(x => x.WarrantyUnits, opt => opt.MapFrom(src => src.WarrantyUnits.OrderByDescending(x => x.SigningDate)))
            .ForMember(x => x.MaintenanceUnits, opt => opt.MapFrom(src => src.MaintenanceUnits.OrderByDescending(x => x.SigningDate)))
            .ForMember(x => x.InspectionUnits, opt => opt.MapFrom(src => src.InspectionUnits.OrderByDescending(x => x.SigningDate)))
            .ForMember(x => x.RepairUnits, opt => opt.MapFrom(src => src.RepairUnits.OrderByDescending(x => x.SigningDate)))
            .ForMember(x => x.LendingUnits, opt => opt.MapFrom(src => src.LendingUnits.OrderByDescending(x => x.SigningDate)))
            .ForMember(x => x.WarrantyHits, opt => opt.MapFrom(src => src.WarrantyHits.OrderByDescending(x => x.StartDate)))
            .ForMember(x => x.MaintenanceHits, opt => opt.MapFrom(src => src.MaintenanceHits.OrderByDescending(x => x.StartDate)))
            .ForMember(x => x.InspectionHits, opt => opt.MapFrom(src => src.InspectionHits.OrderByDescending(x => x.StartDate)));

        CreateMap<Notification, NotificationViewModel>()
            .ForMember(x => x.SentDate, opt => opt.MapFrom(src => src.CreateDate));

        CreateMap<SeenNotification, SeenNotificationViewModel>();
        CreateMap<PostSeenNotificationViewModel, SeenNotification>();

        CreateMap<AuditLog, AuditLogViewModel>();

        CreateMap<FileWord, FileWordViewModel>();
        CreateMap<MonitorDevice, MonitorDeviceViewModel>()
            .ForMember(dest => dest.Files,
                       opt => opt.MapFrom(src => src.FileWordMonitors.Select(fwm => fwm.FileWord)));
        CreateMap<FileWordMonitor, FileWordMonitorViewModel>();

        CreateMap<ExpenseGroup, ExpenseGroupViewModel>();
        CreateMap<PostExpenseGroupViewModel, ExpenseGroup>();

        CreateMap<BiddingPackage, BiddingPackageViewModel>()
            .ForMember(dest => dest.CreatorName, opt => opt.MapFrom(src => src.Creator != null ? src.Creator.UserName : null))
            .ForMember(dest => dest.UpdatorName, opt => opt.MapFrom(src => src.Updator != null ? src.Updator.UserName : null))
            .ForMember(dest => dest.SupplierId, opt => opt.Ignore())
            .ForMember(dest => dest.SupplierCode, opt => opt.Ignore())
            .ForMember(dest => dest.SupplierName, opt => opt.Ignore())
            .ForMember(dest => dest.ContractNumber, opt => opt.Ignore())
            .ForMember(dest => dest.ContractDate, opt => opt.Ignore())
            .ForMember(dest => dest.Details, otp => otp.MapFrom(src => src.Details))

            .ForMember(dest => dest.CountBiddingPackageItems, opt => opt.MapFrom(src => src.Details != null ? src.Details.Count(detail => !detail.Delete) : 0));

        CreateMap<PostBiddingPackageViewModel, BiddingPackage>()
            .ForMember(dest => dest.Details, opt => opt.Ignore())
            .ForMember(dest => dest.Creator, opt => opt.Ignore())
            .ForMember(dest => dest.Updator, opt => opt.Ignore());

        CreateMap<BiddingPackageDetail, BiddingPackageDetailViewModel>()
            .ForMember(dest => dest.IsContractDetail, opt => opt.MapFrom(src => src.ContractDetail != null))

            .ForMember(dest => dest.CreatorName, opt => opt.MapFrom(src => src.Creator != null ? src.Creator.UserName : null))
            .ForMember(dest => dest.UpdatorName, opt => opt.MapFrom(src => src.Updator != null ? src.Updator.UserName : null))
            .ForMember(dest => dest.BiddingPackageId, opt => opt.MapFrom(src => src.BiddingPackageId))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.BiddingPackage != null ? src.BiddingPackage.Name : null))
            .ForMember(dest => dest.EstimateName, opt => opt.MapFrom(src => src.BiddingPackage != null ? src.BiddingPackage.EstimateName : null))
            .ForMember(dest => dest.Approver, opt => opt.MapFrom(src => src.BiddingPackage != null ? src.BiddingPackage.Approver : null))
            .ForMember(dest => dest.Note, opt => opt.MapFrom(src => src.BiddingPackage != null ? src.BiddingPackage.Note : null))
            .ForMember(dest => dest.DecisionNumber, opt => opt.MapFrom(src => src.BiddingPackage != null ? src.BiddingPackage.DecisionNumber : null))
            .ForMember(dest => dest.DecisionDate, opt => opt.MapFrom(src => src.BiddingPackage != null ? src.BiddingPackage.DecisionDate : null))
            .ForMember(dest => dest.EquipmentGroupCode, opt => opt.MapFrom(src => src.EquipmentGroup != null ? src.EquipmentGroup.Code : null))
            .ForMember(dest => dest.EquipmentGroupName, opt => opt.MapFrom(src => src.EquipmentGroup != null ? src.EquipmentGroup.Name : null))
            .ForMember(dest => dest.MaterialGroupCode, opt => opt.MapFrom(src => src.MaterialGroup != null ? src.MaterialGroup.Code : null))
            .ForMember(dest => dest.MaterialGroupName, opt => opt.MapFrom(src => src.MaterialGroup != null ? src.MaterialGroup.Name : null))
            .ForMember(dest => dest.ConsumableMaterialGroupCode, opt => opt.MapFrom(src => src.ConsumableMaterialGroup != null ? src.ConsumableMaterialGroup.Code : null))
            .ForMember(dest => dest.ConsumableMaterialGroupName, opt => opt.MapFrom(src => src.ConsumableMaterialGroup != null ? src.ConsumableMaterialGroup.Name : null))
            .ForMember(dest => dest.ExpenseGroupCode, opt => opt.MapFrom(src => src.ExpenseGroup != null ? src.ExpenseGroup.Code : null))
            .ForMember(dest => dest.ExpenseGroupName, opt => opt.MapFrom(src => src.ExpenseGroup != null ? src.ExpenseGroup.Name : null));


        CreateMap<PostBiddingPackageDetailViewModel, BiddingPackageDetail>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.BiddingPackage, opt => opt.Ignore())
            .ForMember(dest => dest.EquipmentGroup, opt => opt.Ignore())
            .ForMember(dest => dest.MaterialGroup, opt => opt.Ignore())
            .ForMember(dest => dest.ConsumableMaterialGroup, opt => opt.Ignore())
            .ForMember(dest => dest.ExpenseGroup, opt => opt.Ignore())
            .ForMember(dest => dest.Creator, opt => opt.Ignore())
            .ForMember(dest => dest.Updator, opt => opt.Ignore());


        CreateMap<EquipmentGMDN, EquipmentGMDNViewModel>();

        CreateMap<PostLendingUnitViewModel, LendingUnit>();

        CreateMap<Bank, BankViewModel>();

        CreateMap<SupplierBankAccount, SupplierBankAccountViewModel>();

        CreateMap<PostSupplierBankAccountViewModel, SupplierBankAccount>();

        CreateMap<SupplierLegal, SupplierLegalViewModel>()
            .ForMember(x => x.SupplierName, opt => opt.MapFrom(src => src.Suppliers.FirstOrDefault(x => x.IsUsing && !x.Delete).Name));

        CreateMap<SupplierLegal, SupplierLegalResultViewModel>()
            .ForMember(x => x.SupplierName, opt => opt.MapFrom(src => src.Suppliers.FirstOrDefault(x => x.IsUsing && !x.Delete).Name))
            .ForMember(x => x.Suppliers, otp => otp.MapFrom(src => src.Suppliers));

        CreateMap<PostSupplierLegalViewModel, SupplierLegal>();

        //CreateMap<Supplier, SupplierUsingViewModel>()
        //    .ForMember(x => x.PartnerCode, otp => otp.MapFrom(src => src.Code));

        CreateMap<PurchaseProposalForm, PurchaseProposalFormViewModel>()
           .ForMember(
               dest => dest.DepartmentName,
               opt => opt.MapFrom(src => src.Department.Name)
           )

           .ForMember(
               dest => dest.ProposalStaffName,
               opt => opt.MapFrom(src => src.ProposalStaff.Name)
           )

           .ForMember(
               dest => dest.ApprovalStaffName,
               opt => opt.MapFrom(src => src.ApprovalStaff.Name)
           )
           .ForMember(
               dest => dest.ApprovalProfileStaffName,
               opt => opt.MapFrom(src => src.ApprovalProfileStaff.Name)
           )
           .ForMember(
               dest => dest.EngineerName,
               opt => opt.MapFrom(src => src.Engineer.Name)
           )
            .ForMember(
               dest => dest.GroupLeaderName,
               opt => opt.MapFrom(src => src.GroupLeader.Name)
           )
           .ForMember(
               dest => dest.Details,
               opt => opt.MapFrom(src => src.Details)
           );

        CreateMap<PurchaseProposalFormDetail, PurchaseProposalFormDetailViewModel>()

            .ForMember(
            d => d.EquipmentGroupName,
            o => o.MapFrom(s => s.EquipmentGroup.Name)
             )
            .ForMember(
            d => d.MaterialGroupName,
            o => o.MapFrom(s => s.MaterialGroup.Name)
             )
            .ForMember(
            d => d.ConsumableMaterialGroupName,
            o => o.MapFrom(s => s.ConsumableMaterialGroup.Name)
             )
            .ForMember(
            d => d.ExpenseGroupName,
            o => o.MapFrom(s => s.ExpenseGroup.Name)
             );


        CreateMap<PostSupplierLegalViewModel, SupplierLegal>()
            .ForMember(dest => dest.Suppliers, opt => opt.Ignore());

        #region Contract
        CreateMap<Contract, ContractViewModel>()
           .ForMember(x => x.BiddingPackageId, opt => opt.MapFrom(src => src.Details != null && src.Details.Any(d => !d.Delete && d.BiddingPackageDetail != null)
                ? src.Details.Where(d => !d.Delete && d.BiddingPackageDetail != null).Select(d => d.BiddingPackageDetail.BiddingPackageId).FirstOrDefault() : (Guid?)null))
           .ForMember(x => x.BiddingPackageNumber, opt => opt.MapFrom(src =>
                src.Details != null && src.Details.Any(d => !d.Delete && d.BiddingPackageDetail != null && d.BiddingPackageDetail.BiddingPackage != null)
                ? src.Details.Where(d => !d.Delete && d.BiddingPackageDetail != null && d.BiddingPackageDetail.BiddingPackage != null)
                    .Select(d => d.BiddingPackageDetail.BiddingPackage.DecisionNumber).FirstOrDefault()
                : null))

           .ForMember(x => x.RepName, opt => opt.MapFrom(src => src.Rep != null ? src.Rep.Name : null))
           .ForMember(x => x.RepDepartmentName, opt => opt.MapFrom(src => src.Rep != null ? src.Rep.Department!=null? src.Rep.Department.Name:null : null))

            .ForMember(x => x.StatusCode, opt => opt.MapFrom(src => src.Status != null ? src.Status.Code : null))
            .ForMember(x => x.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.Name : null))
            .ForMember(x => x.TypeCode, opt => opt.MapFrom(src => src.Type != null ? src.Type.Code : null))
            .ForMember(x => x.TypeName, opt => opt.MapFrom(src => src.Type != null ? src.Type.Name : null))

            .ForMember(x => x.PartnerTypeCode, opt => opt.MapFrom(src => src.PartnerType != null ? src.PartnerType.Code : null))
            .ForMember(x => x.PartnerTypeName, opt => opt.MapFrom(src => src.PartnerType != null ? src.PartnerType.Name : null))

            .ForMember(x => x.PaymentMethodCode, opt => opt.MapFrom(src => src.PaymentMethod != null ? src.PaymentMethod.Code : null))
            .ForMember(x => x.PaymentMethodName, opt => opt.MapFrom(src => src.PaymentMethod != null ? src.PaymentMethod.Name : null))

            .ForMember(x => x.SupplierBankAccountNumber, opt => opt.MapFrom(src => src.SupplierBankAccount != null ? src.SupplierBankAccount.AccountNumber : null))
            .ForMember(x => x.SupplierBankAccountHolderName, opt => opt.MapFrom(src => src.SupplierBankAccount != null ? src.SupplierBankAccount.AccountHolderName : null))
            .ForMember(x => x.SupplierBankAccountBranchName, opt => opt.MapFrom(src => src.SupplierBankAccount != null ? src.SupplierBankAccount.BranchName : null))
            .ForMember(x => x.SupplierBankAccountBankId, opt => opt.MapFrom(src => src.SupplierBankAccount != null ? src.SupplierBankAccount.BankId : (Guid?)null))
            .ForMember(x => x.SupplierBankAccountBankCode, opt => opt.MapFrom(src => src.SupplierBankAccount != null && src.SupplierBankAccount.Bank != null ? src.SupplierBankAccount.Bank.Code : null))
            .ForMember(x => x.SupplierBankAccountBankName, opt => opt.MapFrom(src => src.SupplierBankAccount != null && src.SupplierBankAccount.Bank != null ? src.SupplierBankAccount.Bank.Name : null));
            CreateMap<Contract, ContractbyIdViewModel>()
        .ForMember(x => x.Suppliers, opt => opt.MapFrom(src => src.Suppliers.Where(x => !x.Delete)))
        .ForMember(x => x.Fundings, opt => opt.MapFrom(src => src.Fundings.Where(x => !x.Delete)))
        .ForMember(x => x.Details, opt => opt.MapFrom(src => src.Details.Where(x => !x.Delete)))
        .ForMember(x => x.TotalRequestedPaymentAmount, opt => opt.MapFrom(src => src.PaymentRequests != null
                ? src.PaymentRequests.Where(pr => !pr.Delete).Sum(pr => (decimal?)pr.TotalAmount) ?? 0 : 0))
        .ForMember(x => x.TotalActualPaymentAmount, opt => opt.MapFrom(src => src.PaymentRequests != null
                ? src.PaymentRequests.Where(pr => !pr.Delete).Sum(pr => (decimal?)pr.ActualPaymentAmount) ?? 0 : 0))
        .ForMember(x => x.TotalAdvanceAmount, opt => opt.MapFrom(src => src.AdvancePaymentRequests != null
                ? src.AdvancePaymentRequests.Where(ap => !ap.Delete).Sum(ap => (decimal?)ap.AdvanceAmount) ?? 0 : 0))
        .ForMember(x => x.TotalAdvanceDeductedAmount, opt => opt.MapFrom(src => src.PaymentRequests != null
                ? src.PaymentRequests.Where(ap => !ap.Delete).Sum(ap => (decimal?)ap.AdvanceDeductedAmount) ?? 0 : 0));

        CreateMap<ContractType, ContractTypeViewModel>();
        CreateMap<PostContractTypeViewModel, ContractType>();
        CreateMap<ContractStatus, ContractStatusViewModel>();
        CreateMap<PartnerType, PartnerTypeViewModel>();
        CreateMap<PostPartnerTypeViewModel, PartnerType>();

        CreateMap<ContractFunding, ContractFundingViewModel>()
            .ForMember(x => x.ContractNo, opt => opt.MapFrom(src => src.Contract != null ? src.Contract.No : null))
            .ForMember(x => x.FundingSourceCode, opt => opt.MapFrom(src => src.FundingSource != null ? src.FundingSource.Code : null))
           .ForMember(x => x.FundingSourceName, opt => opt.MapFrom(src => src.FundingSource != null ? src.FundingSource.Name : null));

        CreateMap<ContractSupplier, ContractSupplierViewModel>()
             .ForMember(x => x.ContractNo, opt => opt.MapFrom(src => src.Contract != null ? src.Contract.No : null))
            .ForMember(x => x.SupplierName, opt => opt.MapFrom(src => src.Supplier != null ? src.Supplier.Name : null))
           .ForMember(x => x.SupplierTaxCode, opt => opt.MapFrom(src => src.Supplier != null && src.Supplier.SupplierLegal != null ? src.Supplier.SupplierLegal.TaxCode : null));

        CreateMap<ContractDetail, ContractDetailViewModel>()
            .ForMember(dest => dest.IsAcceptanceDetail, opt => opt.MapFrom(src => src.AcceptanceDetail != null))
        .ForMember(dest => dest.IsLiquidationContractDetail, opt => opt.MapFrom(src => src.LiquidationContractDetail != null))

        .ForMember(x => x.ContractNo, opt => opt.MapFrom(src => src.Contract != null ? src.Contract.No : null))
        .ForMember(x => x.EquipmentGroupId, opt => opt.MapFrom(src => src.BiddingPackageDetail != null ? src.BiddingPackageDetail.EquipmentGroupId : null))
        .ForMember(x => x.EquipmentGroupCode, opt => opt.MapFrom(src => src.BiddingPackageDetail != null && src.BiddingPackageDetail.EquipmentGroup != null ? src.BiddingPackageDetail.EquipmentGroup.Code : null))
        .ForMember(x => x.EquipmentGroupName, opt => opt.MapFrom(src => src.BiddingPackageDetail != null && src.BiddingPackageDetail.EquipmentGroup != null ? src.BiddingPackageDetail.EquipmentGroup.Name : null))

        .ForMember(x => x.MaterialGroupId, opt => opt.MapFrom(src => src.BiddingPackageDetail != null ? src.BiddingPackageDetail.MaterialGroupId : null))
        .ForMember(x => x.MaterialGroupCode, opt => opt.MapFrom(src => src.BiddingPackageDetail != null && src.BiddingPackageDetail.MaterialGroup != null ? src.BiddingPackageDetail.MaterialGroup.Code : null))
        .ForMember(x => x.MaterialGroupName, opt => opt.MapFrom(src => src.BiddingPackageDetail != null && src.BiddingPackageDetail.MaterialGroup != null ? src.BiddingPackageDetail.MaterialGroup.Name : null))

        .ForMember(x => x.ConsumableMaterialGroupId, opt => opt.MapFrom(src => src.BiddingPackageDetail != null ? src.BiddingPackageDetail.ConsumableMaterialGroupId : null))
        .ForMember(x => x.ConsumableMaterialGroupCode, opt => opt.MapFrom(src => src.BiddingPackageDetail != null && src.BiddingPackageDetail.ConsumableMaterialGroup != null ? src.BiddingPackageDetail.ConsumableMaterialGroup.Code : null))
        .ForMember(x => x.ConsumableMaterialGroupName, opt => opt.MapFrom(src => src.BiddingPackageDetail != null && src.BiddingPackageDetail.ConsumableMaterialGroup != null ? src.BiddingPackageDetail.ConsumableMaterialGroup.Name : null))

        .ForMember(x => x.ExpenseGroupId, opt => opt.MapFrom(src => src.BiddingPackageDetail != null ? src.BiddingPackageDetail.ExpenseGroupId : null))
        .ForMember(x => x.ExpenseGroupCode, opt => opt.MapFrom(src => src.BiddingPackageDetail != null && src.BiddingPackageDetail.ExpenseGroup != null ? src.BiddingPackageDetail.ExpenseGroup.Code : null))
        .ForMember(x => x.ExpenseGroupName, opt => opt.MapFrom(src => src.BiddingPackageDetail != null && src.BiddingPackageDetail.ExpenseGroup != null ? src.BiddingPackageDetail.ExpenseGroup.Name : null))

        .ForMember(x => x.DetailGroupId, opt => opt.MapFrom(src => src.BiddingPackageDetail != null? src.BiddingPackageDetail.EquipmentGroupId
            ?? src.BiddingPackageDetail.MaterialGroupId ?? src.BiddingPackageDetail.ConsumableMaterialGroupId ?? src.BiddingPackageDetail.ExpenseGroupId : null))

        .ForMember(x => x.DetailGroupName, opt => opt.MapFrom(src => src.BiddingPackageDetail != null
        ? src.BiddingPackageDetail.EquipmentGroup != null ? src.BiddingPackageDetail.EquipmentGroup.Name
            : src.BiddingPackageDetail.MaterialGroup != null ? src.BiddingPackageDetail.MaterialGroup.Name
                : src.BiddingPackageDetail.ConsumableMaterialGroup != null ? src.BiddingPackageDetail.ConsumableMaterialGroup.Name
                    : src.BiddingPackageDetail.ExpenseGroup != null ? src.BiddingPackageDetail.ExpenseGroup.Name : null : null));


        CreateMap<PostContractViewModel, Contract>()
            .ForMember(d => d.Details, opt => opt.MapFrom(s => s.Details))
            .ForMember(d => d.Fundings, opt => opt.MapFrom(s => s.Fundings))
            .ForMember(d => d.Suppliers, opt => opt.MapFrom(s => s.Suppliers));

        CreateMap<PostContractDetailViewModel, ContractDetail>();
        CreateMap<PostContractFundingViewModel, ContractFunding>();
        CreateMap<PostContractSupplierViewModel, ContractSupplier>();
        #endregion
        #region Liquidation

        CreateMap<LiquidationContract, LiquidationContractViewModel>()
            .ForMember(x => x.Details, opt => opt.MapFrom(src => src.Details));

        // Khi POST/PUT LiquidationContract, Details được xử lý thủ công trong service
        // nên bỏ qua mapping Details để tránh insert trùng.
        CreateMap<PostLiquidationContractViewModel, LiquidationContract>()
            .ForMember(d => d.Details, opt => opt.Ignore())
            .ForMember(d => d.Id, opt => opt.Ignore());

        CreateMap<LiquidationContractDetail, LiquidationContractDetailViewModel>();
        CreateMap<PostLiquidationContractDetailViewModel, LiquidationContractDetail>()
            .ForMember(d => d.Id, opt => opt.Ignore());
        #endregion
        #region Acceptance
        CreateMap<Acceptance, AcceptanceViewModel>()
            .ForMember(d => d.AcceptanceName, o => o.MapFrom(s => s.No))
            .ForMember(d => d.ContractNo, o => o.MapFrom(s => s.Contract != null ? s.Contract.No : null))
            .ForMember(d => d.ContractName, o => o.MapFrom(s => s.Contract != null ? s.Contract.PartnerDisplayName : null))
            .ForMember(x => x.Details, opt => opt.MapFrom(src => src.Details));
        CreateMap<AcceptanceDetail, AcceptanceDetailViewModel>()
         .ForMember(
             d => d.ContractItemId,
             o => o.MapFrom(s => s.ContractDetailId)
         )
         .ForMember(
             d => d.ContractItemName,
             o => o.MapFrom(s =>
                 s.ContractDetail != null &&
                 s.ContractDetail.BiddingPackageDetail != null
                     ? s.ContractDetail.BiddingPackageDetail.EquipmentGroup != null
                         ? s.ContractDetail.BiddingPackageDetail.EquipmentGroup.Name
                         : s.ContractDetail.BiddingPackageDetail.MaterialGroup != null
                             ? s.ContractDetail.BiddingPackageDetail.MaterialGroup.Name
                             : s.ContractDetail.BiddingPackageDetail.ConsumableMaterialGroup != null
                                 ? s.ContractDetail.BiddingPackageDetail.ConsumableMaterialGroup.Name
                                 : s.ContractDetail.BiddingPackageDetail.ExpenseGroup != null
                                     ? s.ContractDetail.BiddingPackageDetail.ExpenseGroup.Name
                                     : null
                     : null
             )
         )
         .ForMember(
             d => d.Quantity,
             o => o.MapFrom(s => (decimal)s.Quantity)
         )
         .ForMember(
             d => d.EquipmentGroupName,
             o => o.MapFrom(s => s.ContractDetail != null && 
                                s.ContractDetail.BiddingPackageDetail != null && 
                                s.ContractDetail.BiddingPackageDetail.EquipmentGroup != null
                                ? s.ContractDetail.BiddingPackageDetail.EquipmentGroup.Name
                                : null)
         )
         .ForMember(
             d => d.MaterialGroupName,
             o => o.MapFrom(s => s.ContractDetail != null && 
                                s.ContractDetail.BiddingPackageDetail != null && 
                                s.ContractDetail.BiddingPackageDetail.MaterialGroup != null
                                ? s.ContractDetail.BiddingPackageDetail.MaterialGroup.Name
                                : null)
         )
         .ForMember(
             d => d.ConsumableMaterialGroupName,
             o => o.MapFrom(s => s.ContractDetail != null && 
                                s.ContractDetail.BiddingPackageDetail != null && 
                                s.ContractDetail.BiddingPackageDetail.ConsumableMaterialGroup != null
                                ? s.ContractDetail.BiddingPackageDetail.ConsumableMaterialGroup.Name
                                : null)
         )
         .ForMember(
             d => d.ExpenseGroupName,
             o => o.MapFrom(s => s.ContractDetail != null && 
                                s.ContractDetail.BiddingPackageDetail != null && 
                                s.ContractDetail.BiddingPackageDetail.ExpenseGroup != null
                                ? s.ContractDetail.BiddingPackageDetail.ExpenseGroup.Name
                                : null)
         )
         .ForMember(
             d => d.ContractDetailNote,
             o => o.MapFrom(s => s.ContractDetail != null ? s.ContractDetail.Note : null)
         );
        CreateMap<PostAcceptanceViewModel, Acceptance>();
        #endregion
        #region paymentAPI 
        CreateMap<PaymentMethod, PaymentMethodViewModel>();
        CreateMap<PostPaymentMethodViewModel, PaymentMethod>();

        CreateMap<PaymentRequest, PaymentRequestViewModel>()
            .ForMember(dest => dest.RequesterName, opt => opt.MapFrom(src => src.Requester.Name))
            .ForMember(dest => dest.PaymentMethodName, opt => opt.MapFrom(src => src.PaymentMethod.Name))
            .ForMember(dest => dest.AccountHolderName, opt => opt.MapFrom(src => src.SupplierBankAccount.AccountHolderName))
            .ForMember(dest => dest.SupplierBankAccountNumber, opt => opt.MapFrom(src => src.SupplierBankAccount.AccountNumber));

        CreateMap<PostPaymentRequestViewModel, PaymentRequest>();

        CreateMap<PaymentRequestInvoice, PaymentRequestInvoiceViewModel>();
        CreateMap<PostPaymentRequestInvoiceViewModel, PaymentRequestInvoice>();


        CreateMap<Invoice, InvoiceViewModel>()
            .ForMember(dest => dest.ContractNo, opt => opt.MapFrom(src => src.Contract != null ? src.Contract.No : null))
            .ForMember(dest => dest.Details, opt => opt.MapFrom(src => src.Details != null ? src.Details.Where(d => !d.Delete) : new List<InvoiceDetail>()));
        CreateMap<InvoiceDetail, InvoiceDetailViewModel>()
            .ForMember(dest => dest.ContractDetailId, opt => opt.MapFrom(src => src.ContractDetailId))
            .ForMember(dest => dest.Name,
                opt => opt.MapFrom(src => src.ContractDetail != null ? src.ContractDetail.TechnicalSpec : null));

        CreateMap<PostInvoiceViewModel, Invoice>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Contract, opt => opt.Ignore())
            .ForMember(dest => dest.Details, opt => opt.Ignore());

        CreateMap<PostInvoiceDetailViewModel, InvoiceDetail>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Invoice, opt => opt.Ignore())
            .ForMember(dest => dest.ContractDetail, opt => opt.Ignore())
            .ForMember(dest => dest.ContractDetailId, opt => opt.Ignore()); // ContractDetailId sẽ được set trong service logic

        CreateMap<AdvancePaymentRequest, AdvancePaymentRequestViewModel>()
            .ForMember(d => d.ContractNo, o => o.MapFrom(s => s.Contract != null ? s.Contract.No : null))
            .ForMember(d => d.RequesterName, o => o.MapFrom(s => s.Requester != null ? s.Requester.Name : null))
            .ForMember(d => d.SupplierBankAccountName, o => o.MapFrom(s => s.SupplierBankAccount != null ? s.SupplierBankAccount.AccountHolderName : null))
            .ForMember(d => d.SupplierBankAccountNumber, o => o.MapFrom(s => s.SupplierBankAccount != null ? s.SupplierBankAccount.AccountNumber : null));

        CreateMap<PostAdvancePaymentRequestViewModel, AdvancePaymentRequest>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Contract, opt => opt.Ignore())
            .ForMember(dest => dest.SupplierBankAccount, opt => opt.Ignore());
        #endregion


        CreateMap<PostPaymentMethodViewModel, PaymentMethod>();
        CreateMap<PaymentMethod, PaymentMethodViewModel>();
    }
}