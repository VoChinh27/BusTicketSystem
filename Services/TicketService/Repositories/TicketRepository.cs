using BusTicket.Services.TicketService.Data;
using BusTicket.Services.TicketService.Models;
using System.Threading.Tasks;

namespace BusTicket.Services.TicketService.Repositories
{
    public class TicketRepository : ITicketRepository
    {
        private readonly TicketDbContext _context;
        public TicketRepository(TicketDbContext context) { _context = context; }

        public async Task AddAsync(Ticket ticket)
        {
            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Ticket ticket)
        {
            _context.Tickets.Update(ticket);
            await _context.SaveChangesAsync();
        }
        public async Task<Ticket> GetByIdAsync(int id) => await _context.Tickets.FindAsync(id);
    }
}