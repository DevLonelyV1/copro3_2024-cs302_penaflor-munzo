//database namin sir
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Data.Sqlite;

public class CharacterEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }

    public string? BodyType { get; set; }
    public string? WeightAdj { get; set; }
    public string? HeightAdj { get; set; }


    public string? FOV { get; set; }
    public string? Gender { get; set; }
    public string? Traits { get; set; }


    public string? HairColor { get; set; }
    public string? Shirt { get; set; }
    public string? Pants { get; set; }
    public string? Markings { get; set; }
    public string? Cosmetics { get; set; }
    public string? Helmet { get; set; }
    public string? ArmorType { get; set; }
    public string? ShoeType { get; set; }
    public string? MaskType { get; set; }
    public string? ArmorWeight { get; set; }
    public string? Backpack { get; set; }
    public string? Gloves { get; set; }
    public string? Goggles { get; set; }
    public string? WeaponType { get; set; }
    public string? Parachute { get; set; }
    public string? Trinkets { get; set; }
    public string? Pets { get; set; }

    public bool? ColorBlindVision { get; set; }
    public string? SpecialAbility { get; set; }

    public DateTime CreatedAt { get; set; }
}

public class GameDbContext : IDisposable
{
    private const string DbFile = "game.db";
    private const string ConnectionString = "Data Source=" + DbFile;
    private readonly SqliteConnection connection;
    private bool disposedValue;

    public GameDbContext()
    {
        // Ensure directory exists
        try
        {
            var dir = Path.GetDirectoryName(DbFile);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);
        }
        catch { }

        connection = new SqliteConnection(ConnectionString);
        connection.Open();
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Characters (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    Age INTEGER NOT NULL,
    BodyType TEXT,
    WeightAdj TEXT,
    HeightAdj TEXT,
    FOV TEXT,
    Gender TEXT,
    Traits TEXT,
    HairColor TEXT,
    Shirt TEXT,
    Pants TEXT,
    Markings TEXT,
    Cosmetics TEXT,
    Helmet TEXT,
    ArmorType TEXT,
    ShoeType TEXT,
    MaskType TEXT,
    ArmorWeight TEXT,
    Backpack TEXT,
    Gloves TEXT,
    Goggles TEXT,
    WeaponType TEXT,
    Parachute TEXT,
    Trinkets TEXT,
    Pets TEXT,
    ColorBlindVision INTEGER,
    SpecialAbilityName TEXT,
    CreatedAt TEXT
);
";
        cmd.ExecuteNonQuery();

        AddMissingColumns();
    }

    private void AddMissingColumns()
    {
        var columnsToAdd = new[]
        {
            ("FOV", "TEXT"),
            ("Gender", "TEXT"),
            ("Traits", "TEXT"),
            ("ColorBlindVision", "INTEGER"),
            ("SpecialAbilityName", "TEXT"),
        };

        foreach (var (columnName, columnType) in columnsToAdd)
        {
            try
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = $"ALTER TABLE Characters ADD COLUMN {columnName} {columnType}";
                cmd.ExecuteNonQuery();
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 1) // SQLITE_ERROR, column may already exist
            {
                // Column already exists, ignore
                continue;
            }
        }
    }

    public int InsertCharacter(CharacterEntity entity)
    {
        try
        {
            using var tx = connection.BeginTransaction();
            using var cmd = connection.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = @"INSERT INTO Characters (Name, Age, BodyType, WeightAdj, HeightAdj, FOV, Gender, Traits, HairColor, Shirt, Pants, Markings, Cosmetics, Helmet, ArmorType, ShoeType, MaskType, ArmorWeight, Backpack, Gloves, Goggles, WeaponType, Parachute, Trinkets, Pets, ColorBlindVision, SpecialAbilityName, CreatedAt)
VALUES (@Name, @Age, @BodyType, @WeightAdj, @HeightAdj, @FOV, @Gender, @Traits, @HairColor, @Shirt, @Pants, @Markings, @Cosmetics, @Helmet, @ArmorType, @ShoeType, @MaskType, @ArmorWeight, @Backpack, @Gloves, @Goggles, @WeaponType, @Parachute, @Trinkets, @Pets, @ColorBlindVision, @SpecialAbilityName, @CreatedAt);";
            cmd.Parameters.AddWithValue("@Name", entity.Name);
            cmd.Parameters.AddWithValue("@Age", entity.Age);
            cmd.Parameters.AddWithValue("@BodyType", entity.BodyType ?? string.Empty);
            cmd.Parameters.AddWithValue("@WeightAdj", entity.WeightAdj ?? string.Empty);
            cmd.Parameters.AddWithValue("@HeightAdj", entity.HeightAdj ?? string.Empty);

            cmd.Parameters.AddWithValue("@FOV", entity.FOV ?? string.Empty);
            cmd.Parameters.AddWithValue("@Gender", entity.Gender ?? string.Empty);
            cmd.Parameters.AddWithValue("@Traits", entity.Traits ?? string.Empty);

            cmd.Parameters.AddWithValue("@HairColor", entity.HairColor ?? string.Empty);
            cmd.Parameters.AddWithValue("@Shirt", entity.Shirt ?? string.Empty);
            cmd.Parameters.AddWithValue("@Pants", entity.Pants ?? string.Empty);
            cmd.Parameters.AddWithValue("@Markings", entity.Markings ?? string.Empty);
            cmd.Parameters.AddWithValue("@Cosmetics", entity.Cosmetics ?? string.Empty);
            cmd.Parameters.AddWithValue("@Helmet", entity.Helmet ?? string.Empty);
            cmd.Parameters.AddWithValue("@ArmorType", entity.ArmorType ?? string.Empty);
            cmd.Parameters.AddWithValue("@ShoeType", entity.ShoeType ?? string.Empty);
            cmd.Parameters.AddWithValue("@MaskType", entity.MaskType ?? string.Empty);
            cmd.Parameters.AddWithValue("@ArmorWeight", entity.ArmorWeight ?? string.Empty);
            cmd.Parameters.AddWithValue("@Backpack", entity.Backpack ?? string.Empty);
            cmd.Parameters.AddWithValue("@Gloves", entity.Gloves ?? string.Empty);
            cmd.Parameters.AddWithValue("@Goggles", entity.Goggles ?? string.Empty);
            cmd.Parameters.AddWithValue("@WeaponType", entity.WeaponType ?? string.Empty);
            cmd.Parameters.AddWithValue("@Parachute", entity.Parachute ?? string.Empty);
            cmd.Parameters.AddWithValue("@Trinkets", entity.Trinkets ?? string.Empty);
            cmd.Parameters.AddWithValue("@Pets", entity.Pets ?? string.Empty);

            // store ColorBlindVision as INTEGER 0/1 or NULL
            if (entity.ColorBlindVision.HasValue)
                cmd.Parameters.AddWithValue("@ColorBlindVision", entity.ColorBlindVision.Value ? 1 : 0);
            else
                cmd.Parameters.AddWithValue("@ColorBlindVision", DBNull.Value);

            cmd.Parameters.AddWithValue("@SpecialAbilityName", entity.SpecialAbility ?? string.Empty);
            cmd.Parameters.AddWithValue("@CreatedAt", (entity.CreatedAt == default ? DateTime.UtcNow : entity.CreatedAt).ToString("o"));

            cmd.ExecuteNonQuery();

            cmd.CommandText = "SELECT last_insert_rowid();";
            var scalar = cmd.ExecuteScalar();
            var id = Convert.ToInt32(scalar);

            tx.Commit();

            Logger.Info($"Inserted character '{entity.Name}' with Id={id}");
            return id;
        }
        catch (Exception ex)
        {
            Logger.Error($"InsertCharacter failed: {ex.Message}");
            return 0;
        }
    }

    public List<CharacterEntity> GetAllCharacters()
    {
        var list = new List<CharacterEntity>();
        try
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM Characters ORDER BY Id";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var c = new CharacterEntity
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Name = reader.IsDBNull(reader.GetOrdinal("Name")) ? string.Empty : reader.GetString(reader.GetOrdinal("Name")),
                    Age = reader.IsDBNull(reader.GetOrdinal("Age")) ? 0 : reader.GetInt32(reader.GetOrdinal("Age")),
                    BodyType = reader.IsDBNull(reader.GetOrdinal("BodyType")) ? null : reader.GetString(reader.GetOrdinal("BodyType")),
                    WeightAdj = reader.IsDBNull(reader.GetOrdinal("WeightAdj")) ? null : reader.GetString(reader.GetOrdinal("WeightAdj")),
                    HeightAdj = reader.IsDBNull(reader.GetOrdinal("HeightAdj")) ? null : reader.GetString(reader.GetOrdinal("HeightAdj")),
                    FOV = reader.IsDBNull(reader.GetOrdinal("FOV")) ? null : reader.GetString(reader.GetOrdinal("FOV")),
                    Gender = reader.IsDBNull(reader.GetOrdinal("Gender")) ? null : reader.GetString(reader.GetOrdinal("Gender")),
                    Traits = reader.IsDBNull(reader.GetOrdinal("Traits")) ? null : reader.GetString(reader.GetOrdinal("Traits")),
                    HairColor = reader.IsDBNull(reader.GetOrdinal("HairColor")) ? null : reader.GetString(reader.GetOrdinal("HairColor")),
                    Shirt = reader.IsDBNull(reader.GetOrdinal("Shirt")) ? null : reader.GetString(reader.GetOrdinal("Shirt")),
                    Pants = reader.IsDBNull(reader.GetOrdinal("Pants")) ? null : reader.GetString(reader.GetOrdinal("Pants")),
                    Markings = reader.IsDBNull(reader.GetOrdinal("Markings")) ? null : reader.GetString(reader.GetOrdinal("Markings")),
                    Cosmetics = reader.IsDBNull(reader.GetOrdinal("Cosmetics")) ? null : reader.GetString(reader.GetOrdinal("Cosmetics")),
                    Helmet = reader.IsDBNull(reader.GetOrdinal("Helmet")) ? null : reader.GetString(reader.GetOrdinal("Helmet")),
                    ArmorType = reader.IsDBNull(reader.GetOrdinal("ArmorType")) ? null : reader.GetString(reader.GetOrdinal("ArmorType")),
                    ShoeType = reader.IsDBNull(reader.GetOrdinal("ShoeType")) ? null : reader.GetString(reader.GetOrdinal("ShoeType")),
                    MaskType = reader.IsDBNull(reader.GetOrdinal("MaskType")) ? null : reader.GetString(reader.GetOrdinal("MaskType")),
                    ArmorWeight = reader.IsDBNull(reader.GetOrdinal("ArmorWeight")) ? null : reader.GetString(reader.GetOrdinal("ArmorWeight")),
                    Backpack = reader.IsDBNull(reader.GetOrdinal("Backpack")) ? null : reader.GetString(reader.GetOrdinal("Backpack")),
                    Gloves = reader.IsDBNull(reader.GetOrdinal("Gloves")) ? null : reader.GetString(reader.GetOrdinal("Gloves")),
                    Goggles = reader.IsDBNull(reader.GetOrdinal("Goggles")) ? null : reader.GetString(reader.GetOrdinal("Goggles")),
                    WeaponType = reader.IsDBNull(reader.GetOrdinal("WeaponType")) ? null : reader.GetString(reader.GetOrdinal("WeaponType")),
                    Parachute = reader.IsDBNull(reader.GetOrdinal("Parachute")) ? null : reader.GetString(reader.GetOrdinal("Parachute")),
                    Trinkets = reader.IsDBNull(reader.GetOrdinal("Trinkets")) ? null : reader.GetString(reader.GetOrdinal("Trinkets")),
                    Pets = reader.IsDBNull(reader.GetOrdinal("Pets")) ? null : reader.GetString(reader.GetOrdinal("Pets")),
                    SpecialAbility = reader.IsDBNull(reader.GetOrdinal("SpecialAbilityName")) ? null : reader.GetString(reader.GetOrdinal("SpecialAbilityName")),
                    ColorBlindVision = reader.IsDBNull(reader.GetOrdinal("ColorBlindVision")) ? null : (bool?)(reader.GetInt32(reader.GetOrdinal("ColorBlindVision")) != 0),
                    CreatedAt = reader.IsDBNull(reader.GetOrdinal("CreatedAt")) ? DateTime.MinValue : DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedAt")))
                };
                list.Add(c);
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"GetAllCharacters failed: {ex.Message}");
        }
        return list;
    }

    public CharacterEntity? GetCharacterById(int id)
    {
        try
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM Characters WHERE Id = @Id LIMIT 1";
            cmd.Parameters.AddWithValue("@Id", id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new CharacterEntity
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Name = reader.IsDBNull(reader.GetOrdinal("Name")) ? string.Empty : reader.GetString(reader.GetOrdinal("Name")),
                    Age = reader.IsDBNull(reader.GetOrdinal("Age")) ? 0 : reader.GetInt32(reader.GetOrdinal("Age")),
                    BodyType = reader.IsDBNull(reader.GetOrdinal("BodyType")) ? null : reader.GetString(reader.GetOrdinal("BodyType")),
                    WeightAdj = reader.IsDBNull(reader.GetOrdinal("WeightAdj")) ? null : reader.GetString(reader.GetOrdinal("WeightAdj")),
                    HeightAdj = reader.IsDBNull(reader.GetOrdinal("HeightAdj")) ? null : reader.GetString(reader.GetOrdinal("HeightAdj")),
                    FOV = reader.IsDBNull(reader.GetOrdinal("FOV")) ? null : reader.GetString(reader.GetOrdinal("FOV")),
                    Gender = reader.IsDBNull(reader.GetOrdinal("Gender")) ? null : reader.GetString(reader.GetOrdinal("Gender")),
                    Traits = reader.IsDBNull(reader.GetOrdinal("Traits")) ? null : reader.GetString(reader.GetOrdinal("Traits")),
                    HairColor = reader.IsDBNull(reader.GetOrdinal("HairColor")) ? null : reader.GetString(reader.GetOrdinal("HairColor")),
                    Shirt = reader.IsDBNull(reader.GetOrdinal("Shirt")) ? null : reader.GetString(reader.GetOrdinal("Shirt")),
                    Pants = reader.IsDBNull(reader.GetOrdinal("Pants")) ? null : reader.GetString(reader.GetOrdinal("Pants")),
                    Markings = reader.IsDBNull(reader.GetOrdinal("Markings")) ? null : reader.GetString(reader.GetOrdinal("Markings")),
                    Cosmetics = reader.IsDBNull(reader.GetOrdinal("Cosmetics")) ? null : reader.GetString(reader.GetOrdinal("Cosmetics")),
                    Helmet = reader.IsDBNull(reader.GetOrdinal("Helmet")) ? null : reader.GetString(reader.GetOrdinal("Helmet")),
                    ArmorType = reader.IsDBNull(reader.GetOrdinal("ArmorType")) ? null : reader.GetString(reader.GetOrdinal("ArmorType")),
                    ShoeType = reader.IsDBNull(reader.GetOrdinal("ShoeType")) ? null : reader.GetString(reader.GetOrdinal("ShoeType")),
                    MaskType = reader.IsDBNull(reader.GetOrdinal("MaskType")) ? null : reader.GetString(reader.GetOrdinal("MaskType")),
                    ArmorWeight = reader.IsDBNull(reader.GetOrdinal("ArmorWeight")) ? null : reader.GetString(reader.GetOrdinal("ArmorWeight")),
                    Backpack = reader.IsDBNull(reader.GetOrdinal("Backpack")) ? null : reader.GetString(reader.GetOrdinal("Backpack")),
                    Gloves = reader.IsDBNull(reader.GetOrdinal("Gloves")) ? null : reader.GetString(reader.GetOrdinal("Gloves")),
                    Goggles = reader.IsDBNull(reader.GetOrdinal("Goggles")) ? null : reader.GetString(reader.GetOrdinal("Goggles")),
                    WeaponType = reader.IsDBNull(reader.GetOrdinal("WeaponType")) ? null : reader.GetString(reader.GetOrdinal("WeaponType")),
                    Parachute = reader.IsDBNull(reader.GetOrdinal("Parachute")) ? null : reader.GetString(reader.GetOrdinal("Parachute")),
                    Trinkets = reader.IsDBNull(reader.GetOrdinal("Trinkets")) ? null : reader.GetString(reader.GetOrdinal("Trinkets")),
                    Pets = reader.IsDBNull(reader.GetOrdinal("Pets")) ? null : reader.GetString(reader.GetOrdinal("Pets")),
                    SpecialAbility = reader.IsDBNull(reader.GetOrdinal("SpecialAbilityName")) ? null : reader.GetString(reader.GetOrdinal("SpecialAbilityName")),
                    ColorBlindVision = reader.IsDBNull(reader.GetOrdinal("ColorBlindVision")) ? null : (bool?)(reader.GetInt32(reader.GetOrdinal("ColorBlindVision")) != 0),
                    CreatedAt = reader.IsDBNull(reader.GetOrdinal("CreatedAt")) ? DateTime.MinValue : DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedAt")))
                };
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"GetCharacterById failed: {ex.Message}");
        }
        return null;
    }

    public bool DeleteCharacter(int id)
    {
        try
        {
            using var tx = connection.BeginTransaction();
            using var cmd = connection.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = "DELETE FROM Characters WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", id);
            var affected = cmd.ExecuteNonQuery();
            tx.Commit();
            Logger.Info($"Deleted character Id={id}, affected={affected}");
            return affected > 0;
        }
        catch (Exception ex)
        {
            Logger.Error($"DeleteCharacter failed: {ex.Message}");
            return false;
        }
    }

    public bool UpdateCharacter(CharacterEntity entity)
    {
        if (entity == null || entity.Id <= 0)
            return false;
        try
        {
            using var tx = connection.BeginTransaction();
            using var cmd = connection.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = @"UPDATE Characters SET
Name = @Name,
Age = @Age,
BodyType = @BodyType,
WeightAdj = @WeightAdj,
HeightAdj = @HeightAdj,
FOV = @FOV,
Gender = @Gender,
Traits = @Traits,
HairColor = @HairColor,
Shirt = @Shirt,
Pants = @Pants,
Markings = @Markings,
Cosmetics = @Cosmetics,
Helmet = @Helmet,
ArmorType = @ArmorType,
ShoeType = @ShoeType,
MaskType = @MaskType,
ArmorWeight = @ArmorWeight,
Backpack = @Backpack,
Gloves = @Gloves,
Goggles = @Goggles,
WeaponType = @WeaponType,
Parachute = @Parachute,
Trinkets = @Trinkets,
Pets = @Pets,
SpecialAbilityName = @SpecialAbilityName,
ColorBlindVision = @ColorBlindVision,
CreatedAt = @CreatedAt
WHERE Id = @Id";

            cmd.Parameters.AddWithValue("@Name", entity.Name);
            cmd.Parameters.AddWithValue("@Age", entity.Age);
            cmd.Parameters.AddWithValue("@BodyType", entity.BodyType ?? string.Empty);
            cmd.Parameters.AddWithValue("@WeightAdj", entity.WeightAdj ?? string.Empty);
            cmd.Parameters.AddWithValue("@HeightAdj", entity.HeightAdj ?? string.Empty);
            cmd.Parameters.AddWithValue("@FOV", entity.FOV ?? string.Empty);
            cmd.Parameters.AddWithValue("@Gender", entity.Gender ?? string.Empty);
            cmd.Parameters.AddWithValue("@Traits", entity.Traits ?? string.Empty);
            cmd.Parameters.AddWithValue("@HairColor", entity.HairColor ?? string.Empty);
            cmd.Parameters.AddWithValue("@Shirt", entity.Shirt ?? string.Empty);
            cmd.Parameters.AddWithValue("@Pants", entity.Pants ?? string.Empty);
            cmd.Parameters.AddWithValue("@Markings", entity.Markings ?? string.Empty);
            cmd.Parameters.AddWithValue("@Cosmetics", entity.Cosmetics ?? string.Empty);
            cmd.Parameters.AddWithValue("@Helmet", entity.Helmet ?? string.Empty);
            cmd.Parameters.AddWithValue("@ArmorType", entity.ArmorType ?? string.Empty);
            cmd.Parameters.AddWithValue("@ShoeType", entity.ShoeType ?? string.Empty);
            cmd.Parameters.AddWithValue("@MaskType", entity.MaskType ?? string.Empty);
            cmd.Parameters.AddWithValue("@ArmorWeight", entity.ArmorWeight ?? string.Empty);
            cmd.Parameters.AddWithValue("@Backpack", entity.Backpack ?? string.Empty);
            cmd.Parameters.AddWithValue("@Gloves", entity.Gloves ?? string.Empty);
            cmd.Parameters.AddWithValue("@Goggles", entity.Goggles ?? string.Empty);
            cmd.Parameters.AddWithValue("@WeaponType", entity.WeaponType ?? string.Empty);
            cmd.Parameters.AddWithValue("@Parachute", entity.Parachute ?? string.Empty);
            cmd.Parameters.AddWithValue("@Trinkets", entity.Trinkets ?? string.Empty);
            cmd.Parameters.AddWithValue("@Pets", entity.Pets ?? string.Empty);
            cmd.Parameters.AddWithValue("@SpecialAbilityName", entity.SpecialAbility ?? string.Empty);
            if (entity.ColorBlindVision.HasValue)
                cmd.Parameters.AddWithValue("@ColorBlindVision", entity.ColorBlindVision.Value ? 1 : 0);
            else
                cmd.Parameters.AddWithValue("@ColorBlindVision", DBNull.Value);
            cmd.Parameters.AddWithValue("@CreatedAt", (entity.CreatedAt == default ? DateTime.UtcNow : entity.CreatedAt).ToString("o"));
            cmd.Parameters.AddWithValue("@Id", entity.Id);

            var affected = cmd.ExecuteNonQuery();
            tx.Commit();
            Logger.Info($"Updated character Id={entity.Id}, affected={affected}");
            return affected > 0;
        }
        catch (Exception ex)
        {
            Logger.Error($"UpdateCharacter failed: {ex.Message}");
            return false;
        }
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!disposedValue)
        {
            if (disposing)
            {
                connection?.Dispose();
            }
            disposedValue = true;
        }
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}