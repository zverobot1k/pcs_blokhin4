using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TourGuide.Models;
using TourGuide.Services;
using TourGuide.Views;

namespace TourGuide.ViewModels;

public partial class CitiesViewModel : ObservableObject
{
    private readonly ICityService _cityService;

    [ObservableProperty]
    private ObservableCollection<City> cities = [];

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private bool isLoading = false;

    [ObservableProperty]
    private bool hasError = false;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    public IAsyncRelayCommand LoadCitiesCommand { get; }
    public IAsyncRelayCommand SearchCommand { get; }
    public IAsyncRelayCommand<City> SelectCityCommand { get; }

    public CitiesViewModel(ICityService cityService)
    {
        _cityService = cityService;
        LoadCitiesCommand = new AsyncRelayCommand(LoadCitiesAsync);
        SearchCommand = new AsyncRelayCommand(SearchCitiesAsync);
        SelectCityCommand = new AsyncRelayCommand<City>(SelectCityAsync);
    }

    private async Task LoadCitiesAsync()
    {
        IsLoading = true;
        HasError = false;

        try
        {
            var cities = await _cityService.GetAllCitiesAsync();
            Cities = new ObservableCollection<City>(cities);
        }
        catch (Exception ex)
        {
            HasError = true;
            ErrorMessage = $"Ошибка загрузки городов: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task SearchCitiesAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            await LoadCitiesAsync();
            return;
        }

        IsLoading = true;
        HasError = false;

        try
        {
            var cities = await _cityService.SearchCitiesAsync(SearchText);
            Cities = new ObservableCollection<City>(cities);
        }
        catch (Exception ex)
        {
            HasError = true;
            ErrorMessage = $"Ошибка поиска: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task SelectCityAsync(City? city)
    {
        if (city is null)
            return;

        // Navigate to city detail page
        await Shell.Current.GoToAsync($"citydetail?id={city.Id}");
    }
}
