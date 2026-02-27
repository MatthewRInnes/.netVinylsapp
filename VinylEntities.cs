// VinylEntities.cs – one film’s details (ID, title, year). Names here must match the database table.
//
// IF DIFFERENT NAMES (e.g. CDs): In THIS file change: class Vinyl -> CD; VinylID -> CDID; Title -> AlbumName.
// Then change the same names in VinylContext.cs, Vinyl.sql, and Program.cs (see checklist at top of Program.cs).

namespace VinylDetails
{
	public class Vinyl
    {
		public int VinylID { get; set; }
        public string Title { get; set; } = string.Empty;
		public int Year { get; set; }
    }
}
