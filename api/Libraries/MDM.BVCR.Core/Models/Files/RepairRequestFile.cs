using MDM.BVCR.Core.Models.Lifecycles;

namespace MDM.BVCR.Core.Models.Files
{
    /// <summary>
    /// Tài liệu yêu cầu sữa chữa
    /// </summary>
    public class RepairRequestFile : Entity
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
        /// Id yêu cầu sửa chữa
        /// </summary>
        public Guid RepairRequestId { get; set; }

        /// <summary>
        /// Yêu cầu sửa chữa
        /// </summary>
        public virtual RepairRequest RepairRequest { get; set; }
    }
}
