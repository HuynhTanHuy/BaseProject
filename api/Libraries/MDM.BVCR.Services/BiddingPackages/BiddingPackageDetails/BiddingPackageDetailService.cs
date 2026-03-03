using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.BiddingPackages;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Domain.ViewModels.BiddingPackages;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.BiddingPackages.BiddingPackageDetails
{
    public class BiddingPackageDetailService: MDMBaseService, IBiddingPackageDetailService
    {
        private readonly IRepository<BiddingPackageDetail> _repository;
        private readonly Guid _currentUserId;
        private readonly IRepository<BiddingPackage> _biddingPackageRepository;
        public BiddingPackageDetailService(
            IHttpContextAccessor httpContextAccessor,
            IRepository<BiddingPackageDetail> repository,
            IRepository<BiddingPackage> biddingPackageRepository,
            IRepository<ApplicationUser> userRepository,
            IMapper mapper) : base(httpContextAccessor, userRepository, mapper)
        {
            _biddingPackageRepository = biddingPackageRepository;
            _currentUserId = GetCurrentUserId();
            _repository = repository;
        }

        public async Task<IQueryable<BiddingPackageDetailViewModel>> GetAll()
        {
            var biddingPackageDetails = _repository.QueryableAsNoTracking()
                .Include(x => x.BiddingPackage)
                .Include(x => x.EquipmentGroup)
                .Include(x => x.MaterialGroup)
                .Include(x => x.ConsumableMaterialGroup)
                .Include(x => x.ExpenseGroup)
                .Where(x => !x.Delete);

            return await Task.FromResult(
                biddingPackageDetails.ProjectTo<BiddingPackageDetailViewModel>(_mapper.ConfigurationProvider));
        }

        public async Task<IQueryable<BiddingPackageDetailViewModel>> GetByBiddingPackageId(Guid biddingPackageId)
        {
            var biddingPackageDetails = _repository.QueryableAsNoTracking()
                .Include(x => x.BiddingPackage)
                .Include(x => x.EquipmentGroup)
                .Include(x => x.MaterialGroup)
                .Include(x => x.ConsumableMaterialGroup)
                .Include(x => x.ExpenseGroup)
                .Where(x => !x.Delete && x.BiddingPackageId == biddingPackageId);

            return await Task.FromResult(
                biddingPackageDetails.ProjectTo<BiddingPackageDetailViewModel>(_mapper.ConfigurationProvider));
        }
    }
}