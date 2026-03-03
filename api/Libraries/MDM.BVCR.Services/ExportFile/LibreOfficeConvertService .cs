using MDM.BVCR.Utility.Helper;
using System.Diagnostics;

namespace MDM.BVCR.Services.ExportFile
{
    public class LibreOfficeConvertService : MDMBaseService, IFileConvertService
    {
        private readonly LibreOfficeOptions _options;

        public LibreOfficeConvertService(LibreOfficeOptions options)
        {
            //_options = options;

            if (options == null || string.IsNullOrWhiteSpace(options.Path))
            {
                throw new ArgumentNullException(nameof(options), "LibreOffice path chưa được cấu hình!");
            }
            _options = options;

        }

        public async Task<byte[]> ConvertDocxToPdf(byte[] docxBytes)
        {
            var tempDocxPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.docx");
            await File.WriteAllBytesAsync(tempDocxPath, docxBytes);

            var tempPdfPath = Path.ChangeExtension(tempDocxPath, ".pdf");

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = _options.Path,
                    Arguments =
                        $"--headless --invisible --norestore --nolockcheck --nodefault --nologo --convert-to pdf:writer_pdf_Export \"{tempDocxPath}\" --outdir \"{Path.GetDirectoryName(tempDocxPath)}\"",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
            string stdOut = await process.StandardOutput.ReadToEndAsync();
            string stdErr = await process.StandardError.ReadToEndAsync();
            process.WaitForExit();

            if (!File.Exists(tempPdfPath))
                throw new Exception($"Convert DOCX to PDF thất bại: {stdErr} {stdOut}");

            return await File.ReadAllBytesAsync(tempPdfPath);
        }
    }
}
