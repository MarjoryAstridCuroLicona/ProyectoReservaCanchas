using Core.DTOs;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservasController : ControllerBase
    {
        private readonly IReservaService _reservaService;

        public ReservasController(IReservaService reservaService)
        {
            _reservaService = reservaService;
        }

        [HttpGet]
        public async Task<IActionResult> GetReservas()
        {
            var reservas = await _reservaService.GetAllReservas();
            return Ok(reservas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetReserva(int id)
        {
            var reserva = await _reservaService.GetReservaById(id);
            if (reserva == null)
            {
                return NotFound();
            }
            return Ok(reserva);
        }

        [HttpPost]
        public async Task<IActionResult> PostReserva([FromBody] ReservaCreateDTO reservaCreateDTO)
        {
            if (reservaCreateDTO == null)
            {
                return BadRequest();
            }

            var newReservaId = await _reservaService.InsertReserva(reservaCreateDTO);
            return CreatedAtAction(nameof(GetReserva), new { id = newReservaId }, reservaCreateDTO);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutReserva(int id, [FromBody] ReservaDTO reservaDTO)
        {
            if (reservaDTO == null || reservaDTO.Id != id)
            {
                return BadRequest();
            }

            var result = await _reservaService.UpdateReserva(reservaDTO);
            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReserva(int id)
        {
            var result = await _reservaService.DeleteReserva(id);
            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
