using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.GMDN;
using MDM.BVCR.Services.Equipments.EquipmentGroups;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.Equipments.GMDN
{
    public class EquipmentGMDNService(IRepository<EquipmentGMDN> repository,
    IHttpContextAccessor httpContextAccessor,
    IRepository<ApplicationUser> userRepository,
    IMapper mapper,
    IRepository<EquipmentGMDN> equipmentRepository)
    : MDMBaseService(httpContextAccessor, userRepository, mapper), IEquipmentGMDNService
    {


        public async Task<IQueryable<EquipmentGMDNViewModel>> GetAll()
        {
            var equipmentGMDN = await Task.Run(() => repository.Queryable());

            return equipmentGMDN.ProjectTo<EquipmentGMDNViewModel>(_mapper.ConfigurationProvider);
        }

        //public async Task<EquipmentGroup> Add(PostEquipmentGroupViewModel model)
        //{
        //    var existCode = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Code.ToLower() == model.Code.ToLower());
        //    if (existCode)
        //    {
        //        throw new Exception($"Mã nhóm thiết bị {model.Code} đã tồn tại trong hệ thống!");
        //    }

        //    var existName = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Name.ToLower() == model.Name.ToLower());
        //    if (existName)
        //    {
        //        throw new Exception($"Tên nhóm thiết bị {model.Name} đã tồn tại trong hệ thống!");
        //    }

        //    var newData = _mapper.Map<PostEquipmentGroupViewModel, EquipmentGroup>(model);

        //    await repository.AddAsync(newData);
        //    await repository.SaveNowAsync();
        //    return newData;
        //}

        //public async Task<bool> Update(Guid id, PostEquipmentGroupViewModel model)
        //{
        //    var existCode = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Code.ToLower() == model.Code.ToLower());
        //    if (existCode)
        //    {
        //        throw new Exception($"Mã nhóm thiết bị {model.Code} đã tồn tại trong hệ thống!");
        //    }

        //    var existName = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Name.ToLower() == model.Name.ToLower());
        //    if (existName)
        //    {
        //        throw new Exception($"Tên nhóm thiết bị {model.Name} đã tồn tại trong hệ thống!");
        //    }

        //    var equipmentGroup = await repository.FindAsync(id);
        //    if (equipmentGroup is not { Delete: false }) return false;
        //    equipmentGroup = _mapper.Map(model, equipmentGroup);

        //    equipmentGroup.UpdateDate = DateTime.Now;
        //    await repository.UpdateAsync(equipmentGroup);
        //    await repository.SaveNowAsync();
        //    return true;
        //}

        //public async Task<bool> Delete(Guid id)
        //{
        //    if (equipmentRepository.QueryableAsNoTracking().Any(x => !x.Delete && x.EquipmentGroupId == id))
        //    {
        //        throw new Exception("Nhóm thiết bị đã được sử dụng!");
        //    }

        //    var equipmentGroup = await repository.FindAsync(id);
        //    if (equipmentGroup == null) return false;
        //    equipmentGroup.Delete = true;
        //    equipmentGroup.UpdateDate = DateTime.Now;
        //    await repository.UpdateAsync(equipmentGroup);
        //    await repository.SaveNowAsync();
        //    return true;
        //}

    }
}