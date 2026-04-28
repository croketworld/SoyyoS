using SoyyoS.Models;
using SoyyoS.PageModels;

namespace SoyyoS.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}