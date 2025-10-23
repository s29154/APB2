namespace APB2.main.products;

public class NonHazardProduct : Product
{
    public static List<NonHazardProduct> extent = new List<NonHazardProduct>();

    public NonHazardProduct(string name, double weight) : base(name, weight)
    {
    }
}