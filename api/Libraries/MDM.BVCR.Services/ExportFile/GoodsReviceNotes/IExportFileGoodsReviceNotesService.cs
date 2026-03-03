namespace MDM.BVCR.Services.ExportFile.GoodsReviceNotes
{
    public interface IExportFileGoodsReviceNotesService
    {
        Task<byte[]> ExportGoodsReviceNote(Guid id, Guid monitorId, Guid fileWordId);
    }
}