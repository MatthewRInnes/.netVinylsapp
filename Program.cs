// This app lets you add, view, change and remove vinyl records. Everything is driven by a menu.
//
// ========== IF YOU USE DIFFERENT NAMES (e.g. CDs instead of Vinyls) ==========
// Change the same names everywhere so they all match. Edit these files:
//
//   (1) VinylEntities.cs
//       - Class name: Vinyl -> CD (or your entity name).
//       - Property names: VinylID -> CDID, Title -> AlbumName (or whatever you need). Keep Year or rename.
//       - Names here must match the table and columns in Vinyl.sql.
//
//   (2) VinylContext.cs
//       - Class name: VinylDatabase -> CdDatabase (must match what you use in Program.cs).
//       - DbSet: Vinyl -> CDs (e.g. "public DbSet<CD> CDs { get; set; }").
//       - Data Source: "Vinyl.db" -> "CDs.db" (the file name of your database).
//
//   (3) Vinyl.sql (or rename to CDs.sql)
//       - Table name: Vinyl -> CD (must match your entity class name in C#).
//       - Column names: VinylID -> CDID, Title -> AlbumName (must match VinylEntities.cs).
//       - Then run: sqlite3 CDs.db -init CDs.sql (so the file and table names match).
//
//   (4) Program.cs (this file)
//       - using: VinylDetails -> your namespace (e.g. CdDetails) if you changed it elsewhere.
//       - Every VinylDatabase -> CdDatabase, db.Vinyl -> db.CDs, Vinyl -> CD, vinyl -> cd.
//       - Method names: CreateVinyl -> CreateCD, ReadAllVinyls -> ReadAllCDs, UpdateVinyl -> UpdateCD, DeleteVinyl -> DeleteCD.
//       - Menu text and prompts: "vinyl" / "Vinyl" -> "CD" / "CDs".
//       - Property names in code: VinylID -> CDID, Title -> AlbumName (match VinylEntities.cs).
//
// After editing, all four places must use the same names for the "thing" (e.g. CD), its ID (e.g. CDID), and its list (e.g. CDs).
// ========== END OF CHECKLIST ==========

using VinylDetails;

// -------- Main loop: show the menu again and again until the user picks Exit --------
while (true)
{
    ShowMenu();
    var choice = Console.ReadLine()?.Trim();

    switch (choice)
    {
        case "1": CreateVinyl(); break;
        case "2": ReadAllVinyls(); break;
        case "3": UpdateVinyl(); break;
        case "4": DeleteVinyl(); break;
        case "5":
            Console.WriteLine("Goodbye.");
            return;
        default:
            Console.WriteLine("Invalid option. Please choose 1–5.");
            break;
    }

    Console.WriteLine();
}

// -------- Show the list of options on screen --------
// TO CHANGE FOR CDs: Replace "Vinyl" in the menu title and option text with "CD" (or your entity name).
static void ShowMenu()
{
    Console.WriteLine("--- Vinyl CRUD ---");
    Console.WriteLine("1. Create (add a vinyl)");
    Console.WriteLine("2. Read (list all vinyls)");
    Console.WriteLine("3. Update (edit a vinyl)");
    Console.WriteLine("4. Delete (remove a vinyl)");
    Console.WriteLine("5. Exit");
    Console.Write("Choice (1–5): ");
}

// -------- CREATE: Add a new vinyl --------
// TO CHANGE FOR CDs: (1) CreateVinyl → CreateCD. (2) VinylDatabase → your context. (3) new Vinyl { Title, Year } → new CD { AlbumName, Year } (match your entity). (4) db.Vinyl.Add → db.CDs.Add. (5) vinyl.VinylID / Title / Year in messages → your ID/title/year property names.
static void CreateVinyl()
{
    // Ask for the album title.
    Console.Write("Title: ");
    var title = Console.ReadLine()?.Trim();
    if (string.IsNullOrEmpty(title))
    {
        Console.WriteLine("Title cannot be empty.");
        return;
    }

    // Ask for the year and make sure it’s a sensible number.
    Console.Write("Year: ");
    if (!int.TryParse(Console.ReadLine(), out var year) || year < 1900 || year > 2100)
    {
        Console.WriteLine("Please enter a valid year (e.g. 1975).");
        return;
    }

    // Open the vinyl list, add this new record, save it, then show the new ID.
    using (var db = new VinylDatabase())
    {
        var vinyl = new Vinyl { Title = title, Year = year };
        db.Vinyl.Add(vinyl);
        db.SaveChanges();
        Console.WriteLine($"Added: {vinyl.Title} ({vinyl.Year}) — ID {vinyl.VinylID}");
    }
}

// -------- READ: Show all vinyls --------
// TO CHANGE FOR CDs (or another DB): (1) Method name e.g. ReadAllCDs. (2) VinylDatabase → your context (e.g. CdDatabase). (3) db.Vinyl → db.CDs (your DbSet name). (4) v.Year, v.Title, v.VinylID → your entity’s properties (e.g. v.CDID, v.AlbumName). (5) "vinyls" / "vinyl(s)" in messages → "CDs" etc.
static void ReadAllVinyls()
{
    // TO CHANGE: VinylDatabase -> your context class (e.g. CdDatabase).
    using (var db = new VinylDatabase())
    {
        // TO CHANGE: db.Vinyl -> your DbSet (e.g. db.CDs). OrderBy(v => v.Year) -> your sort field (e.g. v.ReleaseYear).
        var vinyls = db.Vinyl.OrderBy(v => v.Year).ToList();
        if (vinyls.Count == 0)
        {
            // TO CHANGE: message text (e.g. "No CDs in the database.").
            Console.WriteLine("No vinyls in the database.");
            return;
        }
        // TO CHANGE: message and variable name (e.g. cds, "CD(s)").
        Console.WriteLine($"Found {vinyls.Count} vinyl(s):");
        foreach (var v in vinyls)
            // TO CHANGE: v.VinylID, v.Year, v.Title -> your entity fields (e.g. v.CDID, v.Year, v.AlbumName).
            Console.WriteLine($"  ID {v.VinylID}: {v.Year} – {v.Title}");
    }
}

// -------- UPDATE: Change an existing vinyl --------
// TO CHANGE FOR CDs: (1) UpdateVinyl → UpdateCD. (2) VinylDatabase → your context. (3) db.Vinyl.Find → db.CDs.Find. (4) vinyl.Title / vinyl.Year → your entity’s properties (e.g. AlbumName, Year). (5) Prompt text "Vinyl ID" → "CD ID" etc.
static void UpdateVinyl()
{
    // Ask which vinyl to change (by its ID number).
    Console.Write("Enter the Vinyl ID to update: ");
    if (!int.TryParse(Console.ReadLine(), out var id))
    {
        Console.WriteLine("Invalid ID.");
        return;
    }

    using (var db = new VinylDatabase())
    {
        // Look up that vinyl. If it doesn’t exist, say so and stop.
        var vinyl = db.Vinyl.Find(id);
        if (vinyl == null)
        {
            Console.WriteLine($"No vinyl with ID {id}.");
            return;
        }

        // Show what it is now, then ask for new title and year (Enter = keep current).
        Console.WriteLine($"Current: {vinyl.Title} ({vinyl.Year})");
        Console.Write("New title (or press Enter to keep): ");
        var newTitle = Console.ReadLine()?.Trim();
        if (!string.IsNullOrEmpty(newTitle))
            vinyl.Title = newTitle;

        Console.Write("New year (or press Enter to keep): ");
        var yearInput = Console.ReadLine()?.Trim();
        if (!string.IsNullOrEmpty(yearInput) && int.TryParse(yearInput, out var newYear) && newYear >= 1900 && newYear <= 2100)
            vinyl.Year = newYear;

        // Save the changes.
        db.SaveChanges();
        Console.WriteLine($"Updated: {vinyl.Title} ({vinyl.Year})");
    }
}

// -------- DELETE: Remove a vinyl --------
// TO CHANGE FOR CDs: (1) DeleteVinyl → DeleteCD. (2) VinylDatabase → your context. (3) db.Vinyl.Find / db.Vinyl.Remove → db.CDs.Find / db.CDs.Remove. (4) vinyl.Title, vinyl.Year in messages → your entity’s properties. (5) "Vinyl ID" in prompt → "CD ID".
static void DeleteVinyl()
{
    // Ask which vinyl to remove (by its ID number).
    Console.Write("Enter the Vinyl ID to delete: ");
    if (!int.TryParse(Console.ReadLine(), out var id))
    {
        Console.WriteLine("Invalid ID.");
        return;
    }

    using (var db = new VinylDatabase())
    {
        // Look up that vinyl. If it doesn’t exist, say so and stop.
        var vinyl = db.Vinyl.Find(id);
        if (vinyl == null)
        {
            Console.WriteLine($"No vinyl with ID {id}.");
            return;
        }

        // Remove it and save.
        db.Vinyl.Remove(vinyl);
        db.SaveChanges();
        Console.WriteLine($"Deleted: {vinyl.Title} ({vinyl.Year})");
    }
}
