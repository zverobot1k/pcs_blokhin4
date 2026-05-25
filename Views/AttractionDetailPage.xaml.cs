using TourGuide.ViewModels;

namespace TourGuide.Views;

public partial class AttractionDetailPage : ContentPage
{
    public AttractionDetailPage(AttractionDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
