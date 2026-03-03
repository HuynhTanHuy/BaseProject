using MDM.BVCR.Core.Interfaces;

namespace MDM.BVCR.Core.Models.Suppliers
{
    /// <summary>
    /// Bảng mã đơn vị hành chính do tổng cục thống kê ban hành
    /// </summary>
    public class Place : AuditedEntity
    {
        public string ProvinceCodeBNV { get; set; }
        public string ProvinceCodeTMS { get; set; }
        public string ProvinceName { get; set; }
        public string WardCode { get; set; }
        public string WardName { get; set; }
    }
}
