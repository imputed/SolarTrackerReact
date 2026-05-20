using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SolarTracker.Infrastructure.Persistence;

#nullable disable

namespace SolarTracker.Infrastructure.Migrations
{
    [DbContext(typeof(SolarTrackerDbContext))]
    [Migration("20260518210000_HardwareSemanticInventory")]
    partial class HardwareSemanticInventory
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
        }
    }
}
