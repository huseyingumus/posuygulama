using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Pos.Application.DTOs; // CategoryDto, ProductDto

namespace Pos.App.ViewModels
{
    public class SaleViewModel : ObservableObject
    {
        private string? _searchText;
        public string? SearchText
        {
            get => _searchText;
            set => SetProperty(ref _searchText, value);
        }

        private CategoryDto? _selectedCategory;
        public CategoryDto? SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                if (SetProperty(ref _selectedCategory, value))
                {
                    OnPropertyChanged(nameof(SelectedCategoryName));
                    _ = LoadProductsAsync(value);
                }
            }
        }

        public string SelectedCategoryName => SelectedCategory?.Name ?? "Tümü";

        public ObservableCollection<CategoryDto> Categories { get; } = new();
        public ObservableCollection<ProductDto> Products { get; } = new();

        // ✅ Generator'a bağlı olmayan komutlar:
        public IAsyncRelayCommand LoadAsyncCommand { get; }
        public IRelayCommand<CategoryDto> SelectCategoryCommand { get; }
        public IRelayCommand<ProductDto> AddProductCommand { get; }

        public SaleViewModel()
        {
            LoadAsyncCommand = new AsyncRelayCommand(LoadAsync);
            SelectCategoryCommand = new RelayCommand<CategoryDto>(SelectCategory);
            AddProductCommand = new RelayCommand<ProductDto>(AddProduct);

            // ilk açılış
            LoadAsyncCommand.Execute(null);
        }

        private async Task LoadAsync()
        {
            await Task.Delay(10);

            Categories.Clear();

            // CategoryDto imzan sende muhtemelen: (Guid id, string name, int sort)
            var catFood = new CategoryDto(Guid.NewGuid(), "Ana Yemekler", 1);
            var catDrink = new CategoryDto(Guid.NewGuid(), "İçecekler", 2);

            Categories.Add(catFood);
            Categories.Add(catDrink);

            SelectedCategory = Categories.FirstOrDefault();
        }

        private async Task LoadProductsAsync(CategoryDto? category)
        {
            await Task.Delay(10);

            Products.Clear();

            // ✅ ProductDto ctor'ına SENİN hata mesajındaki imzaya göre doldurduk:
            // ProductDto(Guid id, Guid categoryId, string name, decimal price, decimal vatRate, string? barcode, string? imageUrl)

            if (category is null)
                return;

            if (category.Name == "Ana Yemekler")
            {
                Products.Add(new ProductDto(Guid.NewGuid(), category.Id, "Köfte", 250m, 10m, "1000001", "https://picsum.photos/300/200?1"));
                Products.Add(new ProductDto(Guid.NewGuid(), category.Id, "Döner", 220m, 10m, "1000002", "https://picsum.photos/300/200?2"));
            }
            else if (category.Name == "İçecekler")
            {
                Products.Add(new ProductDto(Guid.NewGuid(), category.Id, "Kola", 60m, 10m, "2000001", "https://picsum.photos/300/200?3"));
                Products.Add(new ProductDto(Guid.NewGuid(), category.Id, "Ayran", 35m, 10m, "2000002", "https://picsum.photos/300/200?4"));
            }
        }

        private void SelectCategory(CategoryDto? category)
        {
            if (category is null) return;
            SelectedCategory = category;
        }

        private void AddProduct(ProductDto? product)
        {
            if (product is null) return;

            // TODO: Sepete ekleme (CartPanel ile bağlayacağız)
        }
    }
}
