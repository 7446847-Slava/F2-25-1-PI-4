using BLL.DTOs;
using BLL.Exceptions;
using BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuditoriumsController : ControllerBase
    {
        private readonly IAuditoriumService _auditoriumService;

        public AuditoriumsController(IAuditoriumService auditoriumService)
        {
            _auditoriumService = auditoriumService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuditoriumDTO>>> GetAll()
        {
            var auditoriums = await _auditoriumService.GetAllAuditoriumsAsync();
            return Ok(auditoriums); 
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AuditoriumDTO>> GetById(int id)
        {
            try
            {
                var auditorium = await _auditoriumService.GetAuditoriumByIdAsync(id);
                return Ok(auditorium);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Message); 
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(AuditoriumDTO auditoriumDto)
        {
            try
            {
                await _auditoriumService.AddAuditoriumAsync(auditoriumDto);
                return Ok("Аудиторію успішно додано.");
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _auditoriumService.DeleteAuditoriumAsync(id);
                return Ok("Аудиторію видалено.");
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}