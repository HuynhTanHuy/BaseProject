using AutoMapper;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Resolvers
{
    public class RepairMainImagePathResolver : IValueResolver<RepairRequest, RepairRequestViewModel, string>
    {
        public string Resolve(RepairRequest source, RepairRequestViewModel destination, string destMember, ResolutionContext context)
        {
            var mainImage = source.Equipment.Files.FirstOrDefault(x => x.UploadFile.IsMain)?.UploadFile;
            var path = mainImage != null ? Path.Combine(mainImage.Path, mainImage.Name) : null;
            var uri = path?.Replace("\\", "/");
            return uri;
        }
    }
}
