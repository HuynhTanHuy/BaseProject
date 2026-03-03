using Microsoft.AspNetCore.Identity;
using MDM.BVCR.Utility;
using MDM.BVCR.Domain.PostViewModels.Identity;
using MDM.BVCR.Domain.ViewModels.Identity;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Identity;

namespace MDM.BVCR.Services.Identity.Claims;

public class ClaimService(
    IRepository<IdentityRoleClaim<Guid>> repository,
    IRepository<AspNetRole> roleRepository)
    : MDMBaseService, IClaimService
{
    public Task<IQueryable<ClaimViewModel>> GetAll()
    {
        var queryable = from claim in repository.QueryableAsNoTracking()
            join role in roleRepository.QueryableAsNoTracking() on claim.RoleId equals role.Id
            select new ClaimViewModel
            {
                Id = claim.Id,
                RoleId = claim.RoleId,
                RoleName = role.Name,
                Type = claim.ClaimType,
                Value = claim.ClaimValue
            };

        return Task.FromResult(queryable);
    }

    public async Task<bool> AddClaimsInRole(PostClaimViewModel model)
    {
        if (model.Values.Count == 0)
        {
            throw new Exception("Danh sách tên bị trống.");
        }

        var roleClaims = (from value in model.Values where repository.QueryableAsNoTracking()
            .Any(x => x.ClaimValue.ToLower().Trim() == value.ToLower().Trim()) select new IdentityRoleClaim<Guid> { RoleId = model.RoleId, ClaimType = CustomClaimTypes.Permission, ClaimValue = value, }).ToList();
        if (roleClaims.Count == 0) return false;
        await repository.AddRangeAsync(roleClaims);
        await repository.SaveNowAsync();
        return true;
    }
}