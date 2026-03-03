using AutoMapper;
using MDM.BVCR.Core.Models.Files;
using MDM.BVCR.Domain.ViewModels.Files;

namespace MDM.BVCR.Services.Resolvers;

public class DocumentUriResolver : IValueResolver<UploadFile, UploadFileInfoViewModel, string>
{
    public string Resolve(UploadFile source, UploadFileInfoViewModel destination, string destMember, ResolutionContext context)
    {
        var path = Path.Combine(source.Path, source.Name);
        var uri = path.Replace("\\", "/");

        return uri;
    }
}