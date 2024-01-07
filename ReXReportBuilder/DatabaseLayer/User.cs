using System.ComponentModel.DataAnnotations.Schema;

namespace ReXReportBuilder.DatabaseLayer
{
    [Table("User", Schema = "report")]
    public class User
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public string UserEmailAddress { get; set; }

        // Navigation property referencing Teams
        public ICollection<Teams> UserParticipatedTeams { get; set; }
    }
}