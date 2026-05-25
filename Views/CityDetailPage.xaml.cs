using TourGuide.ViewModels;

namespace TourGuide.Views;

public partial class CityDetailPage : ContentPage
{
    public CityDetailPage(CityDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private void OnAttractionSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not null)
        {
            ((CollectionView)sender).SelectedItem = null;
        }
    }
}
