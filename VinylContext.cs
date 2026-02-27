// VinylContext.cs – connects the app to the Vinyl database (Vinyl.db).
//
// IF DIFFERENT NAMES (e.g. CDs): In THIS file change: VinylDatabase -> CdDatabase; DbSet<Vinyl> Vinyl -> DbSet<CD> CDs; "Vinyl.db" -> "CDs.db".
// Then change the same names in: VinylEntities.cs (class and properties), Vinyl.sql (table/columns), Program.cs (see checklist at top).
// The DbSet name (e.g. Vinyl or CDs) is what you use in Program.cs as db.Vinyl or db.CDs.

using Microsoft.EntityFrameworkCore;

namespace VinylDetails
{
    // This class is the link between our code and the database.
	public class VinylDatabase : DbContext
    {
        // The list of vinyls we can read and change (one row per vinyl).
        public DbSet<Vinyl> Vinyl { get; set; }

        // Tell the app where the database file is (same folder as the program).
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=Vinyl.db");
        }
    }
}
