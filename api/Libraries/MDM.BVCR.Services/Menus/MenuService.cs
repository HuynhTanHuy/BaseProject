using AutoMapper;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Menus;
using MDM.BVCR.Core.Repositories;
using MDM.BVCR.Domain.PostViewModels.Menus;
using MDM.BVCR.Domain.ViewModels.Menus;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Contracts;

namespace MDM.BVCR.Services.Menus;

public class MenuService(IRepository<Menu> repository, IMapper mapper, IMDMBaseService baseService) : IMenuService
{
    public async Task<IQueryable<MenuViewModel>> GetAll()
    {
        var menus = await Task.Run(() => repository.QueryableAsNoTracking()
            .Include(x => x.Children)
            .Where(x => !x.Delete)
            .ToList());

        var result = mapper.Map<List<Menu>, List<MenuViewModel>>(menus);

        return result.AsQueryable();
    }

    public async Task<IQueryable<MenuViewModel>> GetByRole()
    {
        IList<string> roles = baseService.GetRolesOfCurrentUser();

        var result = await repository.QueryableAsNoTracking().Where(x => !x.Delete && x.ParentId == null && x.Roles.Any(a1 => roles.Any(a2 => a1.Role.Name == a2)))
        .Select(x => new MenuViewModel()
        {
            Id = x.Id,
            Name = x.Name,
            Icon = x.Icon,
            IsWeb = x.IsWeb,
            Route = x.Route,
            Note = x.Note,
            Order = x.Order,
            ParentsId = x.ParentId,
            Children = x.Children.Where(c => !c.Delete && c.Roles.Any(a1 => roles.Any(a2 => a1.Role.Name == a2))).Select(c => new MenuViewModel()
            {
                Id = c.Id,
                Name = c.Name,
                Icon = c.Icon,
                IsWeb = c.IsWeb,
                Route = c.Route,
                Note = c.Note,
                Order = c.Order,
                ParentsId = c.ParentId
            }).OrderBy(c => c.Order).ToList(),
        }).OrderBy(x => x.Order)
            .ToListAsync();

        return result.AsQueryable();

    }

    public async Task<Menu> Add(PostMenuViewModel model)
    {
        var newData = mapper.Map<PostMenuViewModel, Menu>(model);

        await repository.AddAsync(newData);
        await repository.SaveNowAsync();
        return newData;
    }

    public async Task<bool> Update(Guid id, PostMenuViewModel model)
    {
        var menu = await repository.FindAsync(id);
        if (menu is not { Delete: false }) return false;
        menu = mapper.Map(model, menu);

        menu.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(menu);
        await repository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Delete(Guid id)
    {
        var menu = await repository.FindAsync(id);
        if (menu == null) return false;
        menu.Delete = true;
        menu.UpdateDate = DateTime.Now;
        await repository.SaveNowAsync();
        return true;
    }
}