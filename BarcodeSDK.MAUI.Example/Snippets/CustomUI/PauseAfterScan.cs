using ScanbotSDK.MAUI.Barcode.ClassicComponent;

namespace ScanbotSDK.MAUI.Example;

public partial class Snippets
{
    public static BarcodeScannerView PauseAfterEachResult(BarcodeScannerView cameraView, Button scanNextButton)
    {
        cameraView.OnBarcodeScanResult += (_, barcodeItems) =>
        {
            // On iOS, a failed scan raises this event with an empty array.
            if (barcodeItems.Length == 0) return;

            // Stop the recognition. The camera preview keeps running.
            cameraView.StopDetection();
            scanNextButton.Text = $"Scan next (last: {barcodeItems[0].Text})";
            scanNextButton.IsVisible = true;
        };

        scanNextButton.Clicked += (_, _) =>
        {
            scanNextButton.IsVisible = false;
            cameraView.StartDetection();
        };

        return cameraView;
    }
}
