using CommunityToolkit.Mvvm.ComponentModel;
using e_commerce.Model;
using e_commerce.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace e_commerce.ViewModels
{
    public partial class ProductViewModel : ObservableObject
    {
        private readonly ProductRepository _repository = new();

        [ObservableProperty]
        private ObservableCollection<Product> products = new();

        public ProductViewModel()
        {
            //OpenProductDetailsCommand = new Command<Product>(async product => await OpenProductDetailsAsync(product));
        }

        public ICommand OpenProductDetailsCommand { get; }

        public async Task LoadProductsAsync()
        {

            Products = await _repository.GetProductsAsync();
        }

        //private async Task OpenProductDetailsAsync(Product? product)
        //{
        //    if (product is null || product.Id <= 0)
        //    {
        //        return;
        //    }

        //    await Shell.Current.GoToAsync($"product-details?productId={product.Id}");
        //}
    }
}
