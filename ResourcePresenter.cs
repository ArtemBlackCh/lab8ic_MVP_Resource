using System.Globalization;

namespace MVP_Resource;

public class ResourcePresenter
{
    private readonly IResourceView view;
    private readonly IResourceModel model;

    public ResourcePresenter(IResourceView view, IResourceModel model)
    {
        this.view = view;
        this.model = model;
    }

    public void Calculate(string benefitsText, string costText)
    {
        try
        {
            model.Benefits = ParseNumber(benefitsText, "Вигоди від ресурсу");
            model.TotalCost = ParseNumber(costText, "Загальні витрати на ресурс");
            view.SetCoefficient(model.Coefficient());
        }
        catch (Exception ex) when (ex is FormatException || ex is ArgumentException)
        {
            view.ShowError(ex.Message);
        }
    }

    private static double ParseNumber(string text, string fieldName)
    {
        string normalized = (text ?? string.Empty).Trim().Replace(',', '.');
        if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
            || !double.IsFinite(value))
        {
            throw new FormatException($"{fieldName}: введіть числове значення.");
        }
        return value;
    }
}
