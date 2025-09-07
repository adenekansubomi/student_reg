using System.ComponentModel.DataAnnotations.Schema;

namespace student_reg.models
{
    [Table("Exam_info")]
    public class Exam_info
    {
        public int? id { get; set; }
        public int? exam_id { get; set; }
        public string stud_name { get; set; } = string.Empty;
        public string? stud_class { get; set; }
        public string? subject { get; set; }
        public int? score { get; set; }
    }
}