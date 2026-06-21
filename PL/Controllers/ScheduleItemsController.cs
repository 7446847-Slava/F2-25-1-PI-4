using System.Collections.Generic;
using System.Threading.Tasks;
using BLL.DTOs;
using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScheduleItemsController : ControllerBase
    {
        private readonly IScheduleItemService _scheduleItemService;

        public ScheduleItemsController(IScheduleItemService scheduleItemService)
        {
            _scheduleItemService = scheduleItemService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ScheduleItemDTO>>> GetAll()
        {
            var scheduleItems = await _scheduleItemService.GetAllScheduleItemsAsync();
            return Ok(scheduleItems);
        }

        [Authorize(Roles = "Admin")] 
        [HttpPost]
        public async Task<ActionResult> Add([FromBody] ScheduleItemDTO scheduleItemDto)
        {
            await _scheduleItemService.AddScheduleItemAsync(scheduleItemDto);
            return Ok("Пару успішно додано до розкладу.");
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _scheduleItemService.DeleteScheduleItemAsync(id);
            return Ok("Пару успішно видалено.");
        }
    }
}