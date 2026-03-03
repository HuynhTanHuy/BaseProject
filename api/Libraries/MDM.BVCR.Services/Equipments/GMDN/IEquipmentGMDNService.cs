using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.GMDN;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.Equipments.GMDN
{
    public interface IEquipmentGMDNService
    {
 
            public Task<IQueryable<EquipmentGMDNViewModel>> GetAll();
        //public Task<EquipmentGroup> Add(PostEquipmentGroupViewModel model);
        //public Task<bool> Update(Guid id, PostEquipmentGroupViewModel model);
        //public Task<bool> Delete(Guid id);

    }
}
