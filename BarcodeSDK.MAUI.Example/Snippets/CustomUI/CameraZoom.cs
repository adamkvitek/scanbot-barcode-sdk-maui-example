using ScanbotSDK.MAUI.Barcode.ClassicComponent;
using ScanbotSDK.MAUI.Common;

namespace ScanbotSDK.MAUI.Example;

public partial class Snippets
{
    public static BarcodeScannerView SetCameraZoom(BarcodeScannerView cameraView)
    {
        // Limit the zoom to 1x to 3x. The default range is 1x to 12x.
        cameraView.CameraZoomRange = new ZoomRange(minZoom: 1f, maxZoom: 3f);

        // 0.0 is the lower end of the range, 1.0 is the upper end.
        cameraView.CameraZoomLevel = 0.5f;

        return cameraView;
    }
}
