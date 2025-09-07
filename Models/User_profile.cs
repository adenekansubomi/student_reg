using System.ComponentModel.DataAnnotations.Schema;

namespace student_reg.models
{
    [Table("User_profile")]
    public class User_profile
    {
        public int? id { get; set; }
        public int? user_id { get; set; }
        public string profile_pic { get; set; } = string.Empty;
    }
}
