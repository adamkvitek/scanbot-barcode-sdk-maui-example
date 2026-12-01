using ScanbotSDK.MAUI.Barcode.ClassicComponent;
using ScanbotSDK.MAUI.Common;

namespace ScanbotSDK.MAUI.Example;

public partial class Snippets
{
    public static BarcodeScannerView SwitchCamera(BarcodeScannerView cameraView)
    {
        // The back camera is the default. The view switches while the camera runs.
        cameraView.CameraModule = cameraView.CameraModule == CameraModule.Back
            ? CameraModule.Front
            : CameraModule.Back;

        return cameraView;
    }
}
