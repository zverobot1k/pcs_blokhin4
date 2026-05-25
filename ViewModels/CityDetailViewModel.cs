using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TourGuide.Models;
using TourGuide.Services;

namespace TourGuide.ViewModels;

[QueryProperty(nameof(CityId), "id")]
public partial class CityDetailViewModel : ObservableObject
{
    private readonly ICityService _cityService;
    private readonly IAttractionService _attractionService;

    [ObservableProperty]
    private int cityId;

    [ObservableProperty]
    private City? city;

    [ObservableProperty]
    private ObservableCollection<Attraction> attractions = [];

    [ObservableProperty]
    private bool isLoading = false;

    [ObservableProperty]
    private bool hasError = false;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    public IAsyncRelayCommand<Attraction> SelectAttractionCommand { get; }

    public CityDetailViewModel(ICityService cityService, IAttractionService attractionService)
    {
        _cityService = cityService;
        _attractionService = attractionService;
        SelectAttractionCommand = new AsyncRelayCommand<Attraction>(SelectAttractionAsync);
    }

    partial void OnCityIdChanged(int value)
    {
        if (value > 0)
        {
            _ = LoadCityAsync(value);
        }
    }

    private async Task LoadCityAsync(int cityId)
    {
        IsLoading = true;
        HasError = false;

        try
        {
            City = await _cityService.GetCityByIdAsync(cityId);
            if (City is not null)
            {
                var attractions = await _attractionService.GetAttractionsByCityAsync(cityId);
                Attractions = new ObservableCollection<Attraction>(attractions);
            }
        }
        catch (Exception ex)
        {
            HasError = true;
            ErrorMessage = $"Ошибка загрузки информации о городе: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task SelectAttractionAsync(Attraction? attraction)
    {
        if (attraction is null)
            return;

        await Shell.Current.GoToAsync($"attractiondetail?id={attraction.Id}");
    }
}
