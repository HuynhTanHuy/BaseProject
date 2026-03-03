using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Core.Repositories;
using MDM.BVCR.Domain.ViewModels.Suppliers;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Suppliers.Places
{
    public class PlaceService : IPlaceService
    {
        private readonly IRepository<Place> _placeRepository;
        private readonly IMapper _mapper;

        public PlaceService(
            IRepository<Place> placeRepository,
            IMapper mapper)
        {
            _placeRepository = placeRepository;
            _mapper = mapper;
        }

        public async Task<List<PlaceViewModel>> GetAll()
        {
            return await _placeRepository.QueryableAsNoTracking()
                .Where(x => !x.Delete)
                .ProjectTo<PlaceViewModel>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<List<PlaceViewModel>> Grouped()
        {
            var data = await _placeRepository.QueryableAsNoTracking()
                .Where(x => !x.Delete)
                .ToListAsync();

            var result = data
                .GroupBy(x => new { x.ProvinceCodeTMS, x.ProvinceCodeBNV, x.ProvinceName })
                .Select(g => new PlaceViewModel
                {
                    Id = Guid.NewGuid(),
                    ProvinceCodeTMS = g.Key.ProvinceCodeTMS,
                    ProvinceCodeBNV = g.Key.ProvinceCodeBNV,
                    ProvinceName = g.Key.ProvinceName,
                    Wards = g.Select(w => new WardViewModel
                    {
                        Id = w.Id,
                        WardCode = w.WardCode,
                        WardName = w.WardName
                    }).ToList()
                })
                .ToList();

            return result;
        }
    }
}
