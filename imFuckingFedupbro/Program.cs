//program namin sir

using System;
using System.Globalization;
using System.Numerics;
using System.Text;
using System.Threading;
using System.Linq;
using System.Reflection;
using Microsoft.Data.Sqlite;
using System.Runtime.InteropServices.Marshalling;

public struct BodyType
{
    public string Value { get; }
    private BodyType(string value) { Value = value; }
    public static BodyType Slim => new BodyType("Slim");
    public static BodyType Average => new BodyType("Average");
    public static BodyType Bulky => new BodyType("Bulky");
    public override string ToString() => Value;
    public static BodyType FromString(string value)
    {
        return value switch
        {
            "Slim" => Slim,
            "Average" => Average,
            "Bulky" => Bulky,
            _ => Average,
        };
    }
}
public struct WeightClass
{
    public string Value { get; }
    private WeightClass(string value) { Value = value; }
    public static WeightClass Underweight => new WeightClass("Underweight");
    public static WeightClass Normal => new WeightClass("Normal");
    public static WeightClass Overweight => new WeightClass("Overweight");
    public override string ToString() => Value;
    public static WeightClass FromString(string value)
    {
        return value switch
        {
            "Underweight" => Underweight,
            "Normal" => Normal,
            "Overweight" => Overweight,
            _ => Normal,
        };
    }
}
public struct HeightClass
{
    public string Value { get; }
    private HeightClass(string value) { Value = value; }
    public static HeightClass Short => new HeightClass("Short");
    public static HeightClass Average => new HeightClass("Average");
    public static HeightClass Tall => new HeightClass("Tall");
    public override string ToString() => Value;
    public static HeightClass FromString(string value)
    {
        return value switch
        {
            "Short" => Short,
            "Average" => Average,
            "Tall" => Tall,
            _ => Average,
        };
    }
}
public struct ArmorClass
{
    public string Value { get; }
    private ArmorClass(string value) { Value = value; }
    public static ArmorClass Light => new ArmorClass("Light");
    public static ArmorClass Medium => new ArmorClass("Medium");
    public static ArmorClass Heavy => new ArmorClass("Heavy");
    public override string ToString() => Value;
    public static ArmorClass FromString(string value)
    {
        return value switch
        {
            "Light" => Light,
            "Medium" => Medium,
            "Heavy" => Heavy,
            _ => Medium,
        };
    }
}

public interface ICharacterOperations
{
    void SaveCharacter();
    void LoadCharacterData();
    bool ValidateCharacter();
}

public abstract class Character
{
    private string name = string.Empty;
    private int age;
    private int id;

    public int Id
    {
        get => id;
        set => id = value;
    }

    public string Name
    {
        get => name;
        set
        {
            if (value.Length < 3 || value.Length > 12)
                throw new ArgumentException("Name must be 3-12 characters");
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name must be at least contain characters");

            Console.Clear();
            name = value;
        }
    }

    public int Age
    {
        get => age;
        set
        {
            if (value < 3 || value > 16)
                throw new ArgumentException("Age must be 3-16 years");
            Console.Clear();
            age = value;
        }
    }

    public abstract void DisplayInfo();

    public virtual void Initialize()
    {
        Console.Clear();
        Console.WriteLine("Character initialized with basic attributes");
        Thread.Sleep(1000);
        Console.Clear();
    }

    public virtual void Initialize(string message)
    {
        Console.Clear();
        Console.WriteLine(message);
        Thread.Sleep(1000);
        Console.Clear();
    }
}

public delegate void CharacterCreatedHandler(object sender, string characterName);
public delegate void GameEvent(string message);

public class Kids : Character, ICharacterOperations
{
    public event CharacterCreatedHandler CharacterCreated;
    public static event GameEvent OnGameEvent;

    private BodyType bodyType;
    private WeightClass weightClass;
    private HeightClass heightClass;
    private ArmorClass armorClass;

    private const int MIN_NAME_LENGTH = 3;
    private const int MAX_NAME_LENGTH = 8;
    private const int MIN_AGE = 3;
    private const int MAX_AGE = 16;
    private const int DISPLAY_DELAY = 1000;

    public BodyType BodyType
    {
        get => bodyType;
        set => bodyType = value;
    }

    public WeightClass WeightAdj { get; set; }
    public HeightClass HeightAdj { get; set; }

    public string FOV { get; private set; } = string.Empty;
    public string Gender { get; private set; } = string.Empty;
    public string Traits { get; private set; } = string.Empty;


    public string HairColor { get; private set; } = string.Empty;
    public string Shirt { get; private set; } = string.Empty;
    public string Pants { get; private set; } = string.Empty;
    public string Markings { get; private set; } = string.Empty;
    public string Cosmetics { get; private set; } = string.Empty;
    public string Helmet { get; private set; } = string.Empty;
    public string ArmorType { get; private set; } = string.Empty;
    public string ShoeType { get; private set; } = string.Empty;
    public string MaskType { get; private set; } = string.Empty;
    public ArmorClass ArmorWeight { get; private set; }
    public string Backpack { get; private set; } = string.Empty;
    public string Gloves { get; private set; } = string.Empty;
    public string Goggles { get; private set; } = string.Empty;
    public string WeaponType { get; private set; } = string.Empty;
    public string Parachute { get; private set; } = string.Empty;
    public string Trinkets { get; private set; } = string.Empty;
    public string Pets { get; private set; } = string.Empty;

    public bool ColorBlindVision { get; set; } = false;

    public Kids()
    {
        this.Initialize("New kid instance created!");
    }

    public Kids(string name, int age) : this()
    {
        try
        {
            this.Name = name;
            this.Age = age;
            OnGameEvent?.Invoke($"New kid {name} created successfully!");
        }
        catch (ArgumentException ex)
        {
            HandleException(ex);
            throw;
        }
    }

    public Kids(string name, int age, BodyType bodyType) : this(name, age)
    {
        this.bodyType = bodyType;
    }

    public override void DisplayInfo()
    {
        try
        {
            SurvivalOfDomesticKids.ApplyTheme(ConsoleColor.White, ConsoleColor.DarkGreen);
            int w = Math.Min(Console.WindowWidth, 80);
            string border = new string('-', w);
            Console.WriteLine(border);
            string title = "CHARACTER SUMMARY";
            int pad = Math.Max(0, (w - title.Length) / 2);
            Console.WriteLine(new string(' ', pad) + title);
            Console.WriteLine(border);
            Console.WriteLine($"Id: {this.Id}    Name: {Name}    Age: {Age}");
            Console.WriteLine($"Body: {BodyType}    Weight: {WeightAdj}    Height: {HeightAdj}");
            Console.WriteLine();
            Console.WriteLine($"FOV: {FOV}    Gender: {Gender}    Traits: {Traits}");
            Console.WriteLine();
            Console.WriteLine("Appearance / Equipment:");
            Console.WriteLine($"Hair: {HairColor}   Shirt: {Shirt}   Pants: {Pants}");
            Console.WriteLine($"Armor: {ArmorType} ({ArmorWeight})   Helmet: {Helmet}   Mask: {MaskType}");
            Console.WriteLine($"Weapon: {WeaponType}   Parachute: {Parachute}");
            Console.WriteLine($"Backpack: {Backpack}   Gloves: {Gloves}   Goggles: {Goggles}");
            Console.WriteLine($"Trinkets: {Trinkets}   Pets: {Pets}");
            Console.WriteLine($"Color-Blind Vision: {(this.ColorBlindVision ? "Yes" : "No")} ");
            Console.WriteLine(border);
            SurvivalOfDomesticKids.ResetTheme();
        }
        catch (Exception ex)
        {
            HandleException(ex);
        }

    }

    public void DisplayInfo(bool showHeader)
    {
        if (showHeader)
        {
            this.DisplayInfo();
        }
        else
        {
            Console.WriteLine($"{Name}, {Age} - {BodyType} | Weapon: {WeaponType} | Armor: {ArmorType}");
        }
    }

    public override void Initialize()
    {
        base.Initialize();
        OnGameEvent?.Invoke("Kid character initialization started");
    }

    public void LoadGame()
    {
        LoadGame(true);
    }

    public void LoadGame(bool showMessage)
    {
        try
        {
            if (showMessage)
            {
                Console.WriteLine("Loading character data...");
            }

            if (string.IsNullOrEmpty(this.Name))
            {
                throw new InvalidOperationException("No character data to load");
            }

            DisplayInfo();
        }
        catch (InvalidOperationException ex)
        {
            HandleException(ex);
            throw;
        }
        finally
        {
            Console.WriteLine("Load operation completed");
            Console.WriteLine("Press any key to return to the menu...");
        }
    }

    public void NewGame()
    {
        bool creationSuccessful = false;

        try
        {
            Initialize();
            SetBasicInfo();
            SetAppearance();
            SetEquipment();

            creationSuccessful = true;
            try
            {
                SaveCharacter();
                if (this.Id != 0)
                {
                    Console.WriteLine($"Character saved with Id: {this.Id}");
                }
                else
                {
                    Console.WriteLine("Character saved but no Id was assigned (DB may be unavailable).");
                }
            }
            catch
            {
                Console.WriteLine("Character creation completed locally but failed to persist to database.");
            }
            CharacterCreated?.Invoke(this, Name);

            Console.Clear();
            Console.WriteLine("Kid Created Successfully!");
            Console.WriteLine("Press any key to continue to character summary...");
            Console.ReadKey(true);
            Console.Clear();

            LoadGame(false);
            Console.ReadKey(true);
            Console.Clear();

        }
        catch (Exception ex)
        {
            creationSuccessful = false;
            HandleException(ex);
            Console.WriteLine("Character creation failed. Please try again.");
            Thread.Sleep(DISPLAY_DELAY);
        }
        finally
        {
            OnGameEvent?.Invoke($"Character creation {(creationSuccessful ? "succeeded" : "failed")}");
        }
    }

    private void SetBasicInfo()
    {
        bool nameSet = false;
        bool ageSet = false;

        while (!nameSet)
        {
            try
            {
                Console.WriteLine("--- New Kid's Info ---");
                Console.Write("Enter the Kid's Name: ");
                string inputName = Console.ReadLine() ?? string.Empty;
                this.Name = inputName;
                nameSet = true;
                Console.Clear();
            }
            catch (ArgumentException ex)
            {
                HandleException(ex);

            }
        }

        while (!ageSet)
        {
            try
            {
                Console.WriteLine("--- New Kid's Info ---");
                Console.Write("Enter the Kid's Age: ");
                string ageInput = Console.ReadLine() ?? string.Empty;

                if (int.TryParse(ageInput, out int age))
                {
                    this.Age = age;
                    ageSet = true;
                }
                else
                {
                    throw new FormatException("Invalid age format");
                }
            }
            catch (ArgumentException ex)
            {
                HandleException(ex);
            }
            catch (FormatException ex)
            {
                HandleException(ex);
            }
        }

        // Prompt for Color Blind Vision (Y/N)
        while (true)
        {
            Console.WriteLine("--- New Kid's Info ---");
            Console.Write("Turn on color-blind vision? (Y/N): ");
            var cbInput = Console.ReadLine() ?? string.Empty;
            cbInput = cbInput.Trim();
            if (cbInput.Equals("Y", StringComparison.OrdinalIgnoreCase))
            {
                Console.Clear();
                Console.WriteLine("Color-Blind Vision Activated to the user!");
                Thread.Sleep(670);
                Console.Clear();
                this.ColorBlindVision = true;
                break;
            }
            if (cbInput.Equals("N", StringComparison.OrdinalIgnoreCase))
            {
                this.ColorBlindVision = false;
                break;
            }

            Console.Clear();
            Console.WriteLine("Invalid input. Please enter 'Y' or 'N'.");
            Thread.Sleep(DISPLAY_DELAY);
            Console.Clear();
        }

        Console.Clear();
    }

    static void daddychill()
    {
        Console.Clear();
        try
        {
            SurvivalOfDomesticKids.SlowWriteLine("Loading...", 80);
            Thread.Sleep(400);
            Console.ReadKey(true);
        }
        catch
        {
            Console.WriteLine("Loading....");
            Thread.Sleep(1500);
            Console.ReadKey(true);

        }
        finally
        {
            Console.Clear();
        }
    }
    private void SetAppearance()
    {
        BodyType = ChooseStruct<BodyType>("Body Type");
        WeightAdj = ChooseStruct<WeightClass>("Weight Adjustment");
        HeightAdj = ChooseStruct<HeightClass>("Height Adjustment");

        FOV = Choose("Camera FOV", "1st Person", "2nd Person", "3rd Person");
        Gender = Choose("Gender", "Male", "Female", "Gay", "Lesbian", "Femboy", "Tomboy", "Bisexual", "Futanari", "Asexual");
        Traits = Choose("Character Traits", "The Cutie Patootie", "The Naughty", "The Kind", "The Introvert", "The Silent One", "The Black One", "The White One", "The Crippled One");

        HairColor = Choose("Hair Color", "Black", "Brown", "Blonde", "Red", "Grey");
    }

    private void SetEquipment()
    {
        Shirt = Choose("Shirt", "T-Shirt", "Jacket", "Long Sleeve", "Combat Shirt");
        Pants = Choose("Pants", "Jeans", "Cargo Pants", "Shorts", "Combat Trousers");
        Markings = Choose("Markings", "None", "Tattoo", "Scar", "Face Paint");
        Cosmetics = Choose("Cosmetics", "None", "War Paint", "Eye Black", "Camouflage Face");
        Helmet = Choose("Helmet Type", "None", "Cap", "Ballistic Helmet", "Military Helmet");
        ArmorType = Choose("Armor Type", "Flak Vest", "Light Plate", "Medium Vest", "Full Vest Armor");
        ShoeType = Choose("Shoe Type", "Sneakers", "Boots", "Combat Boots");
        MaskType = Choose("Mask Type", "None", "Balaclava", "Gas Mask", "Half Mask");
        ArmorWeight = ChooseStruct<ArmorClass>("Armor Weight Class");
        Backpack = Choose("Backpack", "Small Pack", "Medium Pack", "Large Tactical Pack");
        Gloves = Choose("Gloves", "None", "Fingerless Gloves", "Tactical Gloves");
        Goggles = Choose("Goggles", "None", "Sunglasses", "Tactical Goggles");
        WeaponType = Choose("Weapon Type", "Melee", "Pistol", "Rifle", "Shotgun", "SMG", "Sniper Rifle");
        Parachute = Choose("Parachute Cosmetics", "Default", "Camo Chute", "Digital Camo", "Red Stripes");
        Trinkets = Choose("Trinket Types", "Dog Tags", "Good Luck Charm", "Keychain", "Mini Totem");
        Pets = Choose("Pet to Bring", "None", "Dog", "Cat", "Hawk", "Monkey");
    }

    private T ChooseStruct<T>(string title) where T : struct
    {
        Console.WriteLine("--- New Kid's Info ---");
        try
        {
            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Static);
            string[] options = props.Select(p => p.GetValue(null).ToString()).ToArray();
            int choice = ChooseOption(title, options);
            return (T)props[choice].GetValue(null);
        }
        catch (Exception ex)
        {
            HandleException(ex);
            return default(T);
        }
    }

    private string Choose(string title, params string[] options)
    {
        Console.WriteLine("--- New Kid's Info ---");

        try
        {
            int choice;
            choice = ChooseOption(title, options);
            return options[choice];

        }
        catch (Exception ex)
        {
            HandleException(ex);
            return options[0];
        }
    }


    private int ChooseOption(string title, string[] options)
    {
        while (true)
        {

            Console.WriteLine($"Choose {title}:");
            for (int i = 0; i < options.Length; i++)
            {
                Console.WriteLine($"[{i + 1}] {options[i]}");
            }
            Console.Write("Enter choice: ");
            if (int.TryParse(Console.ReadLine(), out int selected) && selected >= 1 && selected <= options.Length)
            {
                Console.Clear();
                return selected - 1;
            }

            Console.Clear();
            Console.WriteLine("Error occurred: Invalid Choice");
            Thread.Sleep(DISPLAY_DELAY);
            Console.Clear();
            Console.WriteLine("--- New Kid's Info ---");

        }
    }

    private void HandleException(Exception ex)
    {
        OnGameEvent?.Invoke($"Error occurred: {ex.Message}");
        Thread.Sleep(DISPLAY_DELAY);
        Console.Clear();
    }

    public void SaveCharacter()
    {
        try
        {
            if (ValidateCharacter())
            {
                try
                {
                    using var db = new GameDbContext();
                    var entity = new CharacterEntity
                    {
                        Id = this.Id,
                        Name = this.Name,
                        Age = this.Age,
                        BodyType = this.BodyType.ToString(),
                        WeightAdj = this.WeightAdj.ToString(),
                        HeightAdj = this.HeightAdj.ToString(),
                        FOV = this.FOV,
                        Gender = this.Gender,
                        Traits = this.Traits,
                        HairColor = this.HairColor,
                        Shirt = this.Shirt,
                        Pants = this.Pants,
                        Markings = this.Markings,
                        Cosmetics = this.Cosmetics,
                        Helmet = this.Helmet,
                        ArmorType = this.ArmorType,
                        ShoeType = this.ShoeType,
                        MaskType = this.MaskType,
                        ArmorWeight = this.ArmorWeight.ToString(),
                        Backpack = this.Backpack,
                        Gloves = this.Gloves,
                        Goggles = this.Goggles,
                        WeaponType = this.WeaponType,
                        Parachute = this.Parachute,
                        Trinkets = this.Trinkets,
                        Pets = this.Pets,
                        ColorBlindVision = this.ColorBlindVision,
                        CreatedAt = DateTime.UtcNow
                    };
                    // record special ability name and flag
                    if (this is SpecialKid sk)
                    {
                        entity.SpecialAbility = sk.SpecialAbility;
                    }
                    else
                    {
                        entity.SpecialAbility = null;
                    }

                    bool savedToDb = false;

                    if (this.Id == 0)
                    {
                        var newId = db.InsertCharacter(entity);
                        if (newId > 0)
                        {
                            this.Id = newId;
                            savedToDb = true;
                        }
                    }
                    else
                    {
                        savedToDb = db.UpdateCharacter(entity);
                    }

                    if (savedToDb)
                    {
                        OnGameEvent?.Invoke($"Character {this.Name} saved to database (Id={this.Id})");
                        Console.WriteLine($"Character saved to database with Id: {this.Id}");
                    }
                    else
                    {
                        OnGameEvent?.Invoke($"Character {this.Name} save returned no db confirmation");
                        Console.WriteLine($"Character saved but database did not return confirmation. Id: {this.Id}");
                    }
                }
                catch (Exception ex)
                {
                    OnGameEvent?.Invoke($"DB save failed: {ex.Message}");
                    Console.WriteLine($"Character {this.Name} could not be saved to database: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            HandleException(ex);
            throw;
        }
    }

    public void LoadCharacterData()
    {
        try
        {
            using var db = new GameDbContext();
            var all = db.GetAllCharacters();
            var latest = all.OrderByDescending(c => c.Id).FirstOrDefault();
            if (latest == null)
            {
                throw new InvalidOperationException("No character found in database");
            }

            this.Id = latest.Id;
            this.Name = latest.Name;
            this.Age = latest.Age;
            try { this.BodyType = BodyType.FromString(latest.BodyType ?? "Average"); } catch { }
            try { this.WeightAdj = WeightClass.FromString(latest.WeightAdj ?? "Normal"); } catch { }
            try { this.HeightAdj = HeightClass.FromString(latest.HeightAdj ?? "Average"); } catch { }
            this.FOV = latest.FOV ?? string.Empty;
            this.Gender = latest.Gender ?? string.Empty;
            this.Traits = latest.Traits ?? string.Empty;
            this.HairColor = latest.HairColor ?? string.Empty;
            this.Shirt = latest.Shirt ?? string.Empty;
            this.Pants = latest.Pants ?? string.Empty;
            this.Markings = latest.Markings ?? string.Empty;
            this.Cosmetics = latest.Cosmetics ?? string.Empty;
            this.Helmet = latest.Helmet ?? string.Empty;
            this.ArmorType = latest.ArmorType ?? string.Empty;
            this.ShoeType = latest.ShoeType ?? string.Empty;
            this.MaskType = latest.MaskType ?? string.Empty;
            try { this.ArmorWeight = ArmorClass.FromString(latest.ArmorWeight ?? "Medium"); } catch { }
            this.Backpack = latest.Backpack ?? string.Empty;
            this.Gloves = latest.Gloves ?? string.Empty;
            this.Goggles = latest.Goggles ?? string.Empty;
            this.WeaponType = latest.WeaponType ?? string.Empty;
            this.Parachute = latest.Parachute ?? string.Empty;
            this.Trinkets = latest.Trinkets ?? string.Empty;
            this.Pets = latest.Pets ?? string.Empty;
            this.ColorBlindVision = latest.ColorBlindVision ?? false;

            OnGameEvent?.Invoke($"Character loaded from DB: {this.Name}");
        }
        catch (Exception ex)
        {
            HandleException(ex);
            OnGameEvent?.Invoke($"Character load failed: {ex.Message}");
            throw;
        }
    }

    public void EditInteractive()
    {
        SetBasicInfo();
        SetAppearance();
        SetEquipment();
    }

    public void LoadCharacterDataById(int id)
    {
        try
        {
            using var db = new GameDbContext();
            var latest = db.GetCharacterById(id);
            if (latest == null)
                throw new InvalidOperationException("Character not found");

            this.Id = latest.Id;
            this.Name = latest.Name;
            this.Age = latest.Age;
            try { this.BodyType = BodyType.FromString(latest.BodyType ?? "Average"); } catch { }
            try { this.WeightAdj = WeightClass.FromString(latest.WeightAdj ?? "Normal"); } catch { }
            try { this.HeightAdj = HeightClass.FromString(latest.HeightAdj ?? "Average"); } catch { }
            this.FOV = latest.FOV ?? string.Empty;
            this.Gender = latest.Gender ?? string.Empty;
            this.Traits = latest.Traits ?? string.Empty;
            this.HairColor = latest.HairColor ?? string.Empty;
            this.Shirt = latest.Shirt ?? string.Empty;
            this.Pants = latest.Pants ?? string.Empty;
            this.Markings = latest.Markings ?? string.Empty;
            this.Cosmetics = latest.Cosmetics ?? string.Empty;
            this.Helmet = latest.Helmet ?? string.Empty;
            this.ArmorType = latest.ArmorType ?? string.Empty;
            this.ShoeType = latest.ShoeType ?? string.Empty;
            this.MaskType = latest.MaskType ?? string.Empty;
            try { this.ArmorWeight = ArmorClass.FromString(latest.ArmorWeight ?? "Medium"); } catch { }
            this.Backpack = latest.Backpack ?? string.Empty;
            this.Gloves = latest.Gloves ?? string.Empty;
            this.Goggles = latest.Goggles ?? string.Empty;
            this.WeaponType = latest.WeaponType ?? string.Empty;
            this.Parachute = latest.Parachute ?? string.Empty;
            this.Trinkets = latest.Trinkets ?? string.Empty;
            this.Pets = latest.Pets ?? string.Empty;
            this.ColorBlindVision = latest.ColorBlindVision ?? false;

            OnGameEvent?.Invoke($"Character loaded from DB: {this.Name}");
        }
        catch (Exception ex)
        {
            HandleException(ex);
            OnGameEvent?.Invoke($"Character load failed: {ex.Message}");
            throw;
        }
    }

    public bool ValidateCharacter()
    {
        return !string.IsNullOrEmpty(this.Name) &&
               this.Age >= MIN_AGE &&
               this.Age <= MAX_AGE;
    }
}

public class SpecialKid : Kids
{
    public string SpecialAbility { get; set; }

    public SpecialKid(string name, int age, string specialAbility) : base(name, age)
    {
        this.SpecialAbility = specialAbility;
    }

    public SpecialKid(Kids source, string specialAbility) : base(source.Name, source.Age)
    {
        this.SpecialAbility = specialAbility;
        try
        {
            var kidType = typeof(Kids);
            var kidFields = kidType.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            foreach (var f in kidFields)
            {
                var val = f.GetValue(source);
                f.SetValue(this, val);
            }

            var charType = typeof(Character);
            var charFields = charType.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            foreach (var f in charFields)
            {
                var val = f.GetValue(source);
                f.SetValue(this, val);
            }
        }
        catch
        {
        }
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Special Ability: {SpecialAbility}");
        Console.WriteLine($"Ability Details: {GetAbilityDescription()}");
        Console.WriteLine("------------------------");
    }

    private string GetAbilityDescription()
    {
        return SpecialAbility switch
        {
            "The Lurker" => "Fast and camouflaged. Lurks unsuspected enemies and kills them without fail. If you are spotted you are in grave danger.",
            "The Tanky" => "Buffed and slowed kid with the highest HP and the slowest speed. You are the juggernaut.",
            "The Speedster" => "Exchange armor and HP for the fastest speed. Greater attack and firing speed but low accuracy.",
            "The Gunslinger" => "Expert gunman with perfect accuracy. Compensated HP and armor; the sniper of the game.",
            "The Warrior" => "Restricted to melee weapons only. HP buffed by 60% and attack speed increased by 90%.",
            "The MasterBaiter" => "Able to attract other kids to enable to eliminate them *wink *wink",
            "The Child Predator" => "Have X-ray vision higher attack for your defense, you are invisible temporarily until you attack you must only hunt one kid at a time for honor.",
            "The Queen" => "Able to go ovipositor to lay eggs, your eggs will hatch parasites and will hug hosts! once they burst in the host, however you cannot move choose your hive wisely.",
            "Heavenly Restriction" => "+25% Speed, +25% Strength, +25% Defense. An unyielding commitment to uphold the prestige of the heavens. You are the penultimate being among kids.",
            _ => "No special ability details available."
        };
    }
}

public class SurvivalOfDomesticKids
{
    private static Kids currentKid = new Kids();
    private const int STORY_DELAY = 2000;

    private static readonly ConsoleColor DefaultFg = Console.ForegroundColor;
    private static readonly ConsoleColor DefaultBg = Console.BackgroundColor;

    public static void ApplyTheme(ConsoleColor fg, ConsoleColor bg)
    {
        Console.ForegroundColor = fg;
        Console.BackgroundColor = bg;
        Console.Clear();
    }

    public static void ResetTheme()
    {
        Console.ForegroundColor = DefaultFg;
        Console.BackgroundColor = DefaultBg;
    }

    static SurvivalOfDomesticKids()
    {
        Kids.OnGameEvent += HandleGameEvent;
        currentKid.CharacterCreated += HandleCharacterCreated;
    }

    private static void HandleGameEvent(string message)
    {
        Console.WriteLine($"[GAME EVENT] {message}");
    }

    private static void HandleCharacterCreated(object sender, string characterName)
    {
        Console.WriteLine($"[SYSTEM] New character '{characterName}' created successfully!");
    }

    public static void Main(string[] args)
    {
        try
        {
            RunGame();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fatal error: {ex.Message}");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }

    private static void RunGame()
    {
        bool running = true;
        while (running)
        {
            try
            {
                DisplayMainMenu();
                string choice = Console.ReadLine() ?? string.Empty;
                // restore original colors after user input so menu stays visible while typing
                ResetTheme();
                running = ProcessMainMenu(choice, running);
            }
            catch (Exception ex)
            {
                Console.Clear();
                Console.WriteLine($"Menu error: {ex.Message}");
                Thread.Sleep(1000);
                Console.Clear();
            }
        }
    }

    private static void DisplayMainMenu()
    {
        ApplyTheme(ConsoleColor.White, ConsoleColor.DarkBlue);
        int w = Math.Min(Console.WindowWidth, 80);
        string border = new string('=', w);
        Console.WriteLine(border);
        int pad = Math.Max(0, (w - "SURVIVAL OF THE DOMESTIC KIDS".Length) / 2);
        Console.WriteLine(new string(' ', pad) + "SURVIVAL OF THE DOMESTIC KIDS");
        Console.WriteLine(border + "\n");
        Console.WriteLine("  [1] Manage saved Kids (Load / Edit / Delete)");
        Console.WriteLine("  [2] Create a new Kid (New Game)");
        Console.WriteLine("  [3] Campaign Mode");
        Console.WriteLine("  [4] Credits");
        Console.WriteLine("  [5] Exit");
        Console.Write("\n  Choose an option: ");
    }

    private static bool ProcessMainMenu(string choice, bool running)
    {
        switch (choice)
        {
            case "1":
                HandleLoadGame();
                break;
            case "2":
                HandleNewGame();
                break;
            case "3":
                HandleCampaignMode();
                break;
            case "4":
                HandleCredits();
                break;
            case "5":
                running = HandleExit();
                break;
            default:
                HandleInvalidChoice();
                break;
        }
        return running;
    }

    private static bool AskYesNo(string prompt)
    {
        while (true)
        {
            Console.Write(prompt + " (Y/N): ");
            var input = Console.ReadLine() ?? string.Empty;
            input = input.Trim();
            if (input.Equals("Y", StringComparison.OrdinalIgnoreCase))
            {
                Console.Clear();
                return true;
            }
            if (input.Equals("N", StringComparison.OrdinalIgnoreCase))
            {
                Console.Clear();
                return false;
            }

            Console.Clear();
            Console.WriteLine("Invalid input. Please enter 'Y' or 'N'.");
            Thread.Sleep(700);
            Console.Clear();
        }
    }

    private static void HandleLoadGame()
    {
        Console.Clear();
        try
        {
            using var db = new GameDbContext();
            var list = db.GetAllCharacters();
            if (list == null || list.Count == 0)
            {
                Console.WriteLine("No saved characters.");
                Console.WriteLine("Press any key to return to the menu...");
                Console.ReadKey(true);
                Console.Clear();
                return;
            }

            Console.WriteLine("--- Saved Characters ---");
            foreach (var c in list)
            {
                Console.WriteLine($"Id:{c.Id} Name:{c.Name} Age:{c.Age} Ability:{c.SpecialAbility}");
            }

            Console.WriteLine();
            int id;
            while (true)
            {
                Console.Write("Enter Id to load or 'C' to cancel: ");
                string? input = Console.ReadLine();
                if (input == null)
                {
                    Console.Clear();
                    Console.WriteLine("Invalid input. Please enter a numeric Id or 'C' to cancel.");
                    Thread.Sleep(700);
                    Console.Clear();
                    continue;
                }

                if (input.Length > 0 && input.Trim().Length == 0)
                {
                    Console.Clear();
                    Console.WriteLine("This won't do. Returning to options...");
                    Thread.Sleep(900);
                    Console.Clear();
                    return;
                }

                var trimmed = input.Trim();
                if (trimmed.Equals("C", StringComparison.OrdinalIgnoreCase))
                {
                    Console.Clear();
                    return;
                }
                if (!int.TryParse(trimmed, out id))
                {
                    Console.Clear();
                    Console.WriteLine("Invalid id. Please enter a numeric Id or 'C' to cancel.");
                    Thread.Sleep(900);
                    Console.Clear();
                    Console.WriteLine("--- Saved Characters ---");
                    foreach (var c in list)
                    {
                        Console.WriteLine($"Id:{c.Id} Name:{c.Name} Age:{c.Age} Ability:{c.SpecialAbility}");
                    }
                    continue;
                }
                break;
            }

            var entity = db.GetCharacterById(id);
            if (entity == null)
            {
                Console.WriteLine($"No character found with Id {id}. Press any key to return.");
                Console.ReadKey(true);
                Console.Clear();
                return;
            }

            currentKid.LoadCharacterDataById(id);

            bool managing = true;
            while (managing)
            {
                Console.Clear();
                Console.WriteLine($"Loaded: {currentKid.Name} (Id: {currentKid.Id})");
                Console.WriteLine("[1] View summary");
                Console.WriteLine("[2] Edit character");
                Console.WriteLine("[3] Delete character");
                Console.WriteLine("[4] Back to main menu");
                Console.Write("Choose an option: ");
                var opt = Console.ReadLine() ?? string.Empty;
                switch (opt.Trim())
                {
                    case "1":
                        Console.Clear();
                        currentKid.DisplayInfo();
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey(true);
                        break;
                    case "2":
                        Console.Clear();
                        Console.WriteLine("Editing character. Follow prompts...");
                        currentKid.EditInteractive();
                        try
                        {
                            currentKid.SaveCharacter();
                            Console.WriteLine("Character updated and saved.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Save failed: {ex.Message}");
                        }
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey(true);
                        break;
                    case "3":
                        bool quitloop = true;
                        while (quitloop)
                        {
                            Console.Clear();
                            bool confirm = AskYesNo($"Are you sure you want to delete '{currentKid.Name}' (Id {currentKid.Id})?");
                            if (confirm)
                            {
                                bool ok = db.DeleteCharacter(currentKid.Id);
                                Console.WriteLine(ok ? "Character deleted." : "Delete failed or character not found.");
                                if (ok)
                                {
                                    currentKid = new Kids();
                                    currentKid.CharacterCreated += HandleCharacterCreated;
                                    managing = false;
                                }
                                quitloop = false;
                            }
                            else
                            {
                                Console.WriteLine("Delete cancelled.");
                                Console.WriteLine("Press any key to continue...");
                                Console.ReadKey(true);
                                quitloop = false;
                            }
                        }
                        break;

                    case "4":
                        managing = false;
                        break;

                    default:
                        managing = true;
                        break;
                }
            }
            Console.Clear();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);
            Thread.Sleep(670);
            Console.Clear();
        }
    }

    private static void HandleNewGame()
    {
        Console.Clear();
        var newKid = new Kids();
        newKid.CharacterCreated += HandleCharacterCreated;
        newKid.NewGame();

        bool wantsSpecial = AskYesNo("Do you want to assign a Special Ability to this kid now?");
        if (wantsSpecial)
        {
            Console.Clear();
            Console.WriteLine("--- Special Kid Creation ---");
            Console.WriteLine("Select an ability for the Special Kid:");
            string[] abilities = new string[]
            {
                     "The Lurker",
                     "The Tanky",
                     "The Speedster",
                     "The Gunslinger",
                     "The Warrior",
                     "The MasterBaiter",
                     "The Child Predator",
                     "The Queen"
            };
            string[] descriptions = new string[]
            {
                     "Fast and camouflaged. Lurks unsuspected enemies and kills them without fail. If you are spotted you are in grave danger.",
                     "Buffed and slowed kid with the highest HP and the slowest speed. You are the juggernaut.",
                     "Exchange armor and HP for the fastest speed. Greater attack and firing speed but low accuracy.",
                     "Expert gunman with perfect accuracy. Compensated HP and armor; the sniper of the game.",
                     "Restricted to melee weapons only. HP buffed by 60% and attack speed increased by 90%.",
                     "Able to distract and bait other kids; increases chances to isolate targets.",
                     "Has enhanced perception; temporarily reveals nearby opponents and deals bonus damage when initiating attacks.",
                     "Unique command ability to spawn temporary allies; high risk/high reward playstyle."
            };

            for (int i = 0; i < abilities.Length; i++)
            {
                Console.WriteLine($"[{i + 1}] {abilities[i]} - {descriptions[i]}");
            }

            int choice = 0;
            bool canceledApplyHeavenly = false;
            while (true)
            {
                Console.Write($"Enter ability choice (1-{abilities.Length}) or C to cancel: ");
                string? input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.Clear();
                    Console.WriteLine("Invalid input. Please enter a number between 1 and " + abilities.Length + ".");
                    Thread.Sleep(1000);
                    Console.Clear();
                    Console.WriteLine("--- Special Kid Creation ---");
                    Console.WriteLine("Select an ability for the Special Kid:");
                    for (int i = 0; i < abilities.Length; i++)
                    {
                        Console.WriteLine($"[{i + 1}] {abilities[i]} - {descriptions[i]}");
                    }
                    continue;
                }
                input = input.Trim();
                if (input.Equals("C", StringComparison.OrdinalIgnoreCase))
                {
                    Console.Clear();
                    var heavenly = new SpecialKid(newKid, "Heavenly Restriction");
                    currentKid = heavenly;
                    currentKid.CharacterCreated += HandleCharacterCreated;
                    try { currentKid.SaveCharacter(); } catch { }
                    Console.WriteLine("Heavenly Restriction applied: +25% Speed, +25% Strength.");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey(true);
                    Console.Clear();
                    canceledApplyHeavenly = true;
                    break;
                }
                if (int.TryParse(input, out int parsed) && parsed >= 1 && parsed <= abilities.Length)
                {
                    choice = parsed;
                    break;
                }

                Console.Clear();
                Console.WriteLine("Invalid input. Please enter a number between 1 and " + abilities.Length + ".");
                Thread.Sleep(1000);
                Console.Clear();
                Console.WriteLine("--- Special Kid Creation ---");
                Console.WriteLine("Select an ability for the Special Kid:");
                for (int i = 0; i < abilities.Length; i++)
                {
                    Console.WriteLine($"[{i + 1}] {abilities[i]} - {descriptions[i]}");
                }
            }

            if (canceledApplyHeavenly)
            {
                return;
            }

            if (choice != 0)
            {
                var selectedAbility = abilities[choice - 1];
                var specialKid = new SpecialKid(newKid, selectedAbility);
                currentKid = specialKid;
                currentKid.CharacterCreated += HandleCharacterCreated;
                try
                {
                    currentKid.SaveCharacter();
                }
                catch { }

                Console.WriteLine($"Ability '{selectedAbility}' applied to the new character.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey(true);
                Console.Clear();
            }
            else
            {
                currentKid = newKid;
            }
        }
        else
        {
            Console.Clear();
            var heavenlyDecline = new SpecialKid(newKid, "Heavenly Restriction");
            currentKid = heavenlyDecline;
            currentKid.CharacterCreated += HandleCharacterCreated;
            try { currentKid.SaveCharacter(); } catch { }
            Console.WriteLine("Heavenly Restriction applied (declined selection): +25% Speed, +25% Strength, +25% Defense.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }


    private static void HandleCampaignMode()
    {
        Console.Clear();
        CampaignMode();
    }

    private static void HandleCredits()
    {
        Console.Clear();
        Credits();
    }

    private static bool HandleExit()
    {
        Console.Clear();
        Console.WriteLine("Exiting program...");
        return false;
    }

    private static void HandleInvalidChoice()
    {
        Console.Clear();
        Console.WriteLine("Invalid choice, try again.");
        Thread.Sleep(670);
        Console.Clear();
    }

    public static void CampaignMode()
    {
        string[] text = {
            "=== CAMPAIGN MODE ===\nTHE STORY OF SURVIVAL OF THE DOMESTIC KIDS",
            "Year 2045.",
            "You wake up to the sound of metal shutters slamming open above you. A spotlight burns your eyes. A voice echoes through hidden speakers — cold, rehearsed, bored.",
            "Welcome, Candidate. Your Selection begins… now.",
            "You step outside onto cracked pavement. Around you, rows of identical houses stretch in every direction. The suburban zone feels empty, but you know it isn't. Dozens of kids, just like you, were dropped here in the night. All of you unwanted. All of you fighting for the same prize",
            "Adoption. A real home. A future.",
            "The rules play again in your head, the way they drilled them into you during intake:",
            "Your journey begins at home. Gather supplies, make choices, and survive the downfall of technology.",
            "Not enough to survive. But enough to start.",
            "THE WINNER TAKES IT ALL.\nTHE LOSER MUST FALL.",
            "No teams.\nNo mercy.\nNo second chances.",
            "Your journey begins at home. Gather supplies, make choices, and survive the downfall of technology.",
            "Your heart pounds. The air is too quiet. Somewhere, a window breaks. Somewhere else, someone screams. The Selection has begun.",
            "You breathe in.\nYou're not the strongest.\nYou're not the fastest.\nBut you're determined.",
            "And that might be enough.\n\nYour journey starts now — in this abandoned suburban maze where every kid is desperate, every choice matters, and only one will walk out alive.",
            "Survive the Grounds.\nWin the Selection.\nOr disappear like the rest.",
            "Best of luck."
        };

        ClearInputBuffer();
        Console.WriteLine("Press 'S' to skip the story or any other key to start...");
        var k = Console.ReadKey(true);
        if (k.Key == ConsoleKey.S)
        {
            Console.Clear();
            Console.WriteLine("Story skipped.");
            Thread.Sleep(600);
            Console.Clear();
            return;
        }

        for (int x = 0; x < text.Length; x++)
        {
            SlowWriteLine(text[x]);
            Thread.Sleep(STORY_DELAY);
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.S)
                {
                    Console.Clear();
                    Console.WriteLine("Story skipped.");
                    Thread.Sleep(600);
                    Console.Clear();
                    return;
                }
            }
        }

        ClearInputBuffer();
        WaitForUserInput();
    }

    private static void WaitForUserInput()
    {
        ClearInputBuffer();
        Console.WriteLine("\n═══════════════════════════════════════");
        SlowWriteLine("Story complete. Press any key to continue...");
        while (!Console.KeyAvailable)
            Thread.Sleep(50);
        Console.ReadKey(true);
        Console.Clear();
    }

    private static void ClearInputBuffer()
    {
        while (Console.KeyAvailable)
            Console.ReadKey(true);
    }

    public static void SlowWriteLine(string text, int charDelay = 25)
    {
        if (string.IsNullOrEmpty(text))
        {
            Console.WriteLine();
            return;
        }
        foreach (char c in text)
        {
            Console.Write(c);
            Thread.Sleep(charDelay);
        }
        Console.WriteLine();
    }

    public static void Credits()
    {
        ClearInputBuffer();
        ApplyTheme(ConsoleColor.Yellow, ConsoleColor.DarkMagenta);
        Console.Clear();
        int maxWidth = Math.Min(Console.WindowWidth, 80);
        string border = new string('=', maxWidth);
        void WriteCentered(string s)
        {
            if (s == null) s = string.Empty;
            int pad = Math.Max(0, (maxWidth - s.Length) / 2);
            Console.WriteLine(new string(' ', pad) + s);
        }
        Console.WriteLine(border);
        WriteCentered("GAME CREDITS");
        Console.WriteLine(border + "\n");
        WriteCentered("Production Team");
        Console.WriteLine();
        WriteCentered("Game Directors: AJ Penaflor, Mark Jetro Munoz");
        WriteCentered("Lead Programmers: AJ Penaflor, Mark Jetro Munoz");
        WriteCentered("Story Writer: AJ Penaflor");
        Console.WriteLine();
        WriteCentered("Special Thanks");
        Console.WriteLine();
        WriteCentered("Joyce Ann — for motivation and support");
        WriteCentered("Kaezy — for encouragement and inspiration");
        Console.WriteLine();
        WriteCentered("Database & Tools");
        Console.WriteLine();
        WriteCentered("SQLite / MySQL (optional) for local saves");
        Console.WriteLine();
        Console.WriteLine(border);
        Console.WriteLine();
        SlowWriteLine("Thank you for playing.");
        SlowWriteLine("We appreciate feedback and bug reports.");
        Console.WriteLine();
        ClearInputBuffer();
        SlowWriteLine("Press any key to return to the menu...");
        while (!Console.KeyAvailable)
            Thread.Sleep(50);
        Console.ReadKey(true);
        ResetTheme();
        Console.Clear();
    }
}
