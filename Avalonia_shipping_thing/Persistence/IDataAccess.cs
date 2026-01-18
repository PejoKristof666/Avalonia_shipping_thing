using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia_shipping_thing.Model;

namespace Avalonia_shipping_thing.Persistence
{
    public interface IDataAccess
    {
        Task Save(string path, List<Package> packages);

        Task<List<Package>> Load(string path);
    }
}
