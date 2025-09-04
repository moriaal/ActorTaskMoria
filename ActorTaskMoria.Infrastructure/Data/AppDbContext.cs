using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ActorTaskMoria.Domain.Entities;

namespace ActorTaskMoria.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<Actor> Actors => Set<Actor>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
}
