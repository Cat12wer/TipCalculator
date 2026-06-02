namespace TipCalculator;

public partial class AbsoluteLayoutPage : TipPageBase
{
    public AbsoluteLayoutPage()
    {
        InitializeComponent();
        BindControls(billInput, tipPercentSlider, tipOutput, totalOutput, tipPercent);
    }
}
