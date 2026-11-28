using IMS.CoreBusiness;
using System;
using System.Collections.Generic;
using System.Text;

namespace IMS.UseCases.PlugInInterfaces;

public interface IInventoryRepository
{
    Task AddInventoryAsync(Inventory inventory);
    Task EditInventory(Inventory inventory);
    Task<IEnumerable<Inventory>> GetInventoriesByNameAsync(string name);
}
