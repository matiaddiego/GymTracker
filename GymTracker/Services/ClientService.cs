using GymTracker.Data;
using GymTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Services;

public class ClientService
{
    private readonly AppDbContext _context;

    public ClientService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Client>> GetAllAsync(string? search = null, bool? onlyActive = null)
    {
        var query = _context.Clients
            .Include(c => c.Plan)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(c =>
                c.FullName.ToLower().Contains(s) ||
                c.Email.ToLower().Contains(s));
        }

        if (onlyActive.HasValue)
        {
            query = query.Where(c => c.IsActive == onlyActive.Value);
        }

        return await query
            .OrderBy(c => c.FullName)
            .ToListAsync();
    }

    public async Task<Client?> GetByIdAsync(int id)
    => await _context.Clients
        .Include(c => c.Plan)
        .FirstOrDefaultAsync(c => c.Id == id);
    public async Task AddAsync(Client client)
    {
        _context.Clients.Add(client);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Client client)
    {
        _context.Clients.Update(client);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client is null) return false;

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ToggleActiveAsync(int id)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client is null) return false;

        client.IsActive = !client.IsActive;
        await _context.SaveChangesAsync();
        return true;
    }
}