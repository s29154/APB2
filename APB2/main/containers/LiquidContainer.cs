using System.Transactions;
using APB2.main.containers.exception;
using APB2.main.products;

namespace APB2.main.containers;

public class LiquidContainer : Container, IHazardNotifier
{
    public static List<LiquidContainer> extent = new List<LiquidContainer>();
    private Product product;
    public LiquidContainer(double containerMass, double height, double tareWeight,
        double containerDepth, double maxPayload) 
        : base(containerMass, height, tareWeight, containerDepth, maxPayload)
    {
        serial_number = serial_number += "-L-" + extent.Count;
        extent.Add(this);
    }

    // For Hazardous materials
    public void loadContainerL(HazardProduct product)
    {
        double half_capacity = max_payload / 2;
        if (product != null)
        {
            if (product.getWeight() < half_capacity)
            {
                this.product = product;
            }
            else
            {
                Console.WriteLine(product.getWeight() + " exceeds safe capacity");
                throw new OverfillException();
            }
        }
    }
    
    
    // For safe materials
    public void loadContainerL(NonHazardProduct product)
    {
        double capacity = (max_payload / 10)*9 ;
        if (product != null)
        {
            if (product.getWeight() < capacity)
            {
                this.product = product;
            }
            else
            {
                Console.WriteLine(product.getWeight() + " exceeds safe capacity");
                throw new OverfillException();
            }
        }
    }
    

    public override void Empty()
    {
        Console.WriteLine(product.getName() +" has been offloaded");
        product = null;
    }
    public void NotifyHazard(string message)
    {
        Console.WriteLine($"[HAZARD] {serial_number}: {message}");
    }
    
    // getters and setters

    public void setProduct(Product product)
    {
        this.product = product;
    }

    public Product getProduct()
    {
        return product;
    }

    public override double getCargo_weight()
    {
        return product.getWeight()+tare_weight;
    }

    public override string ToString()
    {
        return "serial number: " + serial_number + " | " + "container mass: " + container_mass + " | " + "height: " +height+ " | " +
               "tare weight: " + tare_weight + " | " + "cargo weight: " + cargo_weight +" | " + "container depth: " + container_depth + " | "
               + "max payload: " + max_payload + " | " + "product: " + product;
    }

    public override void loadContainer(Product p)
    {
        if(p is NonHazardProduct)
            loadContainerL((NonHazardProduct)p);
        if(p is HazardProduct)
            loadContainerL((HazardProduct)p);
    }
    
}