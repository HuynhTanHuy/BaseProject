using System.Collections.Generic;
using System.IO;
using System.Linq;
using MDM.BVCR.Core.Models.Files;

namespace MDM.BVCR.Services.Helpers
{
    public static class FileHelper
    {
        public static string GetEquipmentImagePath(ICollection<EquipmentFile> files)
        {
            if (files == null || !files.Any())
                return null;

            var mainImage = files.FirstOrDefault(x => x.UploadFile.IsMain)?.UploadFile;
            if (mainImage == null)
                return null;

            var path = Path.Combine(mainImage.Path, mainImage.Name);
            return path.Replace("\\", "/");
        }
    }
}
