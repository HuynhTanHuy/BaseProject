using Newtonsoft.Json;

namespace MDM.BVCR.Domain
{
    public abstract class ViewModelEntity
    {
        public Guid Id { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public bool Delete { get; set; } = false;
    }

    public abstract class ViewModelEntityId
    {
        [JsonProperty(nameof(Id))]
        public Guid Id { get; set; }
    }

    public abstract class ViewModelEntityNotDelete
    {
        public Guid Id { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
    }

    public abstract class ViewModelEntityUser
    {
        [JsonProperty(nameof(Id))]
        public Guid Id { get; set; }
        
        [JsonProperty(nameof(CreateDate))]
        public DateTime CreateDate { get; set; }
        
        [JsonProperty(nameof(UpdateDate))]
        public DateTime? UpdateDate { get; set; }
        
        [JsonProperty(nameof(CreatorId))]
        public Guid CreatorId { get; set; }
        
        [JsonProperty(nameof(CreatorName))]
        public string CreatorName { get; set; }
        
        [JsonProperty(nameof(UpdatorId))]
        public Guid? UpdatorId { get; set; }
        
        [JsonProperty(nameof(UpdatorName))]
        public string UpdatorName { get; set; }
    }
}