using LABUTEN13.Commands;
using LABUTEN13.Models;
using LABUTEN13.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABUTEN13.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Product> Products { get; set; }

        private decimal totalLoss;
        public decimal TotalLoss
        {
            get => totalLoss;
            set
            {
                totalLoss = value;
                OnPropertyChanged(nameof(TotalLoss));
            }
        }

        public RelayCommand AddCommand { get; }
        public RelayCommand SaveCommand { get; }
        public RelayCommand LoadCommand { get; }
        public RelayCommand CalculateLossCommand { get; }

        public MainViewModel()
        {
            Products = new ObservableCollection<Product>();

            AddCommand = new RelayCommand(_ => Add());
            SaveCommand = new RelayCommand(_ => FileService.Save(Products.ToList()));
            LoadCommand = new RelayCommand(_ => Load());
            CalculateLossCommand = new RelayCommand(_ => Calculate());
        }

        private void Add()
        {
            Products.Add(new Product
            {
                Name = "Новый товар",
                Year = 2020,
                Quantity = 1,
                Manufacturer = "Test",
                Price = 100
            });
        }

        private void Load()
        {
            Products.Clear();
            foreach (var p in FileService.Load())
                Products.Add(p);
        }

        private void Calculate()
        {
            int year = System.DateTime.Now.Year;

            TotalLoss = Products
                .Where(p => year - p.Year > 5)
                .Sum(p => p.Price * p.Quantity);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
