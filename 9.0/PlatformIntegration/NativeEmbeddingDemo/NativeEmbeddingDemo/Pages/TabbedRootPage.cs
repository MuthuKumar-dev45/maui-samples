using Microsoft.Maui.Controls;

namespace NativeEmbeddingDemo.Pages;

public class TabbedRootPage : TabbedPage
{
    public TabbedRootPage()
    {
        Children.Add(new NavigationPage(new DraggableListViewPage()) { Title = "ListView" });
        Children.Add(new NavigationPage(new ContentPage 
        { 
            Title = "Second Page",
            Content = new Label 
            { 
                Text = "Second Tab Content",
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            }
        }) { Title = "Second" });
    }
}
