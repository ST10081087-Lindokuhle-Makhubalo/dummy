using Azure;
using Azure.Data.Tables;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ABC_RETAIL.Models;
using ABC_RETAIL.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ABC_RETAIL.Controllers
{
    public class ProductsController : Controller
    {
        private readonly TableService _tableService;
        private readonly BlobService _blobService;
        private const string TableName = "Products";
        private const string Partition = "ProductPartition";

        public ProductsController(TableService tableService, BlobService blobService)
        {
            _tableService = tableService;
            _blobService = blobService;
        }

        // GET: Products
        public async Task<IActionResult> Index()
        {
            var client = _tableService.GetTableClient(TableName);
            var products = new List<Product>();
            await foreach (var p in client.QueryAsync<Product>(x => x.PartitionKey == Partition))
            {
                products.Add(p);
            }
            return View(products);
        }

        // GET: Products/Create
        public IActionResult Create() => View();

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product model, IFormFile imageFile)
        {
            model.PartitionKey = Partition;
            if (string.IsNullOrWhiteSpace(model.RowKey))
                model.RowKey = Guid.NewGuid().ToString();

            if (!ModelState.IsValid) return View(model);

            if (imageFile != null && imageFile.Length > 0)
            {
                model.ImageUrl = await _blobService.UploadImageAsync(imageFile, "product-images");
            }

            var client = _tableService.GetTableClient(TableName);
            await client.AddEntityAsync(model);

            return RedirectToAction(nameof(Index));
        }

        // GET: Products/Edit
        public async Task<IActionResult> Edit(string pk, string rk)
        {
            if (string.IsNullOrEmpty(pk) || string.IsNullOrEmpty(rk))
                return NotFound();

            var client = _tableService.GetTableClient(TableName);
            try
            {
                var resp = await client.GetEntityAsync<Product>(pk, rk);
                return View(resp.Value);
            }
            catch (RequestFailedException)
            {
                return NotFound();
            }
        }

        // POST: Products/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Product model, IFormFile imageFile)
        {
            model.PartitionKey = Partition;

            if (!ModelState.IsValid) return View(model);

            if (imageFile != null && imageFile.Length > 0)
            {
                model.ImageUrl = await _blobService.UploadImageAsync(imageFile, "product-images");
            }

            var client = _tableService.GetTableClient(TableName);

            try
            {
                await client.UpdateEntityAsync(model, ETag.All, TableUpdateMode.Replace);
            }
            catch (RequestFailedException)
            {
                ModelState.AddModelError("", "Error updating product. Please try again.");
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Products/Delete
        public async Task<IActionResult> Delete(string pk, string rk)
        {
            if (string.IsNullOrEmpty(pk) || string.IsNullOrEmpty(rk))
                return NotFound();

            var client = _tableService.GetTableClient(TableName);
            try
            {
                var resp = await client.GetEntityAsync<Product>(pk, rk);
                return View(resp.Value);
            }
            catch (RequestFailedException)
            {
                return NotFound();
            }
        }

        // POST: Products/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string pk, string rk)
        {
            if (string.IsNullOrEmpty(pk) || string.IsNullOrEmpty(rk))
                return NotFound();

            var client = _tableService.GetTableClient(TableName);
            try
            {
                await client.DeleteEntityAsync(pk, rk);
            }
            catch (RequestFailedException)
            {
                TempData["Error"] = "Failed to delete product. Try again.";
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
