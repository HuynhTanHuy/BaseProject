using AutoMapper;
using MDM.BVCR.Core;
using MDM.BVCR.Domain.ViewModels.Monitor;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.ExportFile
{
    public class ExportFileListService
    {
        private readonly MDMDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;

        public ExportFileListService(MDMDbContext context, IWebHostEnvironment env, IMapper mapper)
        {
            _context = context;
            _env = env;
            _mapper = mapper;
        }

        // GET: [{list màn hình: [{list file}]}]
        public async Task<IEnumerable<MonitorDeviceViewModel>> GetMonitorWithFilesAsync()
        {
            var monitors = await _context.MonitorDevices
                .Include(m => m.FileWordMonitors)
                    .ThenInclude(fwm => fwm.FileWord)
                .Select(m => new MonitorDeviceViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    Files = m.FileWordMonitors.Select(fwm => new FileWordViewModel
                    {
                        Id = fwm.FileWord.Id,
                        Name = fwm.FileWord.Name,
                        Path = fwm.FileWord.Path
                    }).ToList()
                })
                .ToListAsync();
            return monitors;
        }

        public async Task<FileContentResult> GetFileWordAsync(Guid monitorDeviceId, Guid fileWordId)
        {
            var mapping = await _context.FileWordMonitors
                .Include(x => x.FileWord)
                .FirstOrDefaultAsync(x => x.MonitorDeviceId == monitorDeviceId && x.FileWordId == fileWordId);

            if (mapping == null)
                throw new Exception("Không tìm thấy file mapping");

            // Phải lấy File
            var relativePath = mapping.FileWord.Path;
            var filePath = Path.Combine(_env.WebRootPath, relativePath.TrimStart('/').Replace("/", "\\"));

            if (!System.IO.File.Exists(filePath))
                throw new FileNotFoundException($"File không tồn tại: {filePath}");

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            return new FileContentResult(fileBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document")
            {
                FileDownloadName = mapping.FileWord.Name
            };
        }


    }

}
