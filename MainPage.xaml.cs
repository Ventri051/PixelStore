
namespace PixelStore;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnWeaponsClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ShopPage));
    }

    private async void OnEnemiesClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CheckoutPage));
    }

    private async void OnUpgradesClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AdventureDetailPage));
    }

    private async void OnArmorClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new ShopPage("Armor"));
    }

    private async void OnBiomesClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SpaceDetailPage));
    }

    private async void OnTreesClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(DragonDetailPage));
    }

    private async void OnPotionsClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new ShopPage("Potions"));
    }

    private async void OnAddItemClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddItemPage());
    }
}

