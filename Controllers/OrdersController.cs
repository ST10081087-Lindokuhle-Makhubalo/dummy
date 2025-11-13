using Azure;
using Azure.Data.Tables;
using Microsoft.AspNetCore.Mvc;
using ABC_RETAIL.Models;
using ABC_RETAIL.Services;

namespace ABC_RETAIL.Controllers
{
    public class OrdersController : Controller
    {
        private readonly TableService _tableService;
        private readonly QueueService _queueService;

        private const string TableName = "orders";
        private const string Partition = "Order";
        private const string QueueName = "order-queue";

        public OrdersController(TableService tableService, QueueService queueService)
        {
            _tableService = tableService;
            _queueService = queueService;
        }

        // GET: /Orders
        public async Task<IActionResult> Index()
        {
            var client = _tableService.GetTableClient(TableName);
            var list = new List<Order>();
            await foreach (var order in client.QueryAsync<Order>(x => x.PartitionKey == Partition))
            {
                list.Add(order);
            }
            return View(list);
        }

        // GET: /Orders/Create
        public IActionResult Create() => View(new Order());

        // POST: /Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Order model)
        {
            model.PartitionKey = Partition;
            if (string.IsNullOrWhiteSpace(model.RowKey))
                model.RowKey = Guid.NewGuid().ToString();

            if (!ModelState.IsValid) return View(model);

            var client = _tableService.GetTableClient(TableName);
            await client.AddEntityAsync(model);

            // Send message to queue
            await _queueService.SendMessageAsync(QueueName, $"Order placed: {model.ProductName} x {model.Quantity} for {model.CustomerName}");

            return RedirectToAction(nameof(Index));
        }

        // GET: /Orders/Delete
        public async Task<IActionResult> Delete(string pk, string rk)
        {
            if (string.IsNullOrEmpty(pk) || string.IsNullOrEmpty(rk))
                return NotFound();

            var client = _tableService.GetTableClient(TableName);
            try
            {
                var resp = await client.GetEntityAsync<Order>(pk, rk);
                return View(resp.Value);
            }
            catch (RequestFailedException)
            {
                return NotFound();
            }
        }

        // POST: /Orders/Delete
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
                TempData["Error"] = "Failed to delete order. Try again.";
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
