Home Inventory Manager for Mac
==============================

INSTALL
1. Unzip Home-Inventory-Manager-Mac.zip (double-click it in Finder).
2. Open Terminal (Applications > Utilities > Terminal).
3. Type  bash   and a space, drag the file install-on-mac.sh from the unzipped folder
   into the Terminal window, and press Return.
   It installs "Home Inventory Manager" in Applications and starts it.
Works on Apple Silicon and Intel Macs (macOS 12 or later). Nothing else needs installing.

YOUR INVENTORY
Everything is kept on this Mac, in one file:
   ~/Library/Application Support/HomeInventoryManager/NewInventory.db
Photos and attached files are stored inside that file too.
Reinstalling or updating the app never touches it.
Use Database > Back Up Now... (bottom left) to save a copy somewhere safe.

MOVING YOUR INVENTORY FROM WINDOWS (or to a new Mac)
Either:
 - On Windows, use Database > Back Up Now... and copy the backup file to the Mac. On the Mac,
   use Database > Restore from Backup... and pick that file.
Or:
 - Copy NewInventory.db from the Windows data folder
      %LOCALAPPDATA%\HomeInventoryManager
   into
      ~/Library/Application Support/HomeInventoryManager
   on the Mac (with the app closed). In Finder: Go > Go to Folder..., paste the path.
The database is the same on both, so it can move either way. Each computer keeps its
own copy: a change on one doesn't appear on the other until the file is copied again.

USING IT
- Pick a property at the top. Add Property / Rename / Delete Property manage them.
- Residence: address, features, mortgage, insurance, appraisals and home warranty.
- Inventory: pick an item in the list to see and edit it, add photos, repairs,
  warranty details and attached files. Cmd+S saves.
- Inventory Report... makes a printable report you can open in your browser.
