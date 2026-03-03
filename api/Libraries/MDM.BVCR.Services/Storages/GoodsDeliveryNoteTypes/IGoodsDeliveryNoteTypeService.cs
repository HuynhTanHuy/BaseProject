using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.Storages.GoodsDeliveryNoteTypes
{
    public interface IGoodsDeliveryNoteTypeService
    {
        public Task<IQueryable<GoodsDeliveryNoteTypeViewModel>> GetAll();
        public Task<GoodsDeliveryNoteType> Add(PostGoodsDeliveryNoteTypeViewModel model);
        public Task<bool> Update(Guid id, PostGoodsDeliveryNoteTypeViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
