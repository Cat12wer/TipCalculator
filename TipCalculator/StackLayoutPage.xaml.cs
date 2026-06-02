namespace TipCalculator;

public partial class StackLayoutPage : TipPageBase
{
    public StackLayoutPage()
    {
        InitializeComponent();
        BindControls(billInput, tipPercentSlider, tipOutput, totalOutput, tipPercent);
    }
}
