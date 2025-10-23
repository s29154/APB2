namespace APB2.main.products;

public class HazardProduct : Product
{
    public static List<HazardProduct> extent = new List<HazardProduct>();

    public HazardProduct(string name, double weight) : base(name, weight)
    {
    }
}