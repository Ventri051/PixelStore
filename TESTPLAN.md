Test 1 — Open a potion and go back
- Steps: Opened PixelStore, clicked Potions, selected Healing Potion, then clicked Back.
- Expected result: Healing Potion’s details open. Clicking Back returns to the Potions list.
- Actual result: Healing Potion’s details opened, and Back returned to the Potions list.
- Status: Pass

Test 2 — Try to save a blank form
- Steps: Opened Add Item, left the form blank, and clicked Save Item.
- Expected result: The app asks for the missing information and saves nothing.
- Actual result: The app displayed a Missing information message and did not save an item.
- Status: Pass

Test 3 — Check that an item saves after a restart
- Steps: Opened Add Item, filled in the required fields for a potion, and clicked Save Item. Closed PixelStore completely, reopened it, and checked the Potions list.
- Expected result: The potion is still listed after restarting the app.
- Actual result: The potion was still in the list after reopening PixelStore.
- Status: Pass