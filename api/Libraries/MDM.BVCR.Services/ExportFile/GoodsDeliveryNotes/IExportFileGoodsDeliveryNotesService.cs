namespace MDM.BVCR.Services.ExportFile.GoodsDeliveryNotes
{
    public interface IExportFileGoodsDeliveryNotesService
    {
        Task<byte[]> ExportGoodsDeliveryNote(Guid id, Guid monitorId, Guid fileWordId);
    }
}
