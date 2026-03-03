using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Utility.FileUtils
{
    public class ConvertFile
    {
        public static string DetectFileExtension(byte[] fileData, string originalBase64)
        {
            if (string.IsNullOrWhiteSpace(originalBase64) && (fileData == null || fileData.Length < 4))
                return ".bin";

            originalBase64 = originalBase64?.Trim() ?? string.Empty;

            //  1️⃣ Kiểm tra prefix base64 (Data URL)
            if (originalBase64.StartsWith("data:image/jpeg", StringComparison.OrdinalIgnoreCase)) return ".jpg";
            if (originalBase64.StartsWith("data:image/png", StringComparison.OrdinalIgnoreCase)) return ".png";
            if (originalBase64.StartsWith("data:image/gif", StringComparison.OrdinalIgnoreCase)) return ".gif";
            if (originalBase64.StartsWith("data:image/svg+xml", StringComparison.OrdinalIgnoreCase)) return ".svg";
            if (originalBase64.StartsWith("data:image/bmp", StringComparison.OrdinalIgnoreCase)) return ".bmp";
            if (originalBase64.StartsWith("data:image/x-icon", StringComparison.OrdinalIgnoreCase)) return ".ico";

            if (originalBase64.StartsWith("data:video/mp4", StringComparison.OrdinalIgnoreCase)) return ".mp4";
            if (originalBase64.StartsWith("data:video/webm", StringComparison.OrdinalIgnoreCase)) return ".webm";
            if (originalBase64.StartsWith("data:video/quicktime", StringComparison.OrdinalIgnoreCase)) return ".mov";
            if (originalBase64.StartsWith("data:video/x-msvideo", StringComparison.OrdinalIgnoreCase)) return ".avi";
            if (originalBase64.StartsWith("data:video/x-matroska", StringComparison.OrdinalIgnoreCase)) return ".mkv";

            if (originalBase64.StartsWith("data:audio/mpeg", StringComparison.OrdinalIgnoreCase)) return ".mp3";
            if (originalBase64.StartsWith("data:audio/wav", StringComparison.OrdinalIgnoreCase)) return ".wav";
            if (originalBase64.StartsWith("data:audio/ogg", StringComparison.OrdinalIgnoreCase)) return ".ogg";

            if (originalBase64.StartsWith("data:application/pdf", StringComparison.OrdinalIgnoreCase)) return ".pdf";
            if (originalBase64.StartsWith("data:application/zip", StringComparison.OrdinalIgnoreCase)) return ".zip";
            if (originalBase64.StartsWith("data:application/x-rar", StringComparison.OrdinalIgnoreCase)) return ".rar";
            if (originalBase64.StartsWith("data:application/msword", StringComparison.OrdinalIgnoreCase)) return ".doc";
            if (originalBase64.StartsWith("data:application/vnd.openxmlformats-officedocument.wordprocessingml.document", StringComparison.OrdinalIgnoreCase)) return ".docx";
            if (originalBase64.StartsWith("data:application/vnd.ms-excel", StringComparison.OrdinalIgnoreCase)) return ".xls";
            if (originalBase64.StartsWith("data:application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", StringComparison.OrdinalIgnoreCase)) return ".xlsx";
            if (originalBase64.StartsWith("data:text/plain", StringComparison.OrdinalIgnoreCase)) return ".txt";
            if (originalBase64.StartsWith("data:application/json", StringComparison.OrdinalIgnoreCase)) return ".json";
            if (originalBase64.StartsWith("data:application/xml", StringComparison.OrdinalIgnoreCase)) return ".xml";

            //  2️⃣ Kiểm tra header file (magic number)
            if (fileData.Length >= 4)
            {
                // Ảnh
                if (fileData[0] == 0xFF && fileData[1] == 0xD8) return ".jpg"; // JPEG
                if (fileData[0] == 0x89 && fileData[1] == 0x50) return ".png"; // PNG
                if (fileData[0] == 0x47 && fileData[1] == 0x49) return ".gif"; // GIF
                if (fileData[0] == 0x42 && fileData[1] == 0x4D) return ".bmp"; // BMP
                if (fileData[0] == 0x00 && fileData[1] == 0x00 && fileData[2] == 0x01 && fileData[3] == 0x00) return ".ico"; // ICO

                // Video (MP4, MOV, WebM, AVI, MKV)
                if (fileData.Length > 12 &&
                    fileData[4] == 0x66 && fileData[5] == 0x74 &&
                    fileData[6] == 0x79 && fileData[7] == 0x70)
                    return ".mp4"; // MP4 / MOV
                if (fileData[0] == 0x1A && fileData[1] == 0x45 && fileData[2] == 0xDF && fileData[3] == 0xA3) return ".mkv"; // MKV / WebM
                if (fileData[0] == 0x52 && fileData[1] == 0x49 && fileData[2] == 0x46 && fileData[3] == 0x46) return ".avi"; // AVI / WEBP container

                // Audio
                if (fileData[0] == 0x49 && fileData[1] == 0x44 && fileData[2] == 0x33) return ".mp3"; // MP3 (ID3)
                if (fileData[0] == 0x52 && fileData[1] == 0x49 && fileData[2] == 0x46 && fileData[3] == 0x46 &&
                    fileData.Length > 8 &&
                    fileData[8] == 0x57 && fileData[9] == 0x41 && fileData[10] == 0x56 && fileData[11] == 0x45) return ".wav"; // WAV
                if (fileData[0] == 0x4F && fileData[1] == 0x67 && fileData[2] == 0x67 && fileData[3] == 0x53) return ".ogg"; // OGG

                // Văn bản & tài liệu
                if (fileData[0] == 0x25 && fileData[1] == 0x50 && fileData[2] == 0x44 && fileData[3] == 0x46) return ".pdf"; // PDF
                if (fileData[0] == 0x50 && fileData[1] == 0x4B && fileData[2] == 0x03 && fileData[3] == 0x04) return ".zip"; // ZIP / DOCX / XLSX
                if (fileData[0] == 0x52 && fileData[1] == 0x61 && fileData[2] == 0x72 && fileData[3] == 0x21) return ".rar"; // RAR
                if (fileData[0] == 0x7B && fileData[1] == 0x0A) return ".json"; // JSON
                if (fileData[0] == 0x3C && fileData[1] == 0x3F) return ".xml"; // XML
                if (fileData[0] == 0xEF && fileData[1] == 0xBB && fileData[2] == 0xBF) return ".txt"; // UTF-8 text
            }

            //  3️⃣ Fallback theo pattern base64 đầu chuỗi (nếu có)
            if (originalBase64.StartsWith("/9j/")) return ".jpg";     // JPEG
            if (originalBase64.StartsWith("iVBOR")) return ".png";    // PNG
            if (originalBase64.StartsWith("R0lG")) return ".gif";     // GIF
            if (originalBase64.StartsWith("PHN2Zy")) return ".svg";   // SVG
            if (originalBase64.StartsWith("AAAA")) return ".mp4";     // MP4
            if (originalBase64.StartsWith("UklGR")) return ".webm";   // WEBM
            if (originalBase64.StartsWith("SUQz")) return ".mp3";     // MP3
            if (originalBase64.StartsWith("JVBER")) return ".pdf";    // PDF
            if (originalBase64.StartsWith("UEsDB")) return ".zip";    // ZIP / DOCX / XLSX

            return ".bin"; // fallback nếu không xác định được
        }

        public static string GetFileType(string fileData)
        {
            if (string.IsNullOrWhiteSpace(fileData))
                return "unknown";

            fileData = fileData.Trim();

            // 1️⃣ Trường hợp client gửi dạng Data URL (có prefix)
            if (fileData.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                if (fileData.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase)) return "image";
                if (fileData.StartsWith("data:video/", StringComparison.OrdinalIgnoreCase)) return "video";
                if (fileData.StartsWith("data:audio/", StringComparison.OrdinalIgnoreCase)) return "audio";
                if (fileData.StartsWith("data:application/pdf", StringComparison.OrdinalIgnoreCase)) return "pdf";
                if (fileData.StartsWith("data:application/zip", StringComparison.OrdinalIgnoreCase)) return "zip";
                if (fileData.StartsWith("data:text/plain", StringComparison.OrdinalIgnoreCase)) return "text";
                if (fileData.StartsWith("data:application/msword", StringComparison.OrdinalIgnoreCase) ||
                    fileData.StartsWith("data:application/vnd.openxmlformats-officedocument.wordprocessingml.document", StringComparison.OrdinalIgnoreCase))
                    return "word";
                if (fileData.StartsWith("data:application/vnd.ms-excel", StringComparison.OrdinalIgnoreCase) ||
                    fileData.StartsWith("data:application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", StringComparison.OrdinalIgnoreCase))
                    return "excel";
            }

            //  2️⃣ Trường hợp client gửi dạng base64 raw (không có prefix)
            // Kiểm tra header base64 — các mã "magic number" phổ biến
            if (fileData.StartsWith("/9j/")) return "image";        // JPEG
            if (fileData.StartsWith("iVBOR")) return "image";       // PNG
            if (fileData.StartsWith("R0lG")) return "image";        // GIF
            if (fileData.StartsWith("Qk0")) return "image";         // BMP
            if (fileData.StartsWith("PHN2Zy")) return "image";      // SVG (base64 XML)
            if (fileData.StartsWith("AAABAA")) return "image";      // ICO

            //  Video (MP4, MOV, AVI, WEBM, MKV...)
            if (fileData.StartsWith("AAAAF") ||
                fileData.StartsWith("AAAAG") ||
                fileData.StartsWith("AAAAH") ||
                fileData.StartsWith("AAAAI") ||
                fileData.StartsWith("AAAAJ") ||
                fileData.StartsWith("ftyp") ||
                fileData.StartsWith("UklGR") ||
                fileData.StartsWith("GkXf") ||
                fileData.StartsWith("T2dnU"))
                return "video";

            //  Audio
            if (fileData.StartsWith("SUQz") ||  // MP3
                fileData.StartsWith("T2dnU"))   // OGG
                return "audio";

            //  PDF
            if (fileData.StartsWith("JVBER")) return "pdf";

            //  Word / Excel / Zip (vì Office là ZIP nén)
            if (fileData.StartsWith("UEsDB")) return "zip"; // hoặc .docx / .xlsx

            //  RAR
            if (fileData.StartsWith("UmFyIRo")) return "zip";

            //  Text / XML / JSON
            if (fileData.StartsWith("PD94bWwg") || fileData.StartsWith("ewog") || fileData.StartsWith("ew0K"))
                return "text";

            //  3️⃣ Trường hợp là tên file hoặc đường dẫn có đuôi mở rộng
            var lower = fileData.ToLowerInvariant();
            if (lower.EndsWith(".png") || lower.EndsWith(".jpg") || lower.EndsWith(".jpeg") || lower.EndsWith(".gif") || lower.EndsWith(".svg"))
                return "image";
            if (lower.EndsWith(".mp4") || lower.EndsWith(".mov") || lower.EndsWith(".avi") || lower.EndsWith(".webm") || lower.EndsWith(".mkv"))
                return "video";
            if (lower.EndsWith(".mp3") || lower.EndsWith(".wav") || lower.EndsWith(".ogg"))
                return "audio";
            if (lower.EndsWith(".pdf")) return "pdf";
            if (lower.EndsWith(".doc") || lower.EndsWith(".docx")) return "word";
            if (lower.EndsWith(".xls") || lower.EndsWith(".xlsx")) return "excel";
            if (lower.EndsWith(".zip") || lower.EndsWith(".rar")) return "zip";
            if (lower.EndsWith(".txt") || lower.EndsWith(".json") || lower.EndsWith(".xml")) return "text";

            // 4️⃣ Không khớp loại nào
            return "unknown";
        }

    }
}
