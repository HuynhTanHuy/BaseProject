using AutoMapper;
using MDM.BVCR.Core;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Files;
using MDM.BVCR.Utility.Enums.Files;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Resolvers
{
    public class ErrorExpressionImagesResolver : IValueResolver<Equipment, EquipmentViewModel, List<UploadFileInfoViewModel>>
    {
        private readonly MDMDbContext _context;
        private readonly IMapper _mapper;

        public ErrorExpressionImagesResolver(MDMDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public List<UploadFileInfoViewModel> Resolve(Equipment source, EquipmentViewModel destination, List<UploadFileInfoViewModel> destMember, ResolutionContext context)
        {
            // 1. Ảnh từ Equipment.Files
            var equipmentFiles = source.Files
                .Where(x => !x.UploadFile.Delete && x.UploadFile.Type == UploadFileType.ErrorExpression)
                .Select(x => x.UploadFile)
                .ToList();

            // 2. Ảnh từ RepairRequest.Files
            var repairRequestFiles = _context.RepairRequests
                .Include(r => r.Files)
                .ThenInclude(f => f.UploadFile)
                .Where(r => r.EquipmentId == source.Id)
                .SelectMany(r => r.Files)
                .Where(f => !f.UploadFile.Delete && f.UploadFile.Type == UploadFileType.ErrorExpression)
                .Select(f => f.UploadFile)
                .ToList();

            var combined = equipmentFiles.Concat(repairRequestFiles)
                                         .Distinct()
                                         .ToList();

            return _mapper.Map<List<UploadFileInfoViewModel>>(combined);
        }
    }
}