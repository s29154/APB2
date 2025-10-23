namespace APB2.main.products;

public class GasProduct: HazardProduct
{
    private double mass;


    public GasProduct(string name, double weight, double mass) : base(name, weight)
    {
        this.mass = mass;
    }

    public double getMass()
    {
        return mass;
    }

    public void setMass(double d)
    {
        mass = d;
    }
}