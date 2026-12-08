# PixelStore Game Wiki

PixelStore is a .NET MAUI app for browsing and managing game items. Open PixelStore.csproj in Visual Studio, select Windows Machine, and run.

## Demo

1. Open Weapons and tap Oak Axe. Read its stats, description, and rarity, then go back.
2. Open Armor and Potions from Home. Tap an item in each category.
3. Open Add Item. Submit a blank form to check validation. Enter a name, stats, description, category, and rarity, then save.
4. Open the selected category and check that the item appears. Close and reopen PixelStore, and check again.
5. Open the test item, choose Delete Item, and cancel. Confirm the item is still listed. Repeat and confirm deletion, then restart and check that the item stays deleted.

## Checklist

| Requirement | Implementation or check |
|---|---|
| Five-minute demo | Follow the demo steps and record the result on the target computer. |
| Four or more screens with back navigation | Home, Weapons, Armor, Potions, Item Details, and Add Item. |
| Bound collection | Each primary category binds to an ObservableCollection of WikiItem objects. |
| Data class | WikiItem stores name, category, description, stats, rarity, and an optional image field. |
| Persistence | wiki-items.json stores saved changes. The app imports existing weapons.json entries when the new file is absent. |
| Reusable ContentView | WikiItemView renders list rows and the details view. |
| Input validation | The add form requires both selections and rejects blank or whitespace-only text. |

The starter values are sample data. The previous Enemies, Upgrades, Biomes, and Trees reference pages remain accessible from Home.

## Save-file bug

The original Weapons page could throw an exception when reading malformed JSON. The updated app handles the error and leaves the unreadable file available for recovery.

## AI assistance

I asked ChatGPT to inspect the existing wiki and help guide me to implemnet the missing item actions and adding the custom items. i made changes in MainPage.xaml, MainPage.xaml.cs, ShopPage.xaml, ShopPage.xaml.cs. i have had minor help to all scripts

