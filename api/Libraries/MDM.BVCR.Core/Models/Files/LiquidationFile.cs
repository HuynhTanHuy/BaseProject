using MDM.BVCR.Core.Models.Storages;

namespace MDM.BVCR.Core.Models.Files
{
    public class LiquidationFile : Entity
    {
        /// <summary>
        /// Id tài liệu
        /// </summary>
        public Guid UploadFileId { get; set; }

        /// <summary>
        /// Tài liệu
        /// </summary>
        public virtual UploadFile UploadFile { get; set; }

        /// <summary>
        /// Id thanh lý
        /// </summary>
        public Guid LiquidationId { get; set; }

        /// <summary>
        /// Thanh lý
        /// </summary>
        public virtual Liquidation Liquidation { get; set; }
    }
}
