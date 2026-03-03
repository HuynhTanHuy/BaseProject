using MDM.BVCR.Services.ExportFile;
using MDM.BVCR.Services.ExportFile.Acceptances;
using MDM.BVCR.Services.ExportFile.AdvancePaymentRequests;
using MDM.BVCR.Services.ExportFile.GoodsDeliveryNotes;
using MDM.BVCR.Services.ExportFile.GoodsReviceNotes;
using MDM.BVCR.Services.ExportFile.LiquidationContracts;
using MDM.BVCR.Services.ExportFile.PaymentRequests;
using MDM.BVCR.Services.ExportFile.RepairsNotes;
using MDM.BVCR.Services.ExportFile.ReturnAssetNotes;
using Microsoft.AspNetCore.Mvc;

namespace MDM.BVCR.Controllers.ExportController
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExportController : ControllerBase
    {
        private readonly IExportFileGoodsDeliveryNotesService _exportFileGoodsDeliveryNotesService;
        private readonly IExportFileGoodsReviceNotesService _exportFileGoodsReviceNotesService;
        private readonly IExportFileReturnAssetNotesService _exportFileReturnAssetNotesService;
        private readonly IExportFilePaymentRequestsService _exportFilePaymentRequestsService;
        private readonly IExportFileAdvancePaymentRequestsService _exportFileAdvancePaymentRequestsService;
        private readonly IExportFileLiquidationContractsService _exportFileLiquidationContractsService;
        private readonly IExportFileAcceptancesService _exportFileAcceptancesService;


        private readonly ExportFileListService _exportFileListservice;
        private readonly IFileConvertService _fileConvertService;
        private readonly IExportFileRepairsNotesService _exportFileRepairsNotesService;

        public ExportController(
            IExportFileGoodsDeliveryNotesService exportFileGoodsDeliveryNotesService,
            ExportFileListService exportFileListservice,
            IExportFileGoodsReviceNotesService exportFileGoodsReviceNotesService,
            IExportFileReturnAssetNotesService exportFileReturnAssetNotesService,
            IExportFilePaymentRequestsService exportFilePaymentRequestsService,
            IExportFileAdvancePaymentRequestsService exportFileAdvancePaymentRequestsService,
            IExportFileLiquidationContractsService exportFileLiquidationContractsService,
            IExportFileAcceptancesService exportFileAcceptancesService,
            IFileConvertService fileConvertService,
            IExportFileRepairsNotesService exportFileRepairsNotesService
            )
        {
            _exportFileGoodsDeliveryNotesService = exportFileGoodsDeliveryNotesService;
            _exportFileListservice = exportFileListservice;
            _exportFileGoodsReviceNotesService = exportFileGoodsReviceNotesService;
            _fileConvertService = fileConvertService;
            _exportFileRepairsNotesService = exportFileRepairsNotesService;
            _exportFileReturnAssetNotesService = exportFileReturnAssetNotesService;
            _exportFilePaymentRequestsService = exportFilePaymentRequestsService;
            _exportFileAdvancePaymentRequestsService = exportFileAdvancePaymentRequestsService;
            _exportFileLiquidationContractsService = exportFileLiquidationContractsService;
            _exportFileAcceptancesService = exportFileAcceptancesService;
        }

        [HttpGet("monitors")]
        public async Task<IActionResult> GetMonitorsWithFiles()
        {
            var data = await _exportFileListservice.GetMonitorWithFilesAsync();
            return Ok(data);
        }

        [HttpGet("fileWordMonitors/{monitorId}&&{fileWordId}")]
        public async Task<IActionResult> GetFile(Guid monitorId, Guid fileWordId)
        {
            var file = await _exportFileListservice.GetFileWordAsync(monitorId, fileWordId);
            return file;
        }

        [HttpPost("word/GoodsDeliveryNote({id})")]
        public async Task<IActionResult> ExportWord(Guid id, [FromQuery] Guid monitorId, [FromQuery] Guid fileWordId)
        {
            var wordBytes = await _exportFileGoodsDeliveryNotesService.ExportGoodsDeliveryNote(id, monitorId, fileWordId);
            return File(wordBytes,
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                "PhieuXuatKho.docx");
        }

        [HttpPost("pdf/GoodsDeliveryNote({id})")]
        public async Task<IActionResult> ExportPdf(Guid id, [FromQuery] Guid monitorId, [FromQuery] Guid fileWordId)
        {
            var wordBytes = await _exportFileGoodsDeliveryNotesService.ExportGoodsDeliveryNote(id, monitorId, fileWordId);
            var pdfBytes = await _fileConvertService.ConvertDocxToPdf(wordBytes);
            return File(pdfBytes, "application/pdf", "FileExport.pdf");
        }

        [HttpPost("word/GoodsReceivedNote({id})")]
        public async Task<IActionResult> ExportWordReceived(Guid id, [FromQuery] Guid monitorId, [FromQuery] Guid fileWordId)
        {
            var wordBytes = await _exportFileGoodsReviceNotesService.ExportGoodsReviceNote(id, monitorId, fileWordId);
            return File(wordBytes,
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                "PhieuNhapKho.docx");
        }

        [HttpPost("pdf/GoodsReceivedNote({id})")]
        public async Task<IActionResult> ExportPdfReceived(Guid id, [FromQuery] Guid monitorId, [FromQuery] Guid fileWordId)
        {
            var wordBytes = await _exportFileGoodsReviceNotesService.ExportGoodsReviceNote(id, monitorId, fileWordId);
            var pdfBytes = await _fileConvertService.ConvertDocxToPdf(wordBytes);
            return File(pdfBytes, "application/pdf", "FileExport.pdf");
        }

        [HttpPost("word/RepairRecords({id})")]
        public async Task<IActionResult> ExportWordRepair(Guid id, [FromQuery] Guid monitorId, [FromQuery] Guid fileWordId)
        {
            var wordBytes = await _exportFileRepairsNotesService.ExportRepairNote(id, monitorId, fileWordId);
            return File(wordBytes,
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                "BienBanSuaChua.docx");
        }
        [HttpPost("pdf/RepairRecords({id})")]
        public async Task<IActionResult> ExportPdfRepair(Guid id, [FromQuery] Guid monitorId, [FromQuery] Guid fileWordId)
        {
            var wordBytes = await _exportFileRepairsNotesService.ExportRepairNote(id, monitorId, fileWordId);
            var pdfBytes = await _fileConvertService.ConvertDocxToPdf(wordBytes);
            return File(pdfBytes, "application/pdf", "FileExport.pdf");
        }

        [HttpPost("word/ReturnAssetNote({id})")]
        public async Task<IActionResult> ExportWordReturnAsset(Guid id, [FromQuery] Guid monitorId, [FromQuery] Guid fileWordId)
        {
            var wordBytes = await _exportFileReturnAssetNotesService.ExportReturnAssetNote(id, monitorId, fileWordId);
            return File(wordBytes,
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                "PhieuTraTaiSan.docx");
        }

        [HttpPost("pdf/ReturnAssetNote({id})")]
        public async Task<IActionResult> ExportPdfReturnAsset(Guid id, [FromQuery] Guid monitorId, [FromQuery] Guid fileWordId)
        {
            var wordBytes = await _exportFileReturnAssetNotesService.ExportReturnAssetNote(id, monitorId, fileWordId);
            var pdfBytes = await _fileConvertService.ConvertDocxToPdf(wordBytes);
            return File(pdfBytes, "application/pdf", "PhieuTraTaiSan.pdf");
        }

        /// <summary>
        /// file word PaymentRequest
        /// </summary>
        /// <param name="id"></param>
        /// <param name="monitorId"></param>
        /// <param name="fileWordId"></param>
        /// <returns></returns>
        [HttpPost("word/PaymentRequest({id})")]
        public async Task<IActionResult> ExportWordPaymentRequest(Guid id, [FromQuery] Guid monitorId, [FromQuery] Guid fileWordId)
        {
            var wordBytes = await _exportFilePaymentRequestsService.ExportPaymentRequest(id, monitorId, fileWordId);
            return File(wordBytes,
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                "PhieuDeNghiThanhToan.docx");
        }
        /// <summary>
        /// file pdf paymentRequest
        /// </summary>
        /// <param name="id"></param>
        /// <param name="monitorId"></param>
        /// <param name="fileWordId"></param>
        /// <returns></returns>
        [HttpPost("pdf/PaymentRequest({id})")]
        public async Task<IActionResult> ExportPdfPaymentRequest(Guid id, [FromQuery] Guid monitorId, [FromQuery] Guid fileWordId)
        {
            var wordBytes = await _exportFilePaymentRequestsService.ExportPaymentRequest(id, monitorId, fileWordId);
            var pdfBytes = await _fileConvertService.ConvertDocxToPdf(wordBytes);
            return File(pdfBytes, "application/pdf", "PhieuDeNghiThanhToan.pdf");
        }

        /// <summary>
        /// file word AdvancePaymentRequest
        /// </summary>
        /// <param name="id"></param>
        /// <param name="monitorId"></param>
        /// <param name="fileWordId"></param>
        /// <returns></returns>
        [HttpPost("word/AdvancePaymentRequest({id})")]
        public async Task<IActionResult> ExportWordAdvancePaymentRequest(Guid id, [FromQuery] Guid monitorId, [FromQuery] Guid fileWordId)
        {
            var wordBytes = await _exportFileAdvancePaymentRequestsService.ExportAdvancePaymentRequest(id, monitorId, fileWordId);
            return File(wordBytes,
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                "PhieuDeNghiTamUng.docx");
        }

        /// <summary>
        /// file pdf AdvancePaymentRequest
        /// </summary>
        /// <param name="id"></param>
        /// <param name="monitorId"></param>
        /// <param name="fileWordId"></param>
        /// <returns></returns>
        [HttpPost("pdf/AdvancePaymentRequest({id})")]
        public async Task<IActionResult> ExportPdfAdvancePaymentRequest(Guid id, [FromQuery] Guid monitorId, [FromQuery] Guid fileWordId)
        {
            var wordBytes = await _exportFileAdvancePaymentRequestsService.ExportAdvancePaymentRequest(id, monitorId, fileWordId);
            var pdfBytes = await _fileConvertService.ConvertDocxToPdf(wordBytes);
            return File(pdfBytes, "application/pdf", "PhieuDeNghiTamUng.pdf");
        }

        /// <summary>
        /// file word LiquidationContract
        /// </summary>
        /// <param name="id"></param>
        /// <param name="monitorId"></param>
        /// <param name="fileWordId"></param>
        /// <returns></returns>
        [HttpPost("word/LiquidationContract({id})")]
        public async Task<IActionResult> ExportWordLiquidationContract(Guid id, [FromQuery] Guid monitorId, [FromQuery] Guid fileWordId)
        {
            var wordBytes = await _exportFileLiquidationContractsService.ExportLiquidationContract(id, monitorId, fileWordId);
            return File(wordBytes,
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                "PhieuDeNghiThanhLy.docx");
        }

        /// <summary>
        /// file pdf LiquidationContract
        /// </summary>
        /// <param name="id"></param>
        /// <param name="monitorId"></param>
        /// <param name="fileWordId"></param>
        /// <returns></returns>
        [HttpPost("pdf/LiquidationContract({id})")]
        public async Task<IActionResult> ExportPdfLiquidationContract(Guid id, [FromQuery] Guid monitorId, [FromQuery] Guid fileWordId)
        {
            var wordBytes = await _exportFileLiquidationContractsService.ExportLiquidationContract(id, monitorId, fileWordId);
            var pdfBytes = await _fileConvertService.ConvertDocxToPdf(wordBytes);
            return File(pdfBytes, "application/pdf", "PhieuDeNghiThanhLy.pdf");
        }

        /// <summary>
        /// file word Acceptance
        /// </summary>
        /// <param name="id"></param>
        /// <param name="monitorId"></param>
        /// <param name="fileWordId"></param>
        /// <returns></returns>
        [HttpPost("word/Acceptance({id})")]
        public async Task<IActionResult> ExportWordAcceptance(Guid id, [FromQuery] Guid monitorId, [FromQuery] Guid fileWordId)
        {
            var wordBytes = await _exportFileAcceptancesService.ExportAcceptance(id, monitorId, fileWordId);
            return File(wordBytes,
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                "PhieuDeNghiNghiemThuTruoc.docx");
        }

        /// <summary>
        /// file pdf Acceptance
        /// </summary>
        /// <param name="id"></param>
        /// <param name="monitorId"></param>
        /// <param name="fileWordId"></param>
        /// <returns></returns>
        [HttpPost("pdf/Acceptance({id})")]
        public async Task<IActionResult> ExportPdfAcceptance(Guid id, [FromQuery] Guid monitorId, [FromQuery] Guid fileWordId)
        {
            var wordBytes = await _exportFileAcceptancesService.ExportAcceptance(id, monitorId, fileWordId);
            var pdfBytes = await _fileConvertService.ConvertDocxToPdf(wordBytes);
            return File(pdfBytes, "application/pdf", "PhieuDeNghiNghiemThuTruoc.pdf");
        }
    }
}
