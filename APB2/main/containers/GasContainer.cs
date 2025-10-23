using System.Collections;
using APB2.main.containers.exception;
using APB2.main.products;

namespace APB2.main.containers;

public class GasContainer : Container, IHazardNotifier
{
    public static List<GasContainer> extent = new List<GasContainer>();
    private GasProduct product;
    private double max_pressure;
    public GasContainer(double containerMass, double height, double tareWeight, double containerDepth, double maxPayload, double maxPressure) : base(containerMass, height, tareWeight, containerDepth, maxPayload)
    {
        max_pressure = maxPressure;
        serial_number = serial_number += "-G-" + extent.Count;
        extent.Add(this);
    }

    public void loadContainerG(GasProduct product)
    {
        if (product.getMass() < max_payload)
        {
            this.product = product;
        }
        else
        {
            throw new OverfillException();
        }

    }

    public override void Empty()
    {
        if (product == null)
        {
            Console.WriteLine(serial_number + " is already empty.");
            return;
        }

        // leave 5% inside
        double mass = product.getMass() * 0.05;
        product.setMass(mass);
        Console.WriteLine(serial_number + ": cargo partially emptied, 5% remains.");
    }

    public Product getProduct()
    {
        return product;
    }

    public override double getCargo_weight()
    {
        if (product == null)
            return tare_weight; // empty container = just tare weight
        return product.getWeight() + tare_weight;
    }

    public override string ToString()
    {
        return "serial number: " + serial_number + " | " + "container mass: " + container_mass + " | " + "height: " +height+ " | " +
               "tare weight: " + tare_weight + " | " + "cargo weight: " + cargo_weight +" | " + "container depth: " + container_depth + " | "
               + "max payload: " + max_payload + " | " + "product: " + product;
    }

    public void NotifyHazard(string message)
    {
        Console.WriteLine($"[HAZARD] {serial_number}: {message}");
    }

    public override void loadContainer(Product p)
    {
        loadContainerG((GasProduct)p);
    }
}