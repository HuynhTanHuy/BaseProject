using MDM.BVCR.Domain.PostViewModels.Identity;
using MDM.BVCR.Domain.PostViewModels.Menus;
using MDM.BVCR.Domain.ViewModels.Identity;

namespace MDM.BVCR.Services.Identity.Roles
{
    public interface IRoleService
    {
        public Task<IQueryable<RoleViewModel>> GetAll();
        public Task<List<RolesViewModel>> GetAllRolesOfUser(Guid userId);

        public Task<List<InputRoleViewModel>> GetRoleNamesIsDefault();

        public Task<List<InputRoleViewModel>> GetRoleNamesByRoleName(string roleName);

        public Task<List<string>> GetRolesOfUser(Guid userId);

        public Task<List<Guid>> GetRoleIdsOfUser(Guid userId);

        public Task<RoleViewModel> Add(PostRoleViewModel model);

        public Task<bool> UpdateUserRole(Guid userId, List<InputRoleViewModel> listRole);

        public Task<bool> Update(Guid id, PostRoleViewModel model);

        public Task<bool> AddMenusInRole(Guid roleId, List<PostMenuRoleViewModel> listMenu);
    }
}
