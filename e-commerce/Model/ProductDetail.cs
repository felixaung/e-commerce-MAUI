using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace e_commerce.Model
{
    public class ProductDetail
    {

        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;

        public float Rating { get; set; }

        [JsonPropertyName("review_count")]
        public  int ReviewCount { get; set; }

        public string Material { get; set; } = string.Empty;
        public string Weight {get; set; } = string.Empty;
        public string Fit {  get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;

        [JsonPropertyName("care_instructions")]
        public string CareInstructions { get; set; } = string.Empty;

        public string Image { get; set; } = string.Empty;
    }
}
