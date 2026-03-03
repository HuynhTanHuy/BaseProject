using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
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
    public class PartnerTypeService(
    IRepository<PartnerType> repository,
    IMapper mapper,
    IRepository<Contract> contractRepository) : IPartnerTypeService
    {
        public async Task<IQueryable<PartnerTypeViewModel>> GetAll()
        {
            var partnerTypes = await Task.Run(() => repository.Queryable().Where(x => !x.Delete));

            return partnerTypes.ProjectTo<PartnerTypeViewModel>(mapper.ConfigurationProvider);
        }

        public async Task<PartnerType> Add(PostPartnerTypeViewModel model)
        {
            var existCode = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Code.ToLower() == model.Code.ToLower());
            if (existCode)
            {
                throw new Exception($"Mã loại đối tác {model.Code} đã tồn tại trong hệ thống!");
            }

            var existName = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Name.ToLower() == model.Name.ToLower());
            if (existName)
            {
                throw new Exception($"Tên loại đối tác {model.Name} đã tồn tại trong hệ thống!");
            }

            var newData = mapper.Map<PostPartnerTypeViewModel, PartnerType>(model);

            await repository.AddAsync(newData);
            await repository.SaveNowAsync();
            return newData;
        }

        public async Task<bool> Update(Guid id, PostPartnerTypeViewModel model)
        {
            var existCode = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Code.ToLower() == model.Code.ToLower());
            if (existCode)
            {
                throw new Exception($"Mã loại đối tác {model.Code} đã tồn tại trong hệ thống!");
            }

            var existName = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Name.ToLower() == model.Name.ToLower());
            if (existName)
            {
                throw new Exception($"Tên loại đối tác {model.Name} đã tồn tại trong hệ thống!");
            }

            var PartnerType = await repository.FindAsync(id);
            if (PartnerType is not { Delete: false }) return false;
            PartnerType = mapper.Map(model, PartnerType);

            PartnerType.UpdateDate = DateTime.Now;
            await repository.UpdateAsync(PartnerType);
            await repository.SaveNowAsync();
            return true;
        }

        public async Task<bool> Delete(Guid id)
        {
            if (contractRepository.QueryableAsNoTracking().Any(x => !x.Delete && x.PartnerTypeId == id))
            {
                throw new Exception("loại đối tác đã được sử dụng!");
            }

            var PartnerType = await repository.FindAsync(id);
            if (PartnerType == null) return false;
            PartnerType.Delete = true;
            PartnerType.UpdateDate = DateTime.Now;
            await repository.UpdateAsync(PartnerType);
            await repository.SaveNowAsync();
            return true;
        }
    }
}
