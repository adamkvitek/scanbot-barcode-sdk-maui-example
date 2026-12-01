using ScanbotSDK.MAUI.Barcode;
using ScanbotSDK.MAUI.Barcode.ClassicComponent;
using ScanbotSDK.MAUI.Core.Geometry;

namespace ScanbotSDK.MAUI.Example;

public partial class Snippets
{
    public static BarcodeScannerView SetViewfinderAspectRatio(BarcodeScannerView cameraView)
    {
        cameraView.FinderConfiguration = new FinderConfiguration
        {
            IsFinderEnabled = true,
            // Width to height: three times as wide as high, for 1D barcodes.
            RequiredAspectRatio = new AspectRatio(3, 1)
        };

        return cameraView;
    }
}
