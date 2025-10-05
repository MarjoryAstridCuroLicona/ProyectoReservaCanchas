using Core.DTOs;
using Core.Entities;
using Core.Interfaces;

namespace Core.Services
{
    public class ReservaService : IReservaService
    {
        private readonly IReservaRepository _reservaRepository;

        public ReservaService(IReservaRepository reservaRepository)
        {
            _reservaRepository = reservaRepository;
        }

        public async Task<IEnumerable<ReservaDTO>> GetAllReservas()
        {
            var reservas = await _reservaRepository.GetAllAsync();
            var reservasDTO = reservas.Select(r => new ReservaDTO
            {
                Id = r.Id,
                Fecha = r.Fecha,
                HoraInicio = r.HoraInicio,
                HoraFin = r.HoraFin,
                ClienteNombre = r.ClienteNombre,
                CanchaId = r.CanchaId,
                CanchaNombre = r.Cancha?.Nombre,
                CanchaTipo = r.Cancha?.Tipo,
                CanchaUbicacion = r.Cancha?.Ubicacion
            });
            return reservasDTO;
        }

        public async Task<ReservaDTO?> GetReservaById(int id)
        {
            var reserva = await _reservaRepository.GetByIdAsync(id);
            if (reserva == null)
                return null;

            var reservaDTO = new ReservaDTO
            {
                Id = reserva.Id,
                Fecha = reserva.Fecha,
                HoraInicio = reserva.HoraInicio,
                HoraFin = reserva.HoraFin,
                ClienteNombre = reserva.ClienteNombre,
                CanchaId = reserva.CanchaId,
                CanchaNombre = reserva.Cancha?.Nombre,
                CanchaTipo = reserva.Cancha?.Tipo,
                CanchaUbicacion = reserva.Cancha?.Ubicacion
            };
            return reservaDTO;
        }

        public async Task<int> InsertReserva(ReservaCreateDTO reservaCreateDTO)
        {
            var reserva = new Reserva
            {
                Fecha = reservaCreateDTO.Fecha,
                HoraInicio = reservaCreateDTO.HoraInicio,
                HoraFin = reservaCreateDTO.HoraFin,
                ClienteNombre = reservaCreateDTO.ClienteNombre,
                CanchaId = reservaCreateDTO.CanchaId
            };

            await _reservaRepository.AddAsync(reserva);
            return reserva.Id;
        }

        public async Task<bool> UpdateReserva(ReservaDTO reservaDTO)
        {
            var reserva = await _reservaRepository.GetByIdAsync(reservaDTO.Id);
            if (reserva == null)
                return false;

            reserva.Fecha = reservaDTO.Fecha;
            reserva.HoraInicio = reservaDTO.HoraInicio;
            reserva.HoraFin = reservaDTO.HoraFin;
            reserva.ClienteNombre = reservaDTO.ClienteNombre;
            reserva.CanchaId = reservaDTO.CanchaId;

            await _reservaRepository.UpdateAsync(reserva);
            return true;
        }

        public async Task<bool> DeleteReserva(int id)
        {
            var reserva = await _reservaRepository.GetByIdAsync(id);
            if (reserva == null)
                return false;

            await _reservaRepository.DeleteAsync(id);
            return true;
        }
    }
}
