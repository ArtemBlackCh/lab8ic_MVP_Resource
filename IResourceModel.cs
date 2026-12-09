namespace MVP_Resource;

public interface IResourceModel
{
    double Benefits { get; set; }
    double TotalCost { get; set; }
    double Coefficient();
}
