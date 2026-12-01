using ScanbotSDK.MAUI.Barcode;
using ScanbotSDK.MAUI.Barcode.ClassicComponent;

namespace ScanbotSDK.MAUI.Example;

public partial class Snippets
{
    public static BarcodeScannerView SetViewfinderColors(BarcodeScannerView cameraView)
    {
        cameraView.FinderConfiguration = new FinderConfiguration
        {
            IsFinderEnabled = true,
            // The area around the viewfinder: dark blue at 60 % opacity.
            FinderOverlayColor = Colors.DarkBlue.WithAlpha(0.6f),
            // The line along the edge of the viewfinder.
            FinderLineColor = Colors.Orange,
            FinderLineWidth = 4f,
            FinderLineCornerRadius = 12f
        };

        return cameraView;
    }
}
