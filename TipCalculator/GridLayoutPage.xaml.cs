namespace TipCalculator;

public partial class GridLayoutPage : TipPageBase
{
    public GridLayoutPage()
    {
        InitializeComponent();
        BindControls(billInput, tipPercentSlider, tipOutput, totalOutput, tipPercent);
    }
}
