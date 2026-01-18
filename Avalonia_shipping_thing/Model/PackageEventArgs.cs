using System;
using Avalonia.Controls;

namespace Avalonia_shipping_thing.Model
{
    public class PackageEventArgs : EventArgs
    {
        public Package Package { get; private set; }
        public UserControl? Page { get; set; }

        public PackageEventArgs(Package package)
        {
            Package = package;
        }
    }
}
