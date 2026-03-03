using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Storages.InventoryDepartments
{
    public class InventoryDepartmentService(IMapper mapper, IRepository<InventoryDepartment> repository)
        : IInventoryDepartmentService
    {
        public async Task<IQueryable<InventoryDepartmentViewModel>> GetAll()
        {
            var inventoryDepartments = await Task.Run(() => repository.QueryableAsNoTracking()
                .Include(x => x.Department)
                .Include(x => x.Staff)
                .Include(x => x.Staffs).ThenInclude(x=>x.Staff)
                .Where(x => !x.Delete));

            return inventoryDepartments.ProjectTo<InventoryDepartmentViewModel>(mapper.ConfigurationProvider);
        }

        public async Task<List<InventoryDepartmentViewModel>> Add(List<PostInventoryDepartmentViewModel> models)
        {
            if (models.Count()==0)
            {
                throw new Exception($"Danh sách rỗng. Vui lòng kiểm tra lại!");
            }
            foreach (var model in models)
            {
                //var checkInventoryDepartment= await repository.Queryable().Where(x=>x.DepartmentId.Equals(x=>x))
                //if ()
                //{

                //}    
                var newData = mapper.Map<PostInventoryDepartmentViewModel, InventoryDepartment>(model);
                newData.Staffs = model.Staffs.Select(x => new InventoryScheduleStaff
                {
                    InventoryDepartmentId = newData.Id,
                    StaffId = x.StaffId
                }).ToList();

                newData.Equipments = model.Equipments.Select(x => new InventoryEquipment
                {
                    InventoryDepartmentId = newData.Id,
                    EquipmentId = x.EquipmentId
                }).ToList();
                await repository.AddAsync(newData);
            }
            await repository.SaveNowAsync();

            var inventoryDepartments = await repository.QueryableAsNoTracking()
                .Include(x => x.Department)
                .Include(x => x.Staff)
                .Where(x => !x.Delete && x.InventoryScheduleId.Equals(models.FirstOrDefault().InventoryScheduleId)).ToListAsync();
            return mapper.Map<List<InventoryDepartmentViewModel>>(inventoryDepartments);
        }
    }
}
