using System.Collections.ObjectModel;
using SiplePhotoViewer.Models;

namespace SiplePhotoViewer;

public partial class MainPage : ContentPage
{
    public ObservableCollection<Photo> Photos { get; set; }
    
    public MainPage()
    {
        InitializeComponent();

        Photos = new ObservableCollection<Photo>
        {
            new Photo {Title = "Actor1", ImageSource = "photo1.jpg"},
            new Photo {Title = "Actor2", ImageSource = "photo2.jpg"},
            new Photo {Title = "Actor3", ImageSource = "photo3.jpg"},
            new Photo {Title = "Actor4", ImageSource = "photo4.jpg"},
        };
        
        PhotoGallery.ItemsSource = Photos;
    }


    private async void OnImageSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Photo selectedPhoto)
        {
            var viewerPage = new PhotoViewerPage(selectedPhoto);
            
            await Navigation.PushAsync(viewerPage);
        
            ((CollectionView)sender).SelectedItem = null;
        }

    }
}