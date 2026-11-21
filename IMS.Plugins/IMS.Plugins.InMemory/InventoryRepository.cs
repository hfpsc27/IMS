using IMS.CoreBusiness;
using IMS.UseCases.PlugInInterfaces;

namespace IMS.Plugins.InMemory;

public class InventoryRepository : IInventoryRepository
{
    private List<Inventory> _inventories;

    public InventoryRepository()
    {
        _inventories = new List<Inventory>()
        {
            new Inventory { InventoryId = 1, Name = "Bike seat", Quantity = 10, Price = 2 },
            new Inventory { InventoryId = 2, Name = "Bike body", Quantity = 10, Price = 15 },
            new Inventory { InventoryId = 3, Name = "Bike wheel", Quantity = 20, Price = 8 },
            new Inventory { InventoryId = 4, Name = "Bike pedal", Quantity = 20, Price = 1 }
        };
    }

    public async Task<IEnumerable<Inventory>> GetInventoriesByNameAsync(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return await Task.FromResult(_inventories);
        }

        return await Task.FromResult(_inventories.Where(i => i.Name.Contains(name, StringComparison.OrdinalIgnoreCase)));
    }
}
