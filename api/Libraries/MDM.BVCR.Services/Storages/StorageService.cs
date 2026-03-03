using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages
{
    public class StorageService : IStorageService
    {
        private readonly IRepository<Storage> _repository;
        private readonly IMapper _mapper;

        public StorageService(IRepository<Storage> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IQueryable<StorageViewModel>> GetAll()
        {
            var storages = await Task.Run(() => _repository.Queryable().Where(x => !x.Delete));

            return storages.ProjectTo<StorageViewModel>(_mapper.ConfigurationProvider);
        }
    }
}
