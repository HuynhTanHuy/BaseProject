using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Domain.PostViewModels.Contracts;
using MDM.BVCR.Domain.ViewModels.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.Contracts.PartnerTypes
{
    public interface IPartnerTypeService
    {
        public Task<IQueryable<PartnerTypeViewModel>> GetAll();
        public Task<PartnerType> Add(PostPartnerTypeViewModel model);
        public Task<bool> Update(Guid id, PostPartnerTypeViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
