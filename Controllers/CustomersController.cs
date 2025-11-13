using Azure;
using Azure.Data.Tables;
using Microsoft.AspNetCore.Mvc;
using ABC_RETAIL.Models;
using ABC_RETAIL.Services;

namespace ABC_RETAIL.Controllers
{
    public class CustomersController : Controller
    {
        private readonly TableService _tableService;
        private const string TableName = "customers";
        private const string Partition = "Customer";

        public CustomersController(TableService tableService)
        {
            _tableService = tableService;
        }

        // GET: /Customers
        public async Task<IActionResult> Index()
        {
            var client = _tableService.GetTableClient(TableName);
            var list = new List<Customer>();
            await foreach (var c in client.QueryAsync<Customer>(x => x.PartitionKey == Partition))
            {
                list.Add(c);
            }
            return View(list);
        }

        // GET: /Customers/Create
        public IActionResult Create() => View(new Customer());

        // POST: /Customers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer model)
        {
            model.PartitionKey = Partition;
            if (string.IsNullOrWhiteSpace(model.RowKey))
                model.RowKey = Guid.NewGuid().ToString();

            if (!ModelState.IsValid) return View(model);

            var client = _tableService.GetTableClient(TableName);
            await client.AddEntityAsync(model);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Customers/Edit
        public async Task<IActionResult> Edit(string pk, string rk)
        {
            var client = _tableService.GetTableClient(TableName);
            try
            {
                var resp = await client.GetEntityAsync<Customer>(pk, rk);
                return View(resp.Value);
            }
            catch (RequestFailedException)
            {
                return NotFound();
            }
        }

        // POST: /Customers/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Customer model)
        {
            if (!ModelState.IsValid) return View(model);

            var client = _tableService.GetTableClient(TableName);
            await client.UpdateEntityAsync(model, ETag.All, TableUpdateMode.Replace);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Customers/Delete
        public async Task<IActionResult> Delete(string pk, string rk)
        {
            var client = _tableService.GetTableClient(TableName);
            try
            {
                var resp = await client.GetEntityAsync<Customer>(pk, rk);
                return View(resp.Value);
            }
            catch (RequestFailedException)
            {
                return NotFound();
            }
        }

        // POST: /Customers/Delete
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
                TempData["Error"] = "Failed to delete customer. Try again.";
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
