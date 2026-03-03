using System.Diagnostics;

namespace MDM.BVCR.Utility.Helper
{
    public static class LibreOfficeHelper
    {
        public static void WarmUpLibreOffice(string? libreOfficePath = null)
        {
            try
            {
                if (!File.Exists(libreOfficePath))
                {
                    Console.WriteLine($"[WarmUpLibreOffice] Không tìm thấy LibreOffice tại {libreOfficePath}");
                    return;
                }

                var dummyPath = Path.Combine(Path.GetTempPath(), "dummy.docx");
                File.WriteAllText(dummyPath, "Hello WarmUp");

                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = libreOfficePath,
                        Arguments =
                            $"--headless --invisible --norestore --nolockcheck --nodefault --nologo --convert-to pdf \"{dummyPath}\" --outdir \"{Path.GetTempPath()}\"",
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    }
                };

                var sw = Stopwatch.StartNew();
                process.Start();
                process.WaitForExit();
                sw.Stop();

                Console.WriteLine($"[WarmUpLibreOffice] Done in {sw.ElapsedMilliseconds} ms");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WarmUpLibreOffice] Warm-up lỗi: {ex.Message}");
            }
        }
    }
}
