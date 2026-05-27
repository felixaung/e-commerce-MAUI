using e_commerce.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace e_commerce.Repositories
{
    public class ProductRepository
    {
        public async Task<ObservableCollection<Product>> GetProductsAsync()
        {
            using var stream = await FileSystem.OpenAppPackageFileAsync("Product.json");
            using var reader = new StreamReader(stream);

            var json = await reader.ReadToEndAsync();

            var products = JsonSerializer.Deserialize<List<Product>>(json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            return new ObservableCollection<Product>(products ?? []);
        }
    }
}
