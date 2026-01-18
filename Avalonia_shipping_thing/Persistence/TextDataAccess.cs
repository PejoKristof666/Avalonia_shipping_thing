using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Avalonia_shipping_thing.Model;

namespace Avalonia_shipping_thing.Persistence
{
    public class TextDataAccess : IDataAccess
    {
        public async Task<List<Package>> Load(string path)
        {
            List<Package> packages = new List<Package>();

            if (!File.Exists(path))
                return packages;

            using (StreamReader reader = new StreamReader(path))
            {
                string? countLine = await reader.ReadLineAsync();
                if (countLine == null)
                    return packages;

                int count = int.Parse(countLine);

                for (int i = 0; i < count; i++)
                {
                    string? line = await reader.ReadLineAsync();
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string[] temp = line.Split(' ');

                    Package package = new Package(
                        temp[0],
                        temp[1],
                        DateTimeOffset.Parse(temp[2]),
                        temp[3],
                        temp[4],
                        temp[5],
                        int.Parse(temp[6]),
                        int.Parse(temp[7])
                    );

                    packages.Add(package);
                }
            }

            return packages;
        }

        public async Task Save(string path, List<Package> packages)
        {
            using (StreamWriter writer = new StreamWriter(path))
            {
                await writer.WriteLineAsync(packages.Count.ToString());

                foreach (Package package in packages)
                {
                    string line =
                        $"{package.Id} " +
                        $"{package.Name} " +
                        $"{package.PostDate} " +
                        $"{package.FromCity} " +
                        $"{package.ToCity} " +
                        $"{package.Status} " +
                        $"{package.Price} " +
                        $"{package.DaysLeft}";

                    await writer.WriteLineAsync(line);
                }
            }
        }
    }
}
