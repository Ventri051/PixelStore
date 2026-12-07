namespace PixelStore;

public sealed partial class AddItemPage : ContentPage
{

    public string[] Categories => WikiStore.Categories;
    public string[] Rarities { get; } = ["Common", "Uncommon", "Rare", "Legendary"];

    public AddItemPage(string? initialCategory = null)
    {
        InitializeComponent();
        BindingContext = this;
        category.SelectedItem = initialCategory;
    }

    private async void OnSave(object? sender, EventArgs e)
    {
        var itemName = name.Text?.Trim();
        var itemStats = stats.Text?.Trim();
        var itemDescription = description.Text?.Trim();

        if (category.SelectedItem is not string selectedCategory ||
            rarity.SelectedItem is not string selectedRarity ||
            string.IsNullOrEmpty(itemName) || string.IsNullOrEmpty(itemStats) ||
            string.IsNullOrEmpty(itemDescription))
        {
            await DisplayAlertAsync("Missing information", "Choose a category and rarity, then fill in the name, stats, and description.", "OK");
            return;
        }

        save.IsEnabled = false;
        try
        {
            WikiStore.Current.Add(new WikiItem
            {
                Category = selectedCategory,
                Rarity = selectedRarity,
                Name = itemName,
                Stats = itemStats,
                Description = itemDescription
            });
            await Navigation.PopAsync();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            await DisplayAlertAsync("Could not save", WikiStore.Current.LoadError ?? "Your item could not be saved. Try again.", "OK");
        }
        finally
        {
            save.IsEnabled = true;
        }
    }
}

