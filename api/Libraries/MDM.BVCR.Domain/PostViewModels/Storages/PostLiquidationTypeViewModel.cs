namespace MDM.BVCR.Domain.PostViewModels.Storages
{
    public class PostLiquidationTypeViewModel
    {
        /// <summary>
        /// Mã
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Giá trị từ
        /// </summary>
        public decimal FromValue { get; set; }

        /// <summary>
        /// Giá trị đến
        /// </summary>
        public decimal ToValue { get; set; }

        /// <summary>
        /// ghi chú
        /// </summary>
        public string Note { get; set; }

        public bool IsUsing { get; set; }
    }
}
