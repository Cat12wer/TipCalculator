namespace TipCalculator;

public partial class NestedLayoutPage : TipPageBase
{
    public NestedLayoutPage()
    {
        InitializeComponent();
        BindControls(billInput, tipPercentSlider, tipOutput, totalOutput, tipPercent);
    }
}
