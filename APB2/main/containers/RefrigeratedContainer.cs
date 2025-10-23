using APB2.main.containers.exception;
using APB2.main.products;

namespace APB2.main.containers;

public class RefrigeratedContainer : Container
{
    public static List<RefrigeratedContainer> extent = new List<RefrigeratedContainer>();
    private List<RefrigeratedProduct> products; //can only be the same type
    private double temperature;  //cannot be lower than product temperature

    public RefrigeratedContainer(double containerMass, double height, double tareWeight,
        double containerDepth, double maxPayload) : base(containerMass,
        height, tareWeight, containerDepth, maxPayload)
    {
        serial_number = serial_number += "-R-" + extent.Count;
        this.products = new List<RefrigeratedProduct>();
        extent.Add(this);
    }

    public void loadContainerR(RefrigeratedProduct product)
    {
        if (product == null) return;
        if (!products.Any())
        {
            if (product.getWeight() + getWeightOfAllProducts(products) <= max_payload)
            {
                products.Add(product);
                temperature = product.getTemperature();
            }
            else
            {
                throw new OverfillException();
            }
        }
        else
        {
            if (product.getName().Equals(products[0].getName()))
            {
                if ((product.getWeight() + getWeightOfAllProducts(products)) <= max_payload)
                {
                    products.Add(product);
                    temperature = product.getTemperature();
                }
                else
                {
                    throw new OverfillException();
                }
            }
            else
            {
                Console.WriteLine(product.getName() + " couldn’t be loaded — only "
                                                    + products[0].getName() + " can be loaded in this container.");
            }
        }
    }
    public void loadContainerR(List<RefrigeratedProduct> products)
    {
        if(!products.Any())return;
        if (getWeightOfAllProducts(products) + getWeightOfAllProducts(this.products) >= max_payload)
        {
            throw new OverfillException();
            return;
        }

        foreach (RefrigeratedProduct product in products)
        {
            if (product.getName().Equals(products[0].getName()))
            {
                this.products.Add(product);
                temperature = product.getTemperature();
            }
            else
            {
                Console.WriteLine(product.getName() + " Couldnt be loaded as only " + this.products[0].getName() +" can be loaded for this shipment");
            }
        }
    }
    public override void Empty()
    {
        products.Clear();
        Console.WriteLine("All products have been delivered");
    }

    public void unloadAProduct(RefrigeratedProduct product)
    {
        products.Remove(product);
        Console.WriteLine(product.getName()+ " has been unloaded");
    }
    //getters and setters
    public double getWeightOfAllProducts(List<RefrigeratedProduct> products)
    {
        double weight = 0;
        foreach (RefrigeratedProduct product in products)
        {
            weight += product.getWeight();
        }
        return weight;
    }
    public void setProducts(List<RefrigeratedProduct> products)
    {
        this.products = products;
    }

    public List<RefrigeratedProduct> getProducts()
    {
        return products;
    }

    public void setTemperature(int temperature)
    {
        this.temperature = temperature;
    }

    public double getTemperature()
    {
        return temperature;
    }

    public override double getCargo_weight()
    {
        return getWeightOfAllProducts(products) + tare_weight;
    }

    public override string ToString()
    {
        return "serial number: " + serial_number + " | " + "container mass: " + container_mass + " | " + "height: " +height+ " | " +
               "tare weight: " + tare_weight + " | " + "cargo weight: " + cargo_weight +" | " + "container depth: " + container_depth + " | "
               + "max payload: " + max_payload + " | " + "products: " + products;
    }

    public override void loadContainer(Product p)
    {
        loadContainerR((RefrigeratedProduct)p);
    }
}