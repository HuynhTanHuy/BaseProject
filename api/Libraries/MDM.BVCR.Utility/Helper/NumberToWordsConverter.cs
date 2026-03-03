using System.Text;

namespace MDM.BVCR.Services.ExportWords
{
    public static class NumberToWordsConverter
    {
        private static readonly string[] ChuSo =
        {
            "không", "một", "hai", "ba", "bốn",
            "năm", "sáu", "bảy", "tám", "chín"
        };

        private static readonly string[] DonVi =
        {
            "", "nghìn", "triệu", "tỷ"
        };

        public static string DocSoThanhChu(decimal number)
        {
            if (number == 0) return "không";

            var s = Convert.ToInt64(number);
            var result = new StringBuilder();

            int donviIndex = 0;
            while (s > 0)
            {
                int phanBaSo = (int)(s % 1000);
                if (phanBaSo != 0)
                {
                    var temp = DocBaSo(phanBaSo);
                    result.Insert(0, $"{temp} {DonVi[donviIndex]} ");
                }
                s /= 1000;
                donviIndex++;
            }

            var text = result.ToString().Trim();
            // Viết hoa chữ cái đầu, KHÔNG thêm "đồng"
            return char.ToUpper(text[0]) + text.Substring(1);
        }

        private static string DocBaSo(int number)
        {
            int tram = number / 100;
            int chuc = (number % 100) / 10;
            int donvi = number % 10;

            var sb = new StringBuilder();

            if (tram > 0)
            {
                sb.Append($"{ChuSo[tram]} trăm");
                if (chuc == 0 && donvi != 0) sb.Append(" linh");
            }

            if (chuc > 1)
            {
                sb.Append($" {ChuSo[chuc]} mươi");
                if (donvi == 1) sb.Append(" mốt");
                else if (donvi == 5) sb.Append(" lăm");
                else if (donvi != 0) sb.Append($" {ChuSo[donvi]}");
            }
            else if (chuc == 1)
            {
                sb.Append(" mười");
                if (donvi == 1) sb.Append(" một");
                else if (donvi == 5) sb.Append(" lăm");
                else if (donvi != 0) sb.Append($" {ChuSo[donvi]}");
            }
            else if (chuc == 0 && donvi > 0)
            {
                sb.Append($" {ChuSo[donvi]}");
            }

            return sb.ToString().Trim();
        }

        public static string BuildAccountDisplay(
            string accountNumber,
            string accountHolderName,
            string bankName)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                return string.Empty;

            var parts = new List<string>();

            if (!string.IsNullOrWhiteSpace(accountHolderName))
                parts.Add(accountHolderName);

            if (!string.IsNullOrWhiteSpace(bankName))
                parts.Add(bankName);

            if (parts.Count == 0)
                return accountNumber;

            return $"{accountNumber} tại ngân hàng {string.Join(", ", parts)}";
        }

        public static string ReadMoneyToVietnamese(long amount)
        {
            if (amount == 0)
                return "Không đồng";

            string[] numberText =
            {
                "không", "một", "hai", "ba", "bốn",
                "năm", "sáu", "bảy", "tám", "chín"
            };

                    string[] unitText =
                    {
                "", " nghìn", " triệu", " tỷ", " nghìn tỷ", " triệu tỷ"
            };

            string ReadTriple(int number, bool full)
            {
                int hundred = number / 100;
                int ten = (number % 100) / 10;
                int unit = number % 10;

                var result = "";

                if (full || hundred > 0)
                {
                    result += numberText[hundred] + " trăm";
                    if (ten == 0 && unit > 0)
                        result += " lẻ";
                }

                if (ten > 1)
                {
                    result += " " + numberText[ten] + " mươi";
                    if (unit == 1) result += " mốt";
                    else if (unit == 5) result += " lăm";
                    else if (unit > 0) result += " " + numberText[unit];
                }
                else if (ten == 1)
                {
                    result += " mười";
                    if (unit == 5) result += " lăm";
                    else if (unit > 0) result += " " + numberText[unit];
                }
                else if (ten == 0 && unit > 0)
                {
                    if (unit == 5 && full) result += " năm";
                    else result += " " + numberText[unit];
                }

                return result.Trim();
            }

            var parts = new List<string>();
            int unitIndex = 0;

            while (amount > 0)
            {
                int triple = (int)(amount % 1000);
                if (triple > 0)
                {
                    bool full = unitIndex > 0;
                    parts.Insert(0, ReadTriple(triple, full) + unitText[unitIndex]);
                }
                amount /= 1000;
                unitIndex++;
            }

            var resultText = string.Join(" ", parts);
            return char.ToUpper(resultText[0]) + resultText.Substring(1) + " đồng";
        }
    }
}
