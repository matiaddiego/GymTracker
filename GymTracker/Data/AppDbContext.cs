using System.Collections.Generic;
using GymTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Plan> Plans => Set<Plan>();
}