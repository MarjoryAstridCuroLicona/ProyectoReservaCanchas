using Core.DTOs;

namespace Core.Interfaces
{
    public interface IReservaService
    {
        Task<IEnumerable<ReservaDTO>> GetAllReservas();
        Task<ReservaDTO?> GetReservaById(int id);
        Task<int> InsertReserva(ReservaCreateDTO reservaCreateDTO);
        Task<bool> UpdateReserva(ReservaDTO reservaDTO);
        Task<bool> DeleteReserva(int id);
    }
}
