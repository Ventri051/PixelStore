using System.Collections.ObjectModel;
using System.Text.Json;

namespace PixelStore;

public partial class ShopPage : ContentPage
{
    public ObservableCollection<WikiItem> Weapons { get; set; } = new();

    string filePath = Path.Combine(FileSystem.AppDataDirectory, "weapons.json");

    public ShopPage()
    {
        InitializeComponent();

        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            Weapons = JsonSerializer.Deserialize<ObservableCollection<WikiItem>>(json) ?? new();
        }
        else
        {
            Weapons.Add(new WikiItem
            {
                Name = "Oak Axe",
                Stats = "Damage: 5",
                Description = "A basic wooden axe.",
                Category = "Weapons"
            });

            Weapons.Add(new WikiItem
            {
                Name = "Lava Axe",
                Stats = "Damage: 12",
                Description = "An axe made from lava materials.",
                Category = "Weapons"
            });
        }

        BindingContext = this;
    }

    async void OnAddWeapon(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(nameEntry.Text) ||
            string.IsNullOrWhiteSpace(descriptionEntry.Text))
        {
            await DisplayAlertAsync("Error", "Fill in all fields.", "OK");
            return;
        }

        if (!int.TryParse(damageEntry.Text, out int damage) || damage < 0)
        {
            await DisplayAlertAsync("Error", "Enter a valid damage number.", "OK");
            return;
        }

        Weapons.Add(new WikiItem
        {
            Name = nameEntry.Text,
            Stats = "Damage: " + damage,
            Description = descriptionEntry.Text,
            Category = "Weapons"
        });

        SaveWeapons();

        nameEntry.Text = "";
        damageEntry.Text = "";
        descriptionEntry.Text = "";
    }

    void SaveWeapons()
    {
        string json = JsonSerializer.Serialize(Weapons);
        File.WriteAllText(filePath, json);
    }
}