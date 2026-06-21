using System.Collections.Generic;

namespace DAL.Entities
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int CourseYear { get; set; }
        
        public virtual ICollection<ScheduleItem> ScheduleItems { get; set; } = new List<ScheduleItem>();
    }
}