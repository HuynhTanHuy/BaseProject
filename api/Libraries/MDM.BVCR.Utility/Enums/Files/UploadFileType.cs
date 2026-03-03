using System.ComponentModel;

namespace MDM.BVCR.Utility.Enums.Files
{
    /// <summary>
    /// Loại tài liệu
    /// </summary>
    public enum UploadFileType
    {
        [Description("Tài liệu pháp lí")]
        LegalDocument,

        [Description("Tài liệu kĩ thuật")]
        TechnicalDocument,

        [Description("Ảnh thiết bị")]
        EquipmentImage,

        [Description("Biểu hiện lỗi")]
        ErrorExpression,

        [Description("Khác")]
        Other,

        [Description("Thanh lý")]
        Liquidation,

        [Description("Ảnh đại diện")]
        Avatar
    }
}
