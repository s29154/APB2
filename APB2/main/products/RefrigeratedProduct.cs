namespace APB2.main.products;

public class RefrigeratedProduct: NonHazardProduct
{
    private double temperature;

    public RefrigeratedProduct(string name, double weight, double temperature) : base(name, weight)
    {
        this.temperature = temperature;
    }

    public double getTemperature()
    {
        return temperature;
    }
}