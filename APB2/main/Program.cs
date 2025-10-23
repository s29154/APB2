using APB2.main.containers;
using APB2.main.containers.exception;
using APB2.main.products;
using APB2.main.ship;

namespace APB2.main;

public class Program
{
     public static void Main(string[] args)
    {
        Console.WriteLine("=== CONTAINER SHIP SYSTEM TESTS ===\n");

        // Step 1: Create containers
        List<Container> containers = InitializeContainers();

        // Step 2: Create ships
        List<Ship> ships = InitializeShips();

        // Step 3: Test container loading and overfill handling
        Console.WriteLine("\n--- TEST 1: Loading containers with various products ---");
        TestContainerLoading(containers);

        // Step 4: Load containers onto ships
        Console.WriteLine("\n--- TEST 2: Loading containers onto ships ---");
        TestShipLoading(ships, containers);

        // Step 5: Test overfill exception on ship
        Console.WriteLine("\n--- TEST 3: Testing ship overfill exception ---");
        TestShipOverfill(ships[0], containers[0]);

        // Step 6: Test transfer between ships
        Console.WriteLine("\n--- TEST 4: Transfer container between ships ---");
        TestContainerTransfer(ships[0], ships[1]);

        // Step 7: Test unloading containers
        Console.WriteLine("\n--- TEST 5: Unloading containers ---");
        TestEmptyContainers(containers);

        Console.WriteLine("\n=== ALL TESTS COMPLETED ===");
    }
     

    private static List<Container> InitializeContainers()
    {
        List<Container> containers = new List<Container>();

        for (int i = 0; i < 2; i++)
            containers.Add(new GasContainer(10000, 250, 1000, 800, 9000, 6));

        for (int i = 0; i < 2; i++)
            containers.Add(new LiquidContainer(10000, 250, 1000, 800, 9000));

        for (int i = 0; i < 2; i++)
            containers.Add(new RefrigeratedContainer(10000, 250, 2500, 800, 5500));

        return containers;
    }

    private static List<Ship> InitializeShips()
    {
        List<Ship> ships = new List<Ship>
        {
            new Ship(15, 5, 20000),
            new Ship(10, 3, 15000)
        };
        return ships;
    }

    
    
    //  Tests 
    private static void TestContainerLoading(List<Container> containers)
    {
        try
        {
            containers[0].loadContainer(new GasProduct("Helium", 5000, 4000));
            
            containers[2].loadContainer(new HazardProduct("Fuel", 4000));
            
            containers[3].loadContainer(new NonHazardProduct("Milk", 2000));
            
            containers[4].loadContainer(new RefrigeratedProduct("Banana", 2000, 3.0));

            Console.WriteLine("Containers loaded successfully.");
        }
        catch (OverfillException e)
        {
            Console.WriteLine("Overfill exception during loading: " + e.Message);
        }
        catch (Exception e)
        {
            Console.WriteLine("Unexpected error: " + e.Message);
        }
    }

    private static void TestShipLoading(List<Ship> ships, List<Container> containers)
    {
        try
        {
            ships[0].loadContainer(containers[0]);
            ships[0].loadContainer(containers[1]);
            ships[1].loadContainer(containers[2]);
            ships[1].loadContainer(containers[3]);
            ships[1].loadContainer(containers[4]);
            Console.WriteLine("Containers loaded onto ships successfully.");
        }
        catch (OverfillException e)
        {
            Console.WriteLine("Overfill exception during ship loading: " + e.Message);
        }

        foreach (Ship ship in ships)
            ship.printDataOnShip();
    }

    private static void TestShipOverfill(Ship ship, Container container)
    {
        try
        {
            Console.WriteLine("Attempting to overfill ship...");
            for (int i = 0; i < 10; i++)
            {
                ship.loadContainer(container);
            }
        }
        catch (OverfillException e)
        {
            Console.WriteLine("Overfill correctly detected: " + e.Message);
        }
    }

    private static void TestContainerTransfer(Ship from, Ship to)
    {
        try
        {
            Container c = from.getContainers()[0];
            from.transferContainerOnShip(to, c);
            Console.WriteLine($"Successfully transferred {c.getSerialNumber()} from Ship {from} to Ship {to}");
        }
        catch (OverfillException e)
        {
            Console.WriteLine("Transfer failed due to overfill: " + e.Message);
        }
    }

    private static void TestEmptyContainers(List<Container> containers)
    {
        foreach (Container c in containers)
        {
            try
            {
                c.Empty();
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error emptying {c.getSerialNumber()}: {e.Message}");
            }
        }
        Console.WriteLine("All containers emptied/unloaded successfully.");
    }
}