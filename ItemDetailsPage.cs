namespace PixelStore;

public sealed class ItemDetailsPage : ContentPage
{
    public ItemDetailsPage(WikiItem item)
    {
        Title = "Item Details";
        var delete = new Button { Text = "Delete Item" };
        delete.Clicked += async (_, _) =>
        {
            delete.IsEnabled = false;
            try
            {
                if (!await DisplayAlertAsync("Delete item?", $"Remove {item.Name} from the wiki?", "Delete", "Cancel"))
                    return;

                WikiStore.Current.Delete(item);
                await Navigation.PopAsync();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                await DisplayAlertAsync("Could not delete", WikiStore.Current.LoadError ?? "The item could not be deleted. Try again.", "OK");
            }
            finally
            {
                delete.IsEnabled = true;
            }
        };

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 20,
                Spacing = 12,
                Children =
                {
                    new Label { Text = item.Category },
                    new WikiItemView { BindingContext = item },
                    new Label { Text = $"Rarity: {item.Rarity}" },
                    delete
                }
            }
        };
    }
}
