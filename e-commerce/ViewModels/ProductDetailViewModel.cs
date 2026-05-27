using CommunityToolkit.Mvvm.ComponentModel;
using e_commerce.Model;
using e_commerce.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace e_commerce.ViewModels
{
    public partial class ProductDetailViewModel : ObservableObject
    {

        private readonly ProductDetailRepository _productDetailRepository = new();

        [ObservableProperty]
        private ObservableCollection<ProductDetail> productDetails = new(); 

        public ProductDetailViewModel() { }

        public async Task LoadProductDetailAsync()
        {
            ProductDetails = await _productDetailRepository.GetProductDetailsAsync();

        }

    }
}
