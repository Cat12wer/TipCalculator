using System.Globalization;

namespace TipCalculator;


public abstract class TipPageBase : ContentPage
{
    private double _bill;
    private double _tipPercentValue = 15;

    private Entry? _billInput;
    private Slider? _slider;
    private Label? _tipOutput;
    private Label? _totalOutput;
    private Label? _tipPercent;

    protected void BindControls(Entry billInput, Slider slider, Label tipOutput, Label totalOutput, Label tipPercent)
    {
        _billInput = billInput;
        _slider = slider;
        _tipOutput = tipOutput;
        _totalOutput = totalOutput;
        _tipPercent = tipPercent;
    }

    protected void OnBillChanged(object? sender, TextChangedEventArgs e)
    {
        double.TryParse(e.NewTextValue, NumberStyles.Any, CultureInfo.InvariantCulture, out _bill);
        Recalculate();
    }

    protected void OnSliderChanged(object? sender, ValueChangedEventArgs e)
    {
        _tipPercentValue = Math.Round(e.NewValue);
        if (_tipPercent is not null)
            _tipPercent.Text = $"{_tipPercentValue:0}%";
        Recalculate();
    }

    protected void OnNormalTip(object? sender, EventArgs e) => SetTipPercent(15);

    protected void OnGenerousTip(object? sender, EventArgs e) => SetTipPercent(20);

    protected void OnRoundDown(object? sender, EventArgs e)
    {
        double total = Math.Floor(_bill + GetTip());
        UpdateOutputs(total - _bill, total);
    }

    protected void OnRoundUp(object? sender, EventArgs e)
    {
        double total = Math.Ceiling(_bill + GetTip());
        UpdateOutputs(total - _bill, total);
    }

    private void SetTipPercent(double percent)
    {
        if (_slider is not null)
            _slider.Value = percent;
    }

    private double GetTip() => _bill * _tipPercentValue / 100.0;

    private void Recalculate()
    {
        double tip = GetTip();
        UpdateOutputs(tip, _bill + tip);
    }

    private void UpdateOutputs(double tip, double total)
    {
        if (_tipOutput is not null)
            _tipOutput.Text = tip.ToString("0.00", CultureInfo.InvariantCulture);
        if (_totalOutput is not null)
            _totalOutput.Text = total.ToString("0.00", CultureInfo.InvariantCulture);
    }
}
