using Microsoft.Maui.Controls;

namespace NativeEmbeddingDemo.Pages;

public class FlyoutRootPage : FlyoutPage
{
    public FlyoutRootPage()
    {
        Flyout = new ContentPage 
        { 
            Title = "Menu",
            Content = new StackLayout
            {
                Children =
                {
                    new Label 
                    { 
                        Text = "Menu Items",
                        HorizontalOptions = LayoutOptions.Center,
                        Margin = new Thickness(0, 20)
                    }
                }
            }
        };
        
        Detail = new NavigationPage(new DraggableListViewPage());
    }
}
