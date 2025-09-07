using System.ComponentModel.DataAnnotations.Schema;

namespace student_reg.models
{
    [Table("Class_info")]
    public class Class_info
    {
        public int? id { get; set; }
        public int? class_id { get; set; }
        public string stud_class { get; set; } = string.Empty;
    }
}
