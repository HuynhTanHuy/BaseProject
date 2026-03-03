namespace MDM.BVCR.Services.ExportFile
{
    public interface IFileConvertService
    {
        Task<byte[]> ConvertDocxToPdf(byte[] wordBytes);
    }
}
