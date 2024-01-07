using System.ComponentModel.DataAnnotations.Schema;

namespace ReXReportBuilder.DatabaseLayer
{
    [Table("Teams", Schema = "report")]
    public class Teams
    {
        public string TeamsId { get; set; }
        public string TeamsName { get; set; }
        public int TeamsMemberCount { get; set; }
        public string TeamsOwner { get; set; }
        public DateTime TeamsCreatedDateTime { get; set; }
        public DateTime? TeamsUpdatedDateTime { get; set; }

        public ICollection<User> Users { get; set; }
    }
}
