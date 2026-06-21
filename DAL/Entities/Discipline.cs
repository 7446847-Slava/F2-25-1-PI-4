using System.Collections.Generic;

namespace DAL.Entities
{
    public class Discipline
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        
        public virtual ICollection<ScheduleItem> ScheduleItems { get; set; } = new List<ScheduleItem>();
    }
}