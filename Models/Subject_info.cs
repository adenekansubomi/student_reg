using System.ComponentModel.DataAnnotations.Schema;

namespace student_reg.models
{
    [Table("Subject_info")]
    public class Subject_info
    {
        public int? id { get; set; }
        public int? subject_id { get; set; }
        public string subject_name { get; set; } = string.Empty;
    }
}
