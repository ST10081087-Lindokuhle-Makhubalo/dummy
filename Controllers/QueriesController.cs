using Azure.Data.Tables;
using Microsoft.AspNetCore.Mvc;
using ABC_RETAIL.Models;
using System.Linq;

namespace ABC_RETAIL.Controllers
{
    public class QueriesController : Controller
    {
        private readonly TableClient _tableClient;

        public QueriesController(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("AzureStorage");
            string tableName = "Products";
            _tableClient = new TableClient(connectionString, tableName);
        }

        public IActionResult Index(string? nameFilter, double? minPrice, double? maxPrice, bool? inStock)
        {
            // Build OData filter for Azure Table query
            string filter = "";

            if (!string.IsNullOrEmpty(nameFilter))
                filter += $"substringof('{nameFilter}', Name)";

            if (minPrice.HasValue)
                filter += (filter == "" ? "" : " and ") + $"Price ge {minPrice.Value}";

            if (maxPrice.HasValue)
                filter += (filter == "" ? "" : " and ") + $"Price le {maxPrice.Value}";

            if (inStock.HasValue && inStock.Value)
                filter += (filter == "" ? "" : " and ") + "Stock gt 0";

            // Query products
            var products = string.IsNullOrEmpty(filter) ?
                           _tableClient.Query<Product>() :
                           _tableClient.Query<Product>(filter);

            // Save current filter values for the view
            ViewData["nameFilter"] = nameFilter ?? "";
            ViewData["minPrice"] = minPrice?.ToString() ?? "";
            ViewData["maxPrice"] = maxPrice?.ToString() ?? "";
            ViewData["inStock"] = inStock == true ? "true" : "false";

            return View(products.ToList());
        }
    }
}





