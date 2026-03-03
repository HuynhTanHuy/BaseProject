using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Domain.ViewModels.Equipments
{
    public class FundingSourceViewModel : ViewModelEntity
    {
        /// <summary>
        /// Mã BHYT
        /// </summary>
        public string CodeBHYT { get; set; }
        /// <summary>
        /// Mã nguồn kinh phí
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên nguồn kinh phí
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        public bool IsUsing { get; set; }
    }
}
