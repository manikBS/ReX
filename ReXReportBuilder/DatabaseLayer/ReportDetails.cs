using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReXReportBuilder.DatabaseLayer
{
    [Table("ReportDetails", Schema ="report")]
    public class ReportDetails
    {
        public byte[] FileSteamInBytes { get; set; }

        [MaxLength(100)]
        public string Id { get; set; }

        [MaxLength(100)]
        public string UserId { get; set; }
        public User User { get; set; }

        [MaxLength(100)]
        public string TeamsId { get; set; }
        public Teams Team { get; set; }

        [MaxLength(100)]
        public string FileName { get; set; }

        public DateTime CreatedDateTime { get; set; }

        public DateTime? LastModifiedDateTime { get; set; }
    }
}
