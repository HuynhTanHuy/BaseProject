using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Core.Models.Hospitals;

/// <summary>
/// Bệnh viện
/// </summary>
public class Hospital : AuditedEntity
{
    /// <summary>
    /// Mã bệnh viện
    /// </summary>
    [Required]
    [StringLength(10, MinimumLength = 0)]
    public string Code { get; set; }

    /// <summary>
    /// Mã quan hệ ngân sách
    /// </summary>
    [Required]
    [StringLength(10, MinimumLength = 0)]
    public string CodeQHNS { get; set; }

    /// <summary>
    /// Mã BHYT
    /// </summary>
    [Required]
    [StringLength(10, MinimumLength = 0)]
    public string CodeBHYT { get; set; }    

    /// <summary>
    /// Tên bệnh viện
    /// </summary>
    [Required]
    [StringLength(100, MinimumLength = 0)]
    public string Name { get; set; }

    /// <summary>
    /// Địa chỉ
    /// </summary>
    [StringLength(200, MinimumLength = 0)]
    public string Address { get; set; }

    /// <summary>
    /// Số điện thoại
    /// </summary>
    [StringLength(50, MinimumLength = 0)]
    public string Phone { get; set; }

    /// <summary>
    /// Email
    /// </summary>
    [StringLength(50, MinimumLength = 0)]
    public string Email { get; set; }

    /// <summary>
    /// Tên lãnh đạo
    /// </summary>
    [StringLength(50, MinimumLength = 0)]
    public string Leader { get; set; }

    /// <summary>
    /// Ghi chú
    /// </summary>
    [StringLength(500, MinimumLength = 0)]
    public string Note { get; set; }

    /// <summary>
    /// Trực thuộc
    /// </summary>
    public string GovernedBy { get; set; }

    /// <summary>
    /// Tên viết tắt
    /// </summary>
    public string Abbreviation { get; set; }

    /// <summary>
    /// Nơi ký
    /// </summary>
    public string SigningPlace { get; set; }
    public string Website { get; set; }
    public string TaxCode { get; set; }
    public string BankAccount { get; set; }

    public virtual ICollection<Department> Departments { get; set; }

    public Hospital()
    {
        Departments = [];
    }
}