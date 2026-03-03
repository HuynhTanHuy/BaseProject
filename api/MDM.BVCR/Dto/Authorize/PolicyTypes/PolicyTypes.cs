namespace MDM.BVCR.Dto.Authorize.PolicyTypes
{
    public class PolicyTypes
    {
        public static string GeneratePolicyType(string permission)
        {
            return $"{permission}.Policy";
        }

        public static class HanMuc
        {
            public const string VIEW = "HanMuc.View.Policy";
            public const string ADD = "HanMuc.Add.Policy";
            public const string EDIT = "HanMuc.Edit.Policy";
            public const string DELETE = "HanMuc.Delete.Policy";
        }

        public static class KhoaPhong
        {
            public const string VIEW = "KhoaPhong.View.Policy";
            public const string ADD = "KhoaPhong.Add.Policy";
            public const string EDIT = "KhoaPhong.Edit.Policy";
            public const string DELETE = "KhoaPhong.Delete.Policy";
        }

        public static class NhanVien
        {
            public const string VIEW = "NhanVien.View.Policy";
            public const string ADD = "NhanVien.Add.Policy";
            public const string EDIT = "NhanVien.Edit.Policy";
            public const string DELETE = "NhanVien.Delete.Policy";
        }

        public static class ChucVu
        {
            public const string VIEW = "ChucVu.View.Policy";
            public const string ADD = "ChucVu.Add.Policy";
            public const string EDIT = "ChucVu.Edit.Policy";
            public const string DELETE = "ChucVu.Delete.Policy";
        }

        public static class Menu
        {
            public const string VIEW = "Menu.View.Policy";
            public const string ADD = "Menu.Add.Policy";
            public const string EDIT = "Menu.Edit.Policy";
            public const string DELETE = "Menu.Delete.Policy";
        }

        public static class TrangThietBi
        {
            public const string VIEW = "TrangThietBi.View.Policy";
            public const string ADD = "TrangThietBi.Add.Policy";
            public const string EDIT = "TrangThietBi.Edit.Policy";
            public const string DELETE = "TrangThietBi.Delete.Policy";
        }

        public static class PhieuBaoHong
        {
            public const string VIEW = "PhieuBaoHong.View.Policy";
            public const string ADD = "PhieuBaoHong.Add.Policy";
            public const string EDIT = "PhieuBaoHong.Edit.Policy";
            public const string DELETE = "PhieuBaoHong.Delete.Policy";
        }

        public static class PhieuNhapKho
        {
            public const string VIEW = "PhieuNhapKho.View.Policy";
            public const string ADD = "PhieuNhapKho.Add.Policy";
            public const string EDIT = "PhieuNhapKho.Edit.Policy";
            public const string DELETE = "PhieuNhapKho.Delete.Policy";
        }
    }
}
