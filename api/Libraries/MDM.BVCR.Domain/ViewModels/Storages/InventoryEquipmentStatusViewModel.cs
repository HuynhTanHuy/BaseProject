using MDM.BVCR.Utility.Enums.Equipments;
using Newtonsoft.Json;

namespace MDM.BVCR.Domain.ViewModels.Storages
{
    /// <summary>
    /// Tình trạng thiết bị kiểm kê
    /// </summary>
    public class InventoryEquipmentStatusViewModel : ViewModelEntityId
    {
        /// <summary>
        /// Mã lịch
        /// </summary>
        [JsonProperty(nameof(ScheduleCode))]
        public string ScheduleCode { get; set; }
        
        /// <summary>
        /// Tên lịch
        /// </summary>
        [JsonProperty(nameof(ScheduleName))]
        public string ScheduleName { get; set; }
        
        /// <summary>
        /// Id thiết bị kiểm kê
        /// </summary>
        [JsonProperty(nameof(InventoryEquipmentId))]
        public Guid InventoryEquipmentId { get; set; }

        /// <summary>
        /// Tình trạng thiết bị
        /// </summary>
        [JsonProperty(nameof(Condition))]
        public EquipmentCondition Condition { get; set; }

        /// <summary>
        /// Id Người kiểm kê
        /// </summary>
        [JsonProperty(nameof(StaffId))]
        public Guid StaffId { get; set; }

        /// <summary>
        /// Tên người kiểm kê
        /// </summary>
        [JsonProperty(nameof(StaffName))]
        public string StaffName { get; set; }

        /// <summary>
        /// Thời gian kiểm kê
        /// </summary>
        [JsonProperty(nameof(Date))]
        public DateTime Date { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        [JsonProperty(nameof(Note))]
        public string Note { get; set; }
    }
}
