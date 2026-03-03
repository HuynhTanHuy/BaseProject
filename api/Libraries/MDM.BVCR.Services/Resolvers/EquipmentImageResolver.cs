using AutoMapper;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;

namespace MDM.BVCR.Services.Resolvers
{
    public class EquipmentImageResolver : IValueResolver<RepairRequest, RepairRequestViewModel, string>
    {
        public string Resolve(RepairRequest source, RepairRequestViewModel destination, string destMember, ResolutionContext context)
        {
            var equipmentImage = source.Equipment.Files.FirstOrDefault(x => x.UploadFile.IsMain)?.UploadFile;
            var path = equipmentImage != null ? Path.Combine(equipmentImage.Path, equipmentImage.Name) : null;
            var uri = path?.Replace("\\", "/");
            return uri;
        }
    }
}
