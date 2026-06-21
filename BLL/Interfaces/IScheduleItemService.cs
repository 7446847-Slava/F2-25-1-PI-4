using System.Collections.Generic;
using System.Threading.Tasks;
using BLL.DTOs;

namespace BLL.Interfaces
{
    public interface IScheduleItemService
    {
        Task<IEnumerable<ScheduleItemDTO>> GetAllScheduleItemsAsync();
        
        Task AddScheduleItemAsync(ScheduleItemDTO scheduleItemDto);
        
        Task DeleteScheduleItemAsync(int id);
    }
}