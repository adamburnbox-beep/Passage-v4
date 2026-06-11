using System.Collections.ObjectModel;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Avalonia.Styling;
using Microsoft.Win32;
using Passage.Parser;
using Passage.Export;

namespace Passage.App.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly Window? _window;
    private string _currentFilePath = string.Empty;
    private string _editorContent = string.Empty;
    private double _editorZoomScale = 1.0;
    private bool _isBoardModeActive;

    public MainWindowViewModel() : this(null) { }

    public MainWindowViewModel(Window? window)
    {
        _window = window;
        BeatBoardCards = new ObservableCollection<BeatBoardCardViewModel>();
        AvailableExporters = new ObservableCollection<IExporter>(ExporterCatalog.GetDefaultExporters());
    }

    [ObservableProperty]
    private string _windowTitle = "Passage - Untitled";

    public string EditorContent
    {
        get => _editorContent;
        set
        {
            if (SetProperty(ref _editorContent, value))
            {
                OnContentChanged();
            }
        }
    }

    public double EditorZoomScale
    {
        get => _editorZoomScale;
        set => SetProperty(ref _editorZoomScale, value);
    }

    public bool IsBoardModeActive
    {
        get => _isBoardModeActive;
        set => SetProperty(ref _isBoardModeActive, value);
    }

    public ObservableCollection<BeatBoardCardViewModel> BeatBoardCards { get; }
    public ObservableCollection<IExporter> AvailableExporters { get; }

    [RelayCommand]
    private void New()
    {
        EditorContent = string.Empty;
        _currentFilePath = string.Empty;
        WindowTitle = "Passage - Untitled";
    }

    [RelayCommand]
    private async Task Open()
    {
        if (_window == null) return;

        var files = await _window.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open Screenplay",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("Fountain Files") { Patterns = new[] { "*.fountain" } },
                new FilePickerFileType("All Files") { Patterns = new[] { "*.*" } }
            }
        });

        if (files.Count > 0)
        {
            var file = files[0];
            try
            {
                using var stream = await file.OpenReadAsync();
                using var reader = new StreamReader(stream);
                EditorContent = await reader.ReadToEndAsync();
                _currentFilePath = file.Path.LocalPath;
                WindowTitle = $"Passage - {file.Name}";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error opening file: {ex.Message}");
            }
        }
    }

    [RelayCommand]
    private async Task Save()
    {
        if (string.IsNullOrEmpty(_currentFilePath))
        {
            await SaveAs();
            return;
        }

        try
        {
            await File.WriteAllTextAsync(_currentFilePath, EditorContent);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error saving file: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task SaveAs()
    {
        if (_window == null) return;

        var file = await _window.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save Screenplay",
            DefaultExtension = ".fountain",
            FileTypeChoices = new[]
            {
                new FilePickerFileType("Fountain Files") { Patterns = new[] { "*.fountain" } }
            }
        });

        if (file != null)
        {
            _currentFilePath = file.Path.LocalPath;
            await File.WriteAllTextAsync(_currentFilePath, EditorContent);
            WindowTitle = $"Passage - {file.Name}";
        }
    }

    [RelayCommand]
    private void Close()
    {
        EditorContent = string.Empty;
        _currentFilePath = string.Empty;
        WindowTitle = "Passage - Untitled";
    }

    [RelayCommand]
    private void Exit()
    {
        _window?.Close();
    }

    [RelayCommand]
    private void Undo()
    {
        // RichTextBox in WPF had built-in undo, Avalonia TextBox also has undo
        // This would need to be connected to the TextBox's UndoCommand
    }

    [RelayCommand]
    private void Redo()
    {
        // RichTextBox in WPF had built-in redo, Avalonia TextBox also has redo
    }

    [RelayCommand]
    private void Find()
    {
        // Show find/replace dialog
    }

    [RelayCommand]
    private void ZoomIn()
    {
        if (EditorZoomScale < 2.0)
        {
            EditorZoomScale += 0.1;
        }
    }

    [RelayCommand]
    private void ZoomOut()
    {
        if (EditorZoomScale > 0.5)
        {
            EditorZoomScale -= 0.1;
        }
    }

    [RelayCommand]
    private void ResetZoom()
    {
        EditorZoomScale = 1.0;
    }

    [RelayCommand]
    private void SetDarkTheme()
    {
        if (App.Current != null)
        {
            App.Current.RequestedThemeVariant = ThemeVariant.Dark;
            UpdateThemeResources(false);
        }
    }

    [RelayCommand]
    private void SetLightTheme()
    {
        if (App.Current != null)
        {
            App.Current.RequestedThemeVariant = ThemeVariant.Light;
            UpdateThemeResources(true);
        }
    }

    private void UpdateThemeResources(bool isLight)
    {
        if (App.Current?.Resources == null) return;
        var Resources = App.Current.Resources;

        if (isLight)
        {
            Resources["ThemeBackground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#FFFFFF"));
            Resources["WindowBackground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#FFFFFF"));
            Resources["SurfaceBackground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#F5F5F5"));
            Resources["SurfaceMutedBackground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#E8E8E8"));
            Resources["SurfaceRaisedBackground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#FFFFFF"));
            Resources["SurfaceBorder"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#D1D1D1"));
            Resources["ControlBackground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#F0F0F0"));
            Resources["ControlForeground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#1E1E1E"));
            Resources["ControlBorder"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#D1D1D1"));
            Resources["ControlAccent"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#0078D4"));
            Resources["ControlPressedBackground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#E5E5E5"));
            Resources["ControlPressedForeground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#1E1E1E"));
            Resources["HeaderText"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#1E1E1E"));
            Resources["SecondaryText"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#666666"));
            Resources["MutedText"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#999999"));
            Resources["EditorForeground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#1E1E1E"));
            Resources["EditorPageBorder"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#D1D1D1"));
            Resources["WindowForeground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#1E1E1E"));
            Resources["CardBackground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#FFFFFF"));
            Resources["CardBorder"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#D1D1D1"));
            Resources["CardAccent"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#0078D4"));
        }
        else
        {
            Resources["ThemeBackground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#1E1E1E"));
            Resources["WindowBackground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#1E1E1E"));
            Resources["SurfaceBackground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#252526"));
            Resources["SurfaceMutedBackground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#2D2D30"));
            Resources["SurfaceRaisedBackground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#333333"));
            Resources["SurfaceBorder"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#3F3F46"));
            Resources["ControlBackground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#333337"));
            Resources["ControlForeground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#CCCCCC"));
            Resources["ControlBorder"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#3F3F46"));
            Resources["ControlAccent"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#007ACC"));
            Resources["ControlPressedBackground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#3A3A3D"));
            Resources["ControlPressedForeground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#FFFFFF"));
            Resources["HeaderText"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#FFFFFF"));
            Resources["SecondaryText"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#9D9D9D"));
            Resources["MutedText"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#6D6D6D"));
            Resources["EditorForeground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#CCCCCC"));
            Resources["EditorPageBorder"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#3F3F46"));
            Resources["WindowForeground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#CCCCCC"));
            Resources["CardBackground"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#2D2D30"));
            Resources["CardBorder"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#3F3F46"));
            Resources["CardAccent"] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#007ACC"));
        }
    }

    [RelayCommand]
    private void GoToLine()
    {
        // Show go to line dialog
    }

    [RelayCommand]
    private void GoToScene()
    {
        // Show go to scene dialog
    }

    [RelayCommand]
    private void CreateNewCard()
    {
        BeatBoardCards.Add(new BeatBoardCardViewModel
        {
            Heading = "New Card",
            Description = "Click the pencil to edit. Double-click to locate in script."
        });
    }

    [RelayCommand]
    private void SyncBoardToScript()
    {
        // Sync beat board cards back to screenplay
    }

    [RelayCommand]
    private void Export(IExporter? exporter)
    {
        if (exporter == null) return;

        // Show save dialog and export
    }

    private void OnContentChanged()
    {
        // Parse and update the document model
    }
}

public partial class BeatBoardCardViewModel : ObservableObject
{
    [ObservableProperty]
    private string _heading = string.Empty;

    [ObservableProperty]
    private string _description = string.Empty;

    [ObservableProperty]
    private int _lineNumber;
}
