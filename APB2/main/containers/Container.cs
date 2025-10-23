using APB2.main.products;

namespace APB2.main.containers;

public abstract class Container
{
    public static List<Container> extent = new List<Container>();
    protected double container_mass;
    protected double height;
    protected double tare_weight; //weight of container itself
    protected double cargo_weight;
    protected double container_depth;
    protected string serial_number = "KON";
    protected double max_payload;
    
    protected Container(double containerMass, double height, double tareWeight, double containerDepth, double maxPayload)
    {
        container_mass = containerMass;
        this.height = height;
        tare_weight = tareWeight;
        cargo_weight = 0;
        container_depth = containerDepth;
        max_payload = maxPayload;
        extent.Add(this);
    }

   
    public abstract void Empty();

    
    
    // getters and setters
   
    public void setContainer_mass(double containerMass)
    {
        container_mass = containerMass;
    }

    public void setHeight(double height)
    {
        this.height =  height;
    }

    public void setTare_weight(double tareWeight)
    {
        tare_weight = tareWeight;
    }

    public void setCargo_weight(double cargoWeight)
    {
        cargo_weight= cargoWeight;
    }

    public void setContainer_depth(double containerDepth)
    {
        container_depth = containerDepth;
    }

    public void setMax_payload(double maxPayload)
    {
       this.max_payload =  maxPayload;
    }
    
    public string getSerialNumber()
    {
        return serial_number;
    }

    public double getContainer_mass()
    {
        return container_mass;
    }

    public double getHeight()
    {
        return height;
    }

    public double getTare_weight()
    {
        return tare_weight;
    }

    public abstract double getCargo_weight();
    

    public double getContainer_depth()
    {
        return container_depth;
    }

    public double getMax_payload()
    {
        return max_payload;
    }

    public override string ToString()
    {
        return "serial number: " + serial_number + " | " + "container mass: " + container_mass + " | " + "height: " +height+ " | " +
               "tare weight: " + tare_weight + " | " + "cargo weight: " + cargo_weight +" | " + "container depth: " + container_depth + " | "
               + "max payload: " + max_payload;
    }

    public abstract void loadContainer(Product product);

}