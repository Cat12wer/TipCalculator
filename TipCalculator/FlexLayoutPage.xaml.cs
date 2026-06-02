namespace TipCalculator;

public partial class FlexLayoutPage : TipPageBase
{
    public FlexLayoutPage()
    {
        InitializeComponent();
        BindControls(billInput, tipPercentSlider, tipOutput, totalOutput, tipPercent);
    }
}
