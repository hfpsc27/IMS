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

    public Task AddInventoryAsync(Inventory inventory)
    {
        if (_inventories.Any(i => i.Name.Equals(inventory.Name, StringComparison.OrdinalIgnoreCase)))
        {
            return Task.CompletedTask;
        }

        var maxId = _inventories.Any() ? _inventories.Max(i => i.InventoryId) : 0;
        inventory.InventoryId = maxId + 1;

        _inventories.Add(inventory);

        return Task.CompletedTask;
    }

    public Task EditInventory(Inventory inventory)
    {
        if (_inventories.Any(x => x.InventoryId != inventory.InventoryId
                            && x.Name.Equals(inventory.Name, StringComparison.OrdinalIgnoreCase)))
        {
            return Task.CompletedTask;
        }

        var invToEdit = _inventories.FirstOrDefault(i => i.InventoryId == inventory.InventoryId);
        if (invToEdit != null)
        {
            invToEdit.Name = inventory.Name;
            invToEdit.Quantity = inventory.Quantity;
            invToEdit.Price = inventory.Price;
        }

        return Task.CompletedTask;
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
