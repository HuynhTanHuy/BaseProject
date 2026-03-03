using AutoMapper;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;

namespace MDM.BVCR.Services.Resolvers
{
    public class MainImagePathResolver : IValueResolver<Equipment, EquipmentViewModel, string>
    {
        public string Resolve(Equipment source, EquipmentViewModel destination, string destMember, ResolutionContext context)
        {
            var mainImage = source.Files.FirstOrDefault(x => x.UploadFile.IsMain)?.UploadFile;
            var path = mainImage != null ? Path.Combine(mainImage.Path, mainImage.Name) : null;
            var uri = path?.Replace("\\", "/");
            return uri;
        }
    }
}
