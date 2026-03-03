using AutoMapper;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;
using MDM.BVCR.Utility.Enums.Files;

namespace MDM.BVCR.Services.Resolvers
{
    public class EquipmentImagesResolver : IValueResolver<Equipment, EquipmentViewModel, List<string>>
    {
        public List<string> Resolve(Equipment source, EquipmentViewModel destination, List<string> destMember, ResolutionContext context)
        {
            var equipmentImages = source.Files.Select(x => x.UploadFile).Where(x => !x.Delete && x.Type == UploadFileType.EquipmentImage)
                .Select(x =>
                {
                    var path = Path.Combine(x.Path, x.Name);
                    var uri = path.Replace("\\", "/");
                    return uri;
                }).ToList();
                
            return equipmentImages;
        }
    }
}
