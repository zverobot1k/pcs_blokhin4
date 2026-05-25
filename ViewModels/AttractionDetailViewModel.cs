using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TourGuide.Models;
using TourGuide.Services;

namespace TourGuide.ViewModels;

[QueryProperty(nameof(AttractionId), "id")]
public partial class AttractionDetailViewModel : ObservableObject
{
    private readonly IAttractionService _attractionService;

    [ObservableProperty]
    private int attractionId;

    [ObservableProperty]
    private Attraction? attraction;

    [ObservableProperty]
    private bool isLoading = false;

    [ObservableProperty]
    private bool hasError = false;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    public AttractionDetailViewModel(IAttractionService attractionService)
    {
        _attractionService = attractionService;
    }

    partial void OnAttractionIdChanged(int value)
    {
        if (value > 0)
        {
            _ = LoadAttractionAsync(value);
        }
    }

    private async Task LoadAttractionAsync(int attractionId)
    {
        IsLoading = true;
        HasError = false;

        try
        {
            Attraction = await _attractionService.GetAttractionByIdAsync(attractionId);
            if (Attraction is null)
            {
                HasError = true;
                ErrorMessage = "Достопримечательность не найдена";
            }
        }
        catch (Exception ex)
        {
            HasError = true;
            ErrorMessage = $"Ошибка загрузки информации: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
