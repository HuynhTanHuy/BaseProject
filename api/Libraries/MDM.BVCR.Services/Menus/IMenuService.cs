using MDM.BVCR.Core.Models.Menus;
using MDM.BVCR.Domain.PostViewModels.Menus;
using MDM.BVCR.Domain.ViewModels.Menus;

namespace MDM.BVCR.Services.Menus
{
    public interface IMenuService
    {
        public Task<IQueryable<MenuViewModel>> GetAll();
        public Task<IQueryable<MenuViewModel>> GetByRole();
        public Task<Menu> Add(PostMenuViewModel model);
        public Task<bool> Update(Guid id, PostMenuViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
