using ScanbotSDK.MAUI.Barcode.ClassicComponent;

namespace ScanbotSDK.MAUI.Example;

public partial class Snippets
{
    public static Grid AddOwnButtons(BarcodeScannerView cameraView)
    {
        var flashButton = new Button { Text = "Flash on" };
        flashButton.Clicked += (_, _) =>
        {
            cameraView.IsFlashEnabled = !cameraView.IsFlashEnabled;
            flashButton.Text = cameraView.IsFlashEnabled ? "Flash off" : "Flash on";
        };

        var isPaused = false;
        var pauseButton = new Button { Text = "Pause" };
        pauseButton.Clicked += (_, _) =>
        {
            isPaused = !isPaused;
            if (isPaused)
            {
                cameraView.StopDetection();
            }
            else
            {
                cameraView.StartDetection();
            }
            pauseButton.Text = isPaused ? "Resume" : "Pause";
        };

        var buttons = new HorizontalStackLayout
        {
            Spacing = 12,
            Margin = 24,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.End,
            Children = { flashButton, pauseButton }
        };

        // A Grid draws its children in order, so the buttons lie on top of the scanner view.
        return new Grid { Children = { cameraView, buttons } };
    }
}
