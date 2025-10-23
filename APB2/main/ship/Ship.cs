using APB2.main.containers;
using APB2.main.containers.exception;

namespace APB2.main.ship;

public class Ship
{
    public static List<Ship> extent = new List<Ship>();
    private int id;
    private List<Container> containers;
    private int max_speed;
    private int max_number_of_containers;
    private double max_weight;

    public Ship( int maxSpeed, int maxNumberOfContainers, double maxWeight)
    {
        id = extent.Count;
        containers = new List<Container>();
        max_speed = maxSpeed;
        max_number_of_containers = maxNumberOfContainers;
        max_weight = maxWeight;
        extent.Add(this);
    }


    public void loadContainer(Container container)
    {
        if (container == null) return;
        if (containers.Count + 1 > max_number_of_containers || max_weight < GetWeight(containers)+container.getCargo_weight())
        {
            throw new OverfillException();
            return;
        }
        containers.Add(container);
        
    }

    public void unloadContainer(Container container)
    {
        if (container == null) return;
        containers.Remove(container);
    }

    public void loadListContainers(List<Container> list)
    {
        if (containers.Count + list.Count > max_number_of_containers || max_weight < GetWeight(list))
        {
            throw new OverfillException();
            return;
        }
        containers.AddRange(list);
    }

    public void replaceContainer(string number, Container container)
    {
        foreach (Container c in containers)
        {
            if (c.getSerialNumber() == number)
            {
                containers.Remove(c);
                containers.Add(container);
                return;
            }
        }
        Console.WriteLine("Container number: " + number + " not found");
    }

    public void transferContainerOnShip(Ship ship, Container c)
    {
        if (ship.getMaxNumberOfContainers() > ship.getContainers().Count || ship.GetWeight(ship.containers) < ship.getMaxWeight() )
        {
            ship.containers.Add(c);
            containers.Remove(c);
        }
        else
        {
            throw new OverfillException();
        }
    }

    public void printDataOnContainer(Container container)
    {
        Console.WriteLine(container);
    }

    public void printDataOnShip()
    {
        Console.WriteLine(this);
    }

    public double getMaxNumberOfContainers()
    {
        return max_number_of_containers;
    }

    public List<Container> getContainers()
    {
        return containers;
    }

    public override string ToString()
    {
        return "Ship ID: " + id + " |  Number of containers: " + containers.Count+ " |  Max number of containers: " + max_number_of_containers
            + " |  Max Weight: " + max_weight + "Tons |  Current weight: "+ GetWeight(containers)+ "Kg |  " + " |  Max Speed: " + max_speed + "Knots";
    }

    public double GetWeight(List<Container> containers)
    {
        double weight = 0;
        foreach (Container c in containers)
        {
            weight += c.getCargo_weight();
        }
        return weight;
    }

    public double getMaxWeight()
    {
        return max_weight*1000;
    }
    
}