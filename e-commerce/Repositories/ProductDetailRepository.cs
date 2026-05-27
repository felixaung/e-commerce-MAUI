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
    public class ProductDetailRepository
    {

        public async Task<ObservableCollection<ProductDetail>> GetProductDetailsAsync()
        {
            using var stream = await FileSystem.OpenAppPackageFileAsync("ProductDetail.json");
            using var reader = new StreamReader(stream);

            var json = await reader.ReadToEndAsync();

            var productDetails = JsonSerializer.Deserialize<List<ProductDetail>>(json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            return new ObservableCollection<ProductDetail>(productDetails ?? []);
        }
    }
}
