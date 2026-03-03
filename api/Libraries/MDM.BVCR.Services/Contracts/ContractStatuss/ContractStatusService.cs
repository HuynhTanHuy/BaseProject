using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Domain.ViewModels.Contracts;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.Contracts.ContractStatus
{
    public class ContractStatusService : MDMBaseService, IContractStatusService
    {
        private readonly IRepository<Core.Models.Contract.ContractStatus> _repository;

        private readonly Guid _currentUserId;

        public ContractStatusService(
            IRepository<Core.Models.Contract.ContractStatus> repository,
            IHttpContextAccessor httpContextAccessor,
            IRepository<ApplicationUser> userRepository,
            IMapper mapper)
            : base(httpContextAccessor, userRepository, mapper)
        {
            _repository = repository;
            _currentUserId = GetCurrentUserId();
        }

        public async Task<IQueryable<ContractStatusViewModel>> GetAll()
        {
            var contractTypes = await Task.Run(() => _repository.QueryableAsNoTracking()
                .Where(x => !x.Delete));
            return contractTypes.ProjectTo<ContractStatusViewModel>(_mapper.ConfigurationProvider);
        }
    }
}
