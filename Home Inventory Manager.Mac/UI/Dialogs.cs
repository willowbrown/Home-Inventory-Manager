using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;

namespace Home_Inventory_Manager
{
    internal enum Answer { Yes, No, Cancel }

    /// <summary>Small modal windows: messages, questions, typed names, pick-one lists and file pickers.</summary>
    internal static class Dialogs
    {
        public static async Task Message(Window owner, string title, string text)
        {
            var dlg = Make(title, text, out var body, out var buttons);
            var ok = Btn("OK", accent: true);
            ok.IsDefault = ok.IsCancel = true;
            ok.Click += (_, _) => dlg.Close();
            buttons.Children.Add(ok);
            await dlg.ShowDialog(owner);
        }

        public static async Task<bool> Confirm(Window owner, string title, string text, string yes = "Yes", string no = "No")
        {
            var dlg = Make(title, text, out _, out var buttons);
            var noBtn = Btn(no);
            var yesBtn = Btn(yes, accent: true);
            noBtn.IsCancel = true;
            yesBtn.IsDefault = true;
            noBtn.Click += (_, _) => dlg.Close(false);
            yesBtn.Click += (_, _) => dlg.Close(true);
            buttons.Children.Add(noBtn);
            buttons.Children.Add(yesBtn);
            return await dlg.ShowDialog<bool>(owner);
        }

        /// <summary>Save / Don't Save / Cancel style question.</summary>
        public static async Task<Answer> YesNoCancel(Window owner, string title, string text, string yes, string no)
        {
            var dlg = Make(title, text, out _, out var buttons);
            var cancel = Btn("Cancel");
            var noBtn = Btn(no);
            var yesBtn = Btn(yes, accent: true);
            cancel.IsCancel = true;
            yesBtn.IsDefault = true;
            cancel.Click += (_, _) => dlg.Close(Answer.Cancel);
            noBtn.Click += (_, _) => dlg.Close(Answer.No);
            yesBtn.Click += (_, _) => dlg.Close(Answer.Yes);
            buttons.Children.Add(cancel);
            buttons.Children.Add(noBtn);
            buttons.Children.Add(yesBtn);
            var result = await dlg.ShowDialog<Answer?>(owner);
            return result ?? Answer.Cancel;
        }

        /// <summary>Asks for a name. Null if cancelled or left empty.</summary>
        public static async Task<string?> Ask(Window owner, string title, string prompt, string start)
        {
            var dlg = Make(title, prompt, out var body, out var buttons);
            var box = new TextBox { Text = start, Width = 360, HorizontalAlignment = HorizontalAlignment.Left };
            body.Children.Insert(1, box);
            var cancel = Btn("Cancel");
            var ok = Btn("OK", accent: true);
            cancel.IsCancel = true;
            ok.IsDefault = true;
            cancel.Click += (_, _) => dlg.Close(null);
            ok.Click += (_, _) => dlg.Close(string.IsNullOrWhiteSpace(box.Text) ? null : box.Text.Trim());
            buttons.Children.Add(cancel);
            buttons.Children.Add(ok);
            dlg.Opened += (_, _) => { box.Focus(); box.SelectAll(); };
            return await dlg.ShowDialog<string?>(owner);
        }

        /// <summary>Lets the user pick one of a list. Null if cancelled.</summary>
        public static async Task<T?> Choose<T>(Window owner, string title, string prompt, IList<T> choices, Func<T, string> name) where T : class
        {
            var dlg = Make(title, prompt, out var body, out var buttons);
            var combo = new ComboBox { ItemsSource = choices.Select(name).ToList(), SelectedIndex = 0, Width = 360 };
            body.Children.Insert(1, combo);
            var cancel = Btn("Cancel");
            var ok = Btn("OK", accent: true);
            cancel.IsCancel = true;
            ok.IsDefault = true;
            cancel.Click += (_, _) => dlg.Close(null);
            ok.Click += (_, _) => dlg.Close(combo.SelectedIndex >= 0 ? choices[combo.SelectedIndex] : null);
            buttons.Children.Add(cancel);
            buttons.Children.Add(ok);
            return await dlg.ShowDialog<T?>(owner);
        }

        public static async Task<IReadOnlyList<string>> OpenFiles(Window owner, string title, bool multiple, string? typeName = null, string[]? patterns = null)
        {
            var options = new FilePickerOpenOptions { Title = title, AllowMultiple = multiple };
            if (typeName != null && patterns != null)
                options.FileTypeFilter = [new FilePickerFileType(typeName) { Patterns = patterns }, FilePickerFileTypes.All];
            var files = await owner.StorageProvider.OpenFilePickerAsync(options);
            return files.Select(f => f.TryGetLocalPath()).Where(p => p != null).Select(p => p!).ToList();
        }

        public static async Task<string?> SaveFile(Window owner, string title, string suggestedName, string typeName, string extension)
        {
            var file = await owner.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = title,
                SuggestedFileName = suggestedName,
                DefaultExtension = extension,
                ShowOverwritePrompt = true,
                FileTypeChoices = [new FilePickerFileType(typeName) { Patterns = ["*." + extension] }],
            });
            return file?.TryGetLocalPath();
        }

        public static Button Btn(string text, bool accent = false)
        {
            var b = new Button { Content = text, MinWidth = 84, HorizontalContentAlignment = HorizontalAlignment.Center };
            if (accent) b.Classes.Add("accent");
            return b;
        }

        private static Window Make(string title, string text, out StackPanel body, out StackPanel buttons)
        {
            buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 8, 0, 0) };
            body = new StackPanel { Spacing = 10 };
            body.Children.Add(new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, MaxWidth = 460 });
            body.Children.Add(buttons);
            return new Window
            {
                Title = title,
                SizeToContent = SizeToContent.WidthAndHeight,
                CanResize = false,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                ShowInTaskbar = false,
                Content = new Border { Padding = new Thickness(20), Child = body },
            };
        }
    }
}
