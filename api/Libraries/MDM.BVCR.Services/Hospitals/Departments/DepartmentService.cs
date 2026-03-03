using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Domain.PostViewModels.Hospitals;
using MDM.BVCR.Domain.ViewModels.Hospitals;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Hospitals.Departments;

public class DepartmentService(
    IRepository<Department> repository,
    IMapper mapper,
    IRepository<Staff> staffRepository, IRepository<EquipmentManagement> equipmentManagementRepository) : IDepartmentService
{
    public async Task<IQueryable<DepartmentViewModel>> GetAll()
    {
        var departments = await Task.Run(() => repository.QueryableAsNoTracking()
            .Include(x => x.Hospital)
            .Where(x => x.Delete == false));

        return departments.ProjectTo<DepartmentViewModel>(mapper.ConfigurationProvider);
    }

    public async Task<Department> Add(PostDepartmentViewModel model)
    {
        var checkExistCode = await repository.QueryableAsNoTracking()
            .FirstOrDefaultAsync(x => !x.Delete && x.Code.Trim() == model.Code.Trim() && x.Hospital.Id == model.HospitalId);
        if (checkExistCode != null)
        {
            throw new Exception("Mã khoa/phòng đã tồn tại.");
        }

        var newData = mapper.Map<PostDepartmentViewModel, Department>(model);

        await repository.AddAsync(newData);
        await repository.SaveNowAsync();
        return newData;
    }

    public async Task<bool> Delete(Guid id)
    {
        if( staffRepository.QueryableAsNoTracking().Any(x => !x.Delete && x.DepartmentId == id) || equipmentManagementRepository.QueryableAsNoTracking().Any(x => !x.Delete && x.DepartmentId == id))
        {
            throw new Exception("Khoa phòng đã được sử dụng. Không thể xóa!");
        }

        var department = await repository.FindAsync(id);
        if (department == null) return false;
        department.Delete = true;
        department.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(department);
        await repository.SaveNowAsync();

        return true;
    }

    public async Task<bool> Update(Guid id, PostDepartmentViewModel model)
    {
        if (repository.Queryable().Include(x => x.Hospital)
            .Any(x => x.Delete == false && x.Id != id && x.Code.Trim() == model.Code.Trim()
                      && x.Hospital.Delete == false && x.Hospital.Id == model.HospitalId))
        {
            throw new Exception("Mã khoa đã tồn tại.");
        }
            
        var data = await repository.FindAsync(id);
        if (data == null) return false;
        if (data.HospitalId != model.HospitalId)
            return false;

        data = mapper.Map(model, data);
        data.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(data);
        await repository.SaveNowAsync();
        return true;
    }
}