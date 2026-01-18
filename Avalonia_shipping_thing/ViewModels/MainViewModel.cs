using Avalonia_shipping_thing.Model;
using Avalonia_shipping_thing.Persistence;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Avalonia_shipping_thing.ViewModels
{
    public partial class MainViewModel : ViewModelBase
    {
        private readonly MainModel _mainModel;

        public string NewId { get; set; }
        public string NewName { get; set; }
        public DateTimeOffset NewPostDate { get; set; } = DateTimeOffset.Now;
        public string NewFromCity { get; set; }
        public string NewToCity { get; set; }
        public string NewStatus { get; set; }
        public int NewPrice { get; set; }
        public int NewDaysLeft { get; set; }

        public ObservableCollection<Package> Packages { get; }
        public Package? SelectedPackage { get; set; }

        public ObservableCollection<string> Statuses { get; } =
            new() { "feldolgozás alatt", "kiszállítás alatt", "kiszállítva", "törölve" };

        public string? SaveFilterStatus { get; set; }

        public RelayCommand AddPackageCommand { get; }
        public RelayCommand SaveEditCommand { get; }
        public RelayCommand SaveCommand { get; }
        public RelayCommand LoadCommand { get; }

        public MainViewModel()
        {
            IDataAccess dataAccess = new TextDataAccess();
            _mainModel = new MainModel(dataAccess);

            Packages = new ObservableCollection<Package>();

            AddPackageCommand = new RelayCommand(AddPackage);
            SaveEditCommand = new RelayCommand(SaveEdit);
            SaveCommand = new RelayCommand(SaveToFile);
            LoadCommand = new RelayCommand(LoadFromFile);
        }

        private void AddPackage()
        {
            if (NewPrice <= 0)
                return;

            if (NewStatus == "kiszállítva" || NewStatus == "törölve")
                NewDaysLeft = 0;

            Package package = new Package(
                NewId,
                NewName,
                NewPostDate,
                NewFromCity,
                NewToCity,
                NewStatus,
                NewPrice,
                NewDaysLeft
            );

            _mainModel.AddPackage(package);
            Packages.Add(package);
        }

        private void SaveEdit()
        {
            if (SelectedPackage == null)
                return;

            if (SelectedPackage.Price <= 0)
                return;

            if (SelectedPackage.Status == "kiszállítva" ||
                SelectedPackage.Status == "törölve")
            {
                SelectedPackage.DaysLeft = 0;
            }
        }

        private async void SaveToFile()
        {
            if (string.IsNullOrEmpty(SaveFilterStatus))
            {
                await _mainModel.SaveAsync();
            }
            else
            {
                var filtered = new List<Package>(
                    Packages.Where(p => p.Status == SaveFilterStatus)
                );

                await _mainModel.SaveAsync(filtered);
            }
        }

        private async void LoadFromFile()
        {
            Packages.Clear();
            var loaded = await _mainModel.LoadAsync();

            foreach (var package in loaded)
                Packages.Add(package);
        }
    }
}
