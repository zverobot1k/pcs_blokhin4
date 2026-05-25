using TourGuide.ViewModels;

namespace TourGuide.Views;

public partial class CitiesPage : ContentPage
{
    private CitiesViewModel? _viewModel;

    public CitiesPage(CitiesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_viewModel != null)
        {
            await _viewModel.LoadCitiesCommand.ExecuteAsync(null);
        }
    }

    private void OnCitySelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not null)
        {
            ((CollectionView)sender).SelectedItem = null;
        }
    }
}
