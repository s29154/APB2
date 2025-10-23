namespace APB2.main.products;

public abstract class Product
{
    protected double weight;
    protected string name;

    public Product(string name, double weight)
    {
        this.name = name;
        this.weight = weight;
    }


    public double getWeight()
    {
        return weight;
    }
    public string getName()
    {
        return name;
    }
}