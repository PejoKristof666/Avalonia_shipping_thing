using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia_shipping_thing.Persistence;

namespace Avalonia_shipping_thing.Model
{
    public class MainModel
    {
        private readonly IDataAccess _dataAccess;
        private readonly string _savePath = @"C:\Users\warfa\Desktop\ha.txt";

        private List<Package> _packages;

        public event EventHandler<PackageEventArgs>? PackageAdded;

        public MainModel(IDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
            _packages = new List<Package>();
        }

        public async Task<List<Package>> LoadAsync()
        {
            _packages = await _dataAccess.Load(_savePath);
            return _packages;
        }

        public async Task SaveAsync(List<Package>? filteredPackages = null)
        {
            await _dataAccess.Save(
                _savePath,
                filteredPackages ?? _packages
            );
        }

        public void AddPackage(Package package)
        {
            _packages.Add(package);
            PackageAdded?.Invoke(this, new PackageEventArgs(package));
        }

        public List<Package> Packages => _packages;
    }
}
