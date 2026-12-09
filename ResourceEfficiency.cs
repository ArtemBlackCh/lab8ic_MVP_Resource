namespace MVP_Resource;

public class ResourceEfficiency : IResourceModel
{
    public double Benefits { get; set; }

    public double TotalCost { get; set; }

    public double Coefficient()
    {
        if (!double.IsFinite(Benefits) || !double.IsFinite(TotalCost))
            throw new ArgumentException("Значення мають бути скінченними числами.");
        if (Benefits < 0)
            throw new ArgumentException("Вигоди від ресурсу не можуть бути від'ємними.");
        if (TotalCost <= 0)
            throw new ArgumentException("Загальні витрати на ресурс мають бути більшими за нуль.");

        return Benefits / TotalCost;
    }
}
