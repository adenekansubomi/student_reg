using System.ComponentModel.DataAnnotations.Schema;

namespace student_reg.models
{
    [Table("User_info")]
    public class User_info
    {
        public int? id { get; set; }
        public string name { get; set; } = string.Empty;
        public DateTime? date_of_birth { get; set; }
        public int? age { get; set; }
        public int? admision_no { get; set; }
        public string? stud_class { get; set; }
        public string? gender { get; set; }
    }
}
