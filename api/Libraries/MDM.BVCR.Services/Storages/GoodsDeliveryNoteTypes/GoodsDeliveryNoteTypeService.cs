using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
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
    public class GoodsDeliveryNoteTypeService(
    IRepository<GoodsDeliveryNoteType> repository,
    IMapper mapper,
    IRepository<GoodsDeliveryNote> goodsDeliveryNoteRepository) : IGoodsDeliveryNoteTypeService

    {
        public async Task<IQueryable<GoodsDeliveryNoteTypeViewModel>> GetAll()
        {
            var goodsDeliveryNoteTypes = await Task.Run(() => repository.Queryable().Where(x => !x.Delete));

            return goodsDeliveryNoteTypes.ProjectTo<GoodsDeliveryNoteTypeViewModel>(mapper.ConfigurationProvider);
        }

        public async Task<GoodsDeliveryNoteType> Add(PostGoodsDeliveryNoteTypeViewModel model)
        {
            var existCode = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Code.ToLower() == model.Code.ToLower());
            if (existCode)
            {
                throw new Exception($"Mã loại phiếu xuất kho {model.Code} đã tồn tại trong hệ thống!");
            }

            var existName = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Name.ToLower() == model.Name.ToLower());
            if (existName)
            {
                throw new Exception($"Tên loại phiếu xuất kho {model.Name} đã tồn tại trong hệ thống!");
            }

            var newData = mapper.Map<PostGoodsDeliveryNoteTypeViewModel, GoodsDeliveryNoteType>(model);

            await repository.AddAsync(newData);
            await repository.SaveNowAsync();
            return newData;
        }

        public async Task<bool> Update(Guid id, PostGoodsDeliveryNoteTypeViewModel model)
        {
            var existCode = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Code.ToLower() == model.Code.ToLower());
            if (existCode)
            {
                throw new Exception($"Mã loại phiếu xuất kho {model.Code} đã tồn tại trong hệ thống!");
            }

            var existName = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Name.ToLower() == model.Name.ToLower());
            if (existName)
            {
                throw new Exception($"Tên loại phiếu xuất kho {model.Name} đã tồn tại trong hệ thống!");
            }

            var goodsDeliveryNoteType = await repository.FindAsync(id);
            if (goodsDeliveryNoteType is not { Delete: false }) return false;
            goodsDeliveryNoteType = mapper.Map(model, goodsDeliveryNoteType);

            goodsDeliveryNoteType.UpdateDate = DateTime.Now;
            await repository.UpdateAsync(goodsDeliveryNoteType);
            await repository.SaveNowAsync();
            return true;
        }

        public async Task<bool> Delete(Guid id)
        {
            if (goodsDeliveryNoteRepository.QueryableAsNoTracking().Any(x => !x.Delete && x.TypeId == id))
            {
                throw new Exception("loại phiếu xuất kho đã được sử dụng!");
            }

            var goodsDeliveryNoteType = await repository.FindAsync(id);
            if (goodsDeliveryNoteType == null) return false;
            goodsDeliveryNoteType.Delete = true;
            goodsDeliveryNoteType.UpdateDate = DateTime.Now;
            await repository.UpdateAsync(goodsDeliveryNoteType);
            await repository.SaveNowAsync();
            return true;
        }
    }
}