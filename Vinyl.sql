-- Table for vinyl records. Column names must match VinylEntities.cs (VinylID, Title, Year).
--
-- IF DIFFERENT NAMES (e.g. CDs): In THIS file change: Vinyl -> CD (table name); VinylID -> CDID; Title -> AlbumName (column names).
-- Then run: sqlite3 CDs.db -init CDs.sql (and rename this file to CDs.sql if you like).
-- Also change names in: VinylEntities.cs, VinylContext.cs, Program.cs (see checklist at top of Program.cs).
--
CREATE TABLE IF NOT EXISTS Vinyl (
    VinylID INTEGER PRIMARY KEY AUTOINCREMENT,
    Title TEXT NOT NULL,
    Year INTEGER NOT NULL
);

-- Sample vinyl records (album title and release year).
INSERT INTO Vinyl (Title, Year) VALUES ('Abbey Road', 1969);
INSERT INTO Vinyl (Title, Year) VALUES ('Dark Side of the Moon', 1973);
INSERT INTO Vinyl (Title, Year) VALUES ('Rumours', 1977);
INSERT INTO Vinyl (Title, Year) VALUES ('Back in Black', 1980);
INSERT INTO Vinyl (Title, Year) VALUES ('Thriller', 1982);
INSERT INTO Vinyl (Title, Year) VALUES ('Nevermind', 1991);
INSERT INTO Vinyl (Title, Year) VALUES ('OK Computer', 1997);
INSERT INTO Vinyl (Title, Year) VALUES ('The Miseducation of Lauryn Hill', 1998);
INSERT INTO Vinyl (Title, Year) VALUES ('Is This It', 2001);
INSERT INTO Vinyl (Title, Year) VALUES ('Random Access Memories', 2013);
