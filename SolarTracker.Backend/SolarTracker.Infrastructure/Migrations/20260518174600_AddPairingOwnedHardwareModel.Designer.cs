using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SolarTracker.Infrastructure.Persistence;

#nullable disable

namespace SolarTracker.Infrastructure.Migrations
{
    [DbContext(typeof(SolarTrackerDbContext))]
    [Migration("20260518174600_AddPairingOwnedHardwareModel")]
    public partial class AddPairingOwnedHardwareModel
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
        }
    }
}
