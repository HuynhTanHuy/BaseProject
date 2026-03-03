using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using MDM.BVCR.Domain.ViewModels.Identity;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Identity;
using AutoMapper;
using MDM.BVCR.Domain.PostViewModels.Identity;
using MDM.BVCR.Domain.PostViewModels.Menus;
using MDM.BVCR.Utility;
using Microsoft.EntityFrameworkCore;
using MDM.BVCR.Services.Equipments.UsageLayouts;

namespace MDM.BVCR.Services.Identity.Roles;

public class RoleService(
    RoleManager<AspNetRole> roleManager,
    UserManager<ApplicationUser> userManager,
    IRepository<AspNetRole> repository,
    IRepository<RoleMenu> menuRoleRepository,
    IHttpContextAccessor httpContextAccessor,
    IRepository<ApplicationUser> userRepository,
    IMapper mapper)
    : MDMBaseService(httpContextAccessor, userRepository, mapper), IRoleService
{
    public async Task<IQueryable<RoleViewModel>> GetAll()
    {
        var roles = GetRolesOfCurrentUser();
        var data = await Task.Run(() => repository.QueryableAsNoTracking()
            .Include(x => x.Menus)
            .ThenInclude(m => m.Menu)
            .ThenInclude(c => c.Children)
            .ToList()
        );

        if (!roles.Any(x => x.ToLower().Equals("admin")))
        {
            data = data.Where(x => x.Name.ToLower().Equals("admin")).ToList();
        }

        var result = _mapper.Map<List<AspNetRole>, List<RoleViewModel>>(data);

        return result.AsQueryable();
    }
    public async Task<List<RolesViewModel>> GetAllRolesOfUser(Guid userId)
    {
        var user = await _userRepository.FindAsync(userId)
                   ?? throw new Exception($"User với Id = {userId} không tồn tại trong hệ thống!");
        var roles = await userManager.GetRolesAsync(user);
        var roleModels = new List<RolesViewModel>();

        foreach (var item in roles)
        {
            var f = await roleManager.FindByNameAsync(item);

            var result = _mapper.Map<AspNetRole, RolesViewModel>(f);
            roleModels.Add(result);
        }

        return roleModels;
    }

    /// <summary>
    /// Dùng cho bên service Add Nhân viên.
    /// </summary>
    /// <returns></returns>
    public async Task<List<InputRoleViewModel>> GetRoleNamesIsDefault()
    {
        return await Task.Run(() => repository.Queryable().Where(x => x.IsDefault == true).Select(x => new InputRoleViewModel
        {
            Name = x.Name,
        }).ToList());
    }

    public async Task<List<InputRoleViewModel>> GetRoleNamesByRoleName(string roleName)
    {
        return await Task.Run(() => repository.Queryable().Where(x => x.Name == roleName)
            .Select(x => new InputRoleViewModel()
            {
                Name = x.Name,
            }).ToList());
    }

    public async Task<List<string>> GetRolesOfUser(Guid userId)
    {
        var user = await _userRepository.FindAsync(userId)
                   ?? throw new Exception($"User với Id = ${userId} không tồn tại trong hệ thống!");
        var roles = await userManager.GetRolesAsync(user);
        return [.. roles];
    }

    public async Task<List<Guid>> GetRoleIdsOfUser(Guid userId)
    {
        var user = await _userRepository.FindAsync(userId)
                   ?? throw new Exception($"User với Id = ${userId} không tồn tại trong hệ thống!");
        var roles = await userManager.GetRolesAsync(user);
        var roleIds = new List<Guid>();
        foreach (var item in roles)
        {
            var f = await roleManager.FindByNameAsync(item);
            roleIds.Add(f.Id);
        }
        return [.. roleIds];
    }

    public async Task<bool> AddMenusInRole(Guid roleId, List<PostMenuRoleViewModel> listMenu)
    {
        if (listMenu.Count == 0) return false;
        var data = menuRoleRepository.Queryable().Where(x => x.RoleId == roleId);
        if (data.Any())
        {
            foreach (var item in data)
            {
                menuRoleRepository.Delete(item);
            }
        }
        var listRoleMenus = listMenu.Select(item => new RoleMenu { MenuId = item.MenuId, RoleId = roleId }).ToList();
        await menuRoleRepository.AddRangeAsync(listRoleMenus);
        await menuRoleRepository.SaveNowAsync();
        return true;
    }

    public async Task<RoleViewModel> Add(PostRoleViewModel model)
    {
        //if(_repository.Queryable().Any(x => x.IsDefault == true && model.ISDEFAULT == true))
        //{
        //    throw new Exception("Đã có Role là mặc định tồn tại trong hệ thống.");
        //}
        var check = repository.Queryable().Any(x => x.Name.ToLower().Equals(model.Name.ToLower()));
        if (check) throw new Exception($"{model.Name} đã có trong hệ thống.");
        var newData = new AspNetRole
        {
            Name = model.Name,
            NormalizedName = model.Name.ToUpper(),
            IsDefault = model.IsDefault,
            ConcurrencyStamp = GuidComb.GenerateComb().ToString()
        };

        await roleManager.CreateAsync(newData);

        return new RoleViewModel
        {
            Id = newData.Id,
            Name = newData.Name,
            IsDefault = newData.IsDefault
        };
    }

    //public async Task<bool> UpdateUserRole(Guid userId, List<InputRoleViewModel> listRole)
    //{
    //    var user = await _userRepository.FindAsync(userId);

    //    var roles = await userManager.GetRolesAsync(user);
    //    var roleNames = listRole.Select(item => item.Name).ToList();

    //    foreach (var roleName in roleNames)
    //    {
    //        var check = await roleManager.RoleExistsAsync(roleName);
    //        if (check == false)
    //        {
    //            throw new Exception($"{roleName} không tồn tại trong hệ thống.");
    //        }
    //    }

    //    var result = await userManager.RemoveFromRolesAsync(user, [.. roles]);
    //    if (!result.Succeeded) return false;
    //    {
    //        var check = await userManager.AddToRolesAsync(user, roleNames);
    //        if (check.Succeeded)
    //        {
    //            return true;
    //        }

    //        await userManager.AddToRolesAsync(user, roles);
    //    }

    //    return false;
    //}

    public async Task<bool> UpdateUserRole(Guid userId, List<InputRoleViewModel> listRole)
    {
        var user = await _userRepository.FindAsync(userId);
        if (user == null)
            throw new Exception($"User {userId} không tồn tại.");

        var allRoles = await roleManager.Roles.ToListAsync();

        var targetRoles = new List<string>();
        foreach(var roleInput in listRole)
        {
            var role = allRoles.FirstOrDefault(r => r.Id == roleInput.RoleId);
            if (role == null)
                throw new Exception($"{roleInput.RoleId} không tồn tại trong hệ thống.");
            targetRoles.Add(role.Name);
        }

        var existingRoles = await userManager.GetRolesAsync(user);
        var removeResult = await userManager.RemoveFromRolesAsync(user, existingRoles);
        if (!removeResult.Succeeded)
            return false;

        var addResult = await userManager.AddToRolesAsync(user, targetRoles);
        if (!addResult.Succeeded)
        {
            await userManager.AddToRolesAsync(user, existingRoles);
            return false;
        }

        return true;
    }

    public async Task<bool> Update(Guid id, PostRoleViewModel model)
    {
        var role = await repository.FindAsync(id);

        if (repository.Queryable().Any(x => x.Id != id && x.Name.ToLower().Equals(model.Name.ToLower())))
        {
            throw new Exception($"{model.Name} đã tồn tại trong hệ thống");
        }

        if (repository.Queryable().Count(x => x.IsDefault == true) == 1 && role.IsDefault && model.IsDefault == false)
        {
            throw new Exception("Hệ thống phải có ít nhất 1 role được set là mặc định");
        }

        if (role == null) return false;
        role.Name = model.Name;
        role.NormalizedName = model.Name.ToUpper();
        role.IsDefault = model.IsDefault;

        await repository.UpdateAsync(role);
        await repository.SaveNowAsync();
        return true;
    }
}