using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SiplePhotoViewer.Models;

namespace SiplePhotoViewer;

public partial class PhotoViewerPage : ContentPage
{
    public PhotoViewerPage(Photo photo)
    {
        InitializeComponent();
        
        Title = photo.Title;

        FullImage.Source = photo.ImageSource;
    }
}