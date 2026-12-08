using System.Collections.ObjectModel;
using System.Text.Json;

namespace PixelStore;

internal sealed class WikiStore
{
    internal static readonly string[] Categories = ["Weapons", "Armor", "Potions"];
    internal static WikiStore Current { get; } = new(FileSystem.AppDataDirectory);

    private readonly Dictionary<string, ObservableCollection<WikiItem>> categories =
        Categories.ToDictionary(name => name, _ => new ObservableCollection<WikiItem>());
    private readonly string path;
    internal string? LoadError { get; }

    internal WikiStore(string directory)
    {
        path = Path.Combine(directory, "wiki-items.json");
        try
        {
            var items = File.Exists(path) ? Read(path) : StarterItems();
            if (!File.Exists(path) && File.Exists(Path.Combine(directory, "weapons.json")))
            {
                items.RemoveAll(item => item.Category == "Weapons");
                items.AddRange(Read(Path.Combine(directory, "weapons.json")));
            }

            // Older saves contain Oak and Lava without their sprite filenames.
            var unillustratedAxes = items.Where(item => item is not null &&
                item.Category == "Weapons" && string.IsNullOrEmpty(item.Image) &&
                item.Name is "Oak Axe" or "Lava Axe").ToList();

            if (unillustratedAxes.Count > 0 &&
                !items.Any(item => item?.Category == "Weapons" && item.Name == "Ice Axe"))
                items.Add(CreateIceAxe());

            foreach (var axe in unillustratedAxes)
                axe.Image = axe.Name == "Oak Axe" ? "oak_axe.png" : "lava_axe.png";

            foreach (var item in items)
            {
                if (item is not null && item.Category is not null &&
                    categories.TryGetValue(item.Category, out var list))
                    list.Add(item);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            LoadError = "The saved wiki could not be read. Changes are disabled to protect the saved file.";
        }
    }

    internal ObservableCollection<WikiItem> ItemsFor(string category) => categories[category];

    internal void Add(WikiItem item)
    {
        Save(categories.Values.SelectMany(list => list).Append(item));
        ItemsFor(item.Category).Add(item);
    }

    internal void Delete(WikiItem item)
    {
        Save(categories.Values.SelectMany(list => list).Where(entry => entry != item));
        ItemsFor(item.Category).Remove(item);
    }

    private void Save(IEnumerable<WikiItem> items)
    {
        if (LoadError is not null)
            throw new IOException(LoadError);

        var pending = path + ".tmp";
        File.WriteAllText(pending, JsonSerializer.Serialize(items));
        File.Move(pending, path, overwrite: true);
    }

    private static List<WikiItem> Read(string file) =>
        JsonSerializer.Deserialize<List<WikiItem>>(File.ReadAllText(file))
        ?? throw new JsonException("Expected a list of wiki items.");

    private static WikiItem CreateIceAxe() => new()
    {
        Category = "Weapons",
        Name = "Ice Axe",
        Stats = "Type: Ice",
        Description = "An axe made from frozen materials.",
        Rarity = "Uncommon",
        Image = "ice_axe.png"
    };

    private static List<WikiItem> StarterItems() =>
    [
        new() { Category = "Weapons", Name = "Oak Axe", Stats = "Damage: 5", Description = "A basic wooden axe.", Rarity = "Common", Image = "oak_axe.png" },
        new() { Category = "Weapons", Name = "Lava Axe", Stats = "Damage: 12", Description = "An axe made from lava materials.", Rarity = "Rare", Image = "lava_axe.png" },
        CreateIceAxe(),
        new() { Category = "Armor", Name = "Wood Armor", Stats = "Defense: 5", Description = "Basic armor made from wood.", Rarity = "Common" },
        new() { Category = "Armor", Name = "Ice Armor", Stats = "Defense: 10", Description = "Armor made from frozen materials.", Rarity = "Uncommon" },
        new() { Category = "Armor", Name = "Lava Armor", Stats = "Defense: 15", Description = "Armor made from volcanic materials.", Rarity = "Rare" },
        new() { Category = "Potions", Name = "Healing Potion", Stats = "Restores 10 health", Description = "Drink to recover health.", Rarity = "Common" },
        new() { Category = "Potions", Name = "Speed Potion", Stats = "Increases movement speed", Description = "Grants a temporary speed boost.", Rarity = "Uncommon" }
    ];
}

