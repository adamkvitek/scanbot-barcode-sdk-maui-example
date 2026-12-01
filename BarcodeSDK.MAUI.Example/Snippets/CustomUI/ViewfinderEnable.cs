using ScanbotSDK.MAUI.Barcode;
using ScanbotSDK.MAUI.Barcode.ClassicComponent;

namespace ScanbotSDK.MAUI.Example;

public partial class Snippets
{
    public static BarcodeScannerView EnableViewfinder(BarcodeScannerView cameraView)
    {
        cameraView.FinderConfiguration = new FinderConfiguration
        {
            // The viewfinder is off by default.
            IsFinderEnabled = true
        };

        return cameraView;
    }
}
