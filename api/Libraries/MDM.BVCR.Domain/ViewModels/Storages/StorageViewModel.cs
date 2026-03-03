namespace MDM.BVCR.Domain.ViewModels.Storages
{
    public class StorageViewModel : ViewModelEntityNotDelete
    {
        /// <summary>
        /// Mã kho
        /// </summary>       
        public string Code { get; set; }

        /// <summary>
        /// Tên kho
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Tên người quản lí
        /// </summary>
        public string Management { get; set; }
    }
}
