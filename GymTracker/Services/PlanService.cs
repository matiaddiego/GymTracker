using GymTracker.Data;
using GymTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Services;

public class PlanService
{
    private readonly AppDbContext _context;

    public PlanService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Plan>> GetAllAsync()
    {
        return await _context.Plans
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<Plan?> GetByIdAsync(int id)
    {
        return await _context.Plans.FindAsync(id);
    }

    public async Task AddAsync(Plan plan)
    {
        _context.Plans.Add(plan);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Plan plan)
    {
        _context.Plans.Update(plan);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var plan = await _context.Plans.FindAsync(id);
        if (plan is null) return false;

        _context.Plans.Remove(plan);

        try
        {
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }
}