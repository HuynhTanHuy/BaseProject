using AutoMapper;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.Resolvers
{
    public class InventoryEquipmentMainImagePathResolver : IValueResolver<InventoryEquipment, InventoryEquipmentViewModel, string>
    {
        public string Resolve(InventoryEquipment source, InventoryEquipmentViewModel destination, string destMember, ResolutionContext context)
        {
            if (source.Equipment?.Files == null || !source.Equipment.Files.Any())
                return null;

            var mainImage = source.Equipment.Files.FirstOrDefault(x => x.UploadFile.IsMain)?.UploadFile;

            if (mainImage == null)
                return null;

            var path = Path.Combine(mainImage.Path, mainImage.Name);
            return path.Replace("\\", "/");
        }
    }
}
