# Home Inventory Manager

A Windows and Mac app for keeping track of the things in your home. Record your residences and rooms, list the items in each room, and keep photos, receipts and other files with every item. You can also track warranties, repairs and appraisals.

Having a list like this makes insurance claims, moves and estate planning much easier.

**[⬇ Download for Windows](https://github.com/willowbrown/Home-Inventory-Manager/releases/latest/download/Home-Inventory-Manager-win-x64.zip)** (Windows 10/11, 64-bit)

**[⬇ Download for Mac](https://github.com/willowbrown/Home-Inventory-Manager/releases/latest/download/Home-Inventory-Manager-Mac.zip)** (macOS 12 or later, Apple Silicon or Intel)

## Features

- Residences with address, size, mortgage, insurance and notes
- Rooms and inventory items with brand, model, serial number, category and location
- Photos and file attachments for each item
- Warranty details and repair history
- Appraisal history with a chart
- Inventory reports
- Backup and restore of your whole inventory

## Where your data is kept

Everything is stored in one SQLite database file:

```
%LOCALAPPDATA%\HomeInventoryManager\NewInventory.db
```

This folder is separate from the app, so updating or reinstalling the app never touches your data. To back up your inventory, use **Database > Back Up Now...** in the app or copy that folder.

On a Mac, the database is `~/Library/Application Support/HomeInventoryManager/NewInventory.db`.

## Installing on Windows

Download [Home-Inventory-Manager-win-x64.zip](https://github.com/willowbrown/Home-Inventory-Manager/releases/latest/download/Home-Inventory-Manager-win-x64.zip) from the [latest release](https://github.com/willowbrown/Home-Inventory-Manager/releases/latest) and unzip it anywhere you like. The app is a single `Home Inventory Manager.exe` and needs no installer. You don't need to install .NET.

**Keep `Home Inventory Manager.exe` and `SQLite.Interop.dll` in the same folder.** The app needs that DLL to open its database.

### Windows SmartScreen

The app isn't code-signed, so the first time you run it Windows may show **"Windows protected your PC"**. Click **More info**, then **Run anyway**. You only need to do this once.

## Installing on a Mac

1. Download [Home-Inventory-Manager-Mac.zip](https://github.com/willowbrown/Home-Inventory-Manager/releases/latest/download/Home-Inventory-Manager-Mac.zip) and unzip it.
2. Open **Terminal**, type `bash ` (with a space), drag `install-on-mac.sh` from the unzipped folder into the window, and press Return.

The script installs **Home Inventory Manager** in Applications and starts it. It works on Apple Silicon and Intel Macs, and you don't need to install .NET. The app isn't signed by Apple, so the script signs it for your Mac only.

**Moving your inventory from Windows to a Mac:** on Windows, use **Database > Back Up Now...** and copy the backup file to the Mac. On the Mac, use **Database > Restore from Backup...** and pick that file. The database is the same on both, so it can also move from Mac to Windows.

The Mac version is new. Please report problems as an [issue](https://github.com/willowbrown/Home-Inventory-Manager/issues).

## Building from source

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) on Windows. Visual Studio 2026 is optional.

Build:

```powershell
dotnet build "Home Inventory Manager.sln" -c Release
```

Publish a self-contained, single-file 64-bit version to `C:\Publish`:

```powershell
dotnet publish "Home Inventory Manager\Home Inventory Manager.csproj" -p:PublishProfile=FolderProfile
```

You can also use Visual Studio: right-click the project, choose **Publish**, and select **FolderProfile**.

The publish output is `Home Inventory Manager.exe`, `SQLite.Interop.dll` and an optional `.pdb` file for debugging. Ship the exe and the DLL together.

Build the Mac version on Windows (written to `C:\Publish\Mac\Home-Inventory-Manager-Mac.zip`):

```powershell
powershell -ExecutionPolicy Bypass -File "Home Inventory Manager.Mac/build-mac.ps1"
```

The Mac app is built with [Avalonia](https://avaloniaui.net/) and shares its database, report and backup code with the Windows app. You can also run it on Windows for testing: `dotnet run --project "Home Inventory Manager.Mac"`.

### Testing without touching your real data

Set the `HOMEINVENTORY_DATA_DIR` environment variable to a test folder before starting the app. The app will then use that folder instead of `%LOCALAPPDATA%\HomeInventoryManager`:

```powershell
$env:HOMEINVENTORY_DATA_DIR = "$env:TEMP\HomeInventoryTest"; & "C:\Publish\Home Inventory Manager.exe"
```
