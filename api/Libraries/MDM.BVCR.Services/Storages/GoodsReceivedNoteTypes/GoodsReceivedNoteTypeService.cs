using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Services.Storages.GoodsReceivedNoteTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.Storages.GoodsReceivedNoteTypes
{
    public class GoodsReceivedNoteTypeService(
    IRepository<GoodsReceivedNoteType> repository,
    IMapper mapper,
    IRepository<GoodsReceivedNote> goodsReceivedNoteRepository) : IGoodsReceivedNoteTypeService

    {
        public async Task<IQueryable<GoodsReceivedNoteTypeViewModel>> GetAll()
        {
            var goodsReceivedNoteTypes = await Task.Run(() => repository.Queryable().Where(x => !x.Delete));

            return goodsReceivedNoteTypes.ProjectTo<GoodsReceivedNoteTypeViewModel>(mapper.ConfigurationProvider);
        }

        public async Task<GoodsReceivedNoteType> Add(PostGoodsReceivedNoteTypeViewModel model)
        {
            var existCode = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Code.ToLower() == model.Code.ToLower());
            if (existCode)
            {
                throw new Exception($"Mã loại phiếu nhập kho {model.Code} đã tồn tại trong hệ thống!");
            }

            var existName = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Name.ToLower() == model.Name.ToLower());
            if (existName)
            {
                throw new Exception($"Tên loại phiếu nhập kho {model.Name} đã tồn tại trong hệ thống!");
            }

            var newData = mapper.Map<PostGoodsReceivedNoteTypeViewModel, GoodsReceivedNoteType>(model);

            await repository.AddAsync(newData);
            await repository.SaveNowAsync();
            return newData;
        }

        public async Task<bool> Update(Guid id, PostGoodsReceivedNoteTypeViewModel model)
        {
            var existCode = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Code.ToLower() == model.Code.ToLower());
            if (existCode)
            {
                throw new Exception($"Mã loại phiếu nhập kho {model.Code} đã tồn tại trong hệ thống!");
            }

            var existName = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Name.ToLower() == model.Name.ToLower());
            if (existName)
            {
                throw new Exception($"Tên loại phiếu nhập kho {model.Name} đã tồn tại trong hệ thống!");
            }

            var goodsReceivedNoteType = await repository.FindAsync(id);
            if (goodsReceivedNoteType is not { Delete: false }) return false;
            goodsReceivedNoteType = mapper.Map(model, goodsReceivedNoteType);

            goodsReceivedNoteType.UpdateDate = DateTime.Now;
            await repository.UpdateAsync(goodsReceivedNoteType);
            await repository.SaveNowAsync();
            return true;
        }

        public async Task<bool> Delete(Guid id)
        {
            if (goodsReceivedNoteRepository.QueryableAsNoTracking().Any(x => !x.Delete && x.TypeId == id))
            {
                throw new Exception("loại phiếu nhập kho đã được sử dụng!");
            }

            var goodsReceivedNoteType = await repository.FindAsync(id);
            if (goodsReceivedNoteType == null) return false;
            goodsReceivedNoteType.Delete = true;
            goodsReceivedNoteType.UpdateDate = DateTime.Now;
            await repository.UpdateAsync(goodsReceivedNoteType);
            await repository.SaveNowAsync();
            return true;
        }
    }
}