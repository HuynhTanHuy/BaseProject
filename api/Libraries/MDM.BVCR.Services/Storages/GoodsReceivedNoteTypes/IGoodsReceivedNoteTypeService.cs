using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.Storages.GoodsReceivedNoteTypes
{
    public interface IGoodsReceivedNoteTypeService
    {
        public Task<IQueryable<GoodsReceivedNoteTypeViewModel>> GetAll();
        public Task<GoodsReceivedNoteType> Add(PostGoodsReceivedNoteTypeViewModel model);
        public Task<bool> Update(Guid id, PostGoodsReceivedNoteTypeViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
