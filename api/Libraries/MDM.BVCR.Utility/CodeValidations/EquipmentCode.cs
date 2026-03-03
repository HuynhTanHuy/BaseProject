using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MDM.BVCR.Utility.CodeValidations
{
    public class EquipmentCode
    {
        public static bool IsValidFormat(string code, out string errorMessage)
        {
            errorMessage = "";

            if (string.IsNullOrWhiteSpace(code))
            {
                errorMessage = "Mã thiết bị không được để trống.";
                return false;
            }

            // Loại bỏ toàn bộ khoảng trắng trong chuỗi mã
            code = Regex.Replace(code, @"\s+", "");

            var pattern = @"^[A-Za-z0-9]{3}\.(\d{4}|yymm)\.[A-Z]{1}\.([^\s]+|s)$";

            if (!Regex.IsMatch(code, pattern))
            {
                errorMessage = "Mã thiết bị không đúng định dạng GGG.yymm.T.s.";
                return false;
            }

            var parts = code.Split('.');
            if (parts.Length != 4)
            {
                errorMessage = "Mã thiết bị không hợp lệ (không đủ 4 thành phần).";
                return false;
            }

            var date = parts[1];
            if (date.ToLower() == "yymm")
            {
                return true;
            }
            if (date.Length != 4 ||
                !int.TryParse(date.Substring(0, 2), out int yy) ||
                !int.TryParse(date.Substring(2, 2), out int mm))
            {
                errorMessage = "Phần yymm trong mã thiết bị không hợp lệ.";
                return false;
            }

            if (mm < 1 || mm > 12)
            {
                errorMessage = "Tháng (mm) trong yymm không hợp lệ (01–12).";
                return false;
            }

            int fullYear = yy >= 50 ? 1900 + yy : 2000 + yy;
            try
            {
                var useDate = new DateTime(fullYear, mm, 1);
            }
            catch
            {
                errorMessage = "Phần yymm không thể chuyển thành ngày hợp lệ.";
                return false;
            }

            return true;
        }

        public static bool IsDifferentFromDefault(string code, string defaultCode)
        {
            var parts = code.Split('.');
            var defaultParts = defaultCode.Split('.');

            if (parts.Length != 4 || defaultParts.Length != 4)
                return false;

            int differentCount = 0;
            for (int i = 0; i < 4; i++)
            {
                if (!string.Equals(parts[i], defaultParts[i], StringComparison.OrdinalIgnoreCase))
                {
                    differentCount++;
                }
            }

            return differentCount >= 4;
        }
    }
}