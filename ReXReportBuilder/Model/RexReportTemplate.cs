namespace ReXReportBuilder.Model;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class RexReportTemplate
{
    [Key]
    public Guid Id { get; set; }

    [Required]  // Ensures name is not null
    [MaxLength(255)]  // Limit length to 255 characters
    public string Name { get; set; }

    [Required]  // Ensures created_by is not null
    [MaxLength(100)]  // Adjust the length as per your requirement
    public string CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime LastModifiedOn { get; set; } 

    [Required]  // Ensures content_type is not null
    [MaxLength(50)]  // Adjust the length as needed (e.g., 'application/pdf')
    public string ContentType { get; set; }

    [Required]  // Ensures report content is not null
    public byte[] Content { get; set; }  // Stores the report as a byte array
}
