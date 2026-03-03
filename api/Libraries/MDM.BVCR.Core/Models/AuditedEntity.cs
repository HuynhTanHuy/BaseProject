using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Utility;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models;

public abstract class Entity
{
    public Guid Id { get; set; }

    public Entity()
    {
        Id = GuidComb.GenerateComb();
    }
}

public abstract class AuditedEntity : Entity
{
    public DateTime CreateDate { get; set; }
    public DateTime? UpdateDate { get; set; }
    public bool Delete { get; set; }

    public AuditedEntity()
    {
        Id = GuidComb.GenerateComb();
        CreateDate = DateTime.Now;
        Delete = false;
    }
}

public abstract class AuditedEntityUser
{
    public Guid Id { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime? UpdateDate { get; set; }
    public DateTime? DeleteDate { get; set; }

    public Guid CreatorId { get; set; }

    [ForeignKey("CreatorId")]
    public virtual ApplicationUser Creator { get; set; }

    public Guid? UpdatorId { get; set; }

    [ForeignKey("UpdatorId")]
    public virtual ApplicationUser Updator { get; set; }

    public Guid? DeletorId { get; set; }

    [ForeignKey("DeletorId")]
    public virtual ApplicationUser Deletor { get; set; }
    public bool Delete { get; set; }

    public AuditedEntityUser()
    {
        Id = GuidComb.GenerateComb();
        CreateDate = DateTime.Now;
        Delete = false;
        DeleteDate = null;
    }
}