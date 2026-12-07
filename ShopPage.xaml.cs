using System.Collections.ObjectModel;

namespace PixelStore;

public partial class ShopPage : ContentPage
{
    public ObservableCollection<WikiItem> Items { get; }

    public ShopPage() : this("Weapons") { }

    public ShopPage(string category)
    {
        Items = WikiStore.Current.ItemsFor(category);
        InitializeComponent();
        Title = category;
        BindingContext = this;
    }

    private async void OnAddItem(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddItemPage(Title));
    }

    private async void OnItemSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (sender is CollectionView view && e.CurrentSelection.FirstOrDefault() is WikiItem item)
        {
            view.SelectedItem = null;
            await Navigation.PushAsync(new ItemDetailsPage(item));
        }
    }
}

