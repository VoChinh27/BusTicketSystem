using BusTicket.Services.TicketService.Models;
using System.Threading.Tasks;

namespace BusTicket.Services.TicketService.Repositories
{
    public interface ITicketRepository
    {
        Task AddAsync(Ticket ticket);
        Task UpdateAsync(Ticket ticket);
        Task<Ticket> GetByIdAsync(int id);
    }
}