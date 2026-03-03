using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Domain.PostViewModels.Suppliers;
using MDM.BVCR.Domain.ViewModels.Suppliers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;


public interface ISupplierBankAccountService
{

    IQueryable<SupplierBankAccountViewModel> GetAll();

    Task<SupplierBankAccountViewModel> Add(PostSupplierBankAccountViewModel model);

    Task<SupplierBankAccountViewModel> Update(Guid id, PostSupplierBankAccountViewModel model);

    Task<bool> Delete(Guid id);

}



