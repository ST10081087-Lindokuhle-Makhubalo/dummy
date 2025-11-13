using Azure;
using Azure.Data.Tables;
using Microsoft.AspNetCore.Mvc;
using ABC_RETAIL.Models;
using ABC_RETAIL.Services;
using Microsoft.AspNetCore.Http;

namespace ABC_RETAIL.Controllers
{
    public class ContractsController : Controller
    {
        private readonly TableService _tableService;
        private readonly BlobService _blobService;
        private const string TableName = "Contracts";
        private const string Partition = "Contract";

        public ContractsController(TableService tableService, BlobService blobService)
        {
            _tableService = tableService;
            _blobService = blobService;
        }

        // GET: Contracts
        public async Task<IActionResult> Index()
        {
            var client = _tableService.GetTableClient(TableName);
            var contracts = new List<Contract>();
            await foreach (var contract in client.QueryAsync<Contract>(c => c.PartitionKey == Partition))
            {
                contracts.Add(contract);
            }
            return View(contracts);
        }

        // GET: Contracts/Create
        public IActionResult Create() => View(new Contract());

        // POST: Contracts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contract model, IFormFile fileUpload)
        {
            model.PartitionKey = Partition;
            if (string.IsNullOrWhiteSpace(model.RowKey))
                model.RowKey = Guid.NewGuid().ToString();

            // ✅ Convert DateTime to UTC to avoid NotSupportedException
            model.StartDate = DateTime.SpecifyKind(model.StartDate, DateTimeKind.Utc);
            model.EndDate = DateTime.SpecifyKind(model.EndDate, DateTimeKind.Utc);

            if (!ModelState.IsValid)
                return View(model);

            // Upload file if provided
            if (fileUpload != null)
            {
                model.FileUrl = await _blobService.UploadImageAsync(fileUpload, "contract-files");
            }

            var client = _tableService.GetTableClient(TableName);
            await client.AddEntityAsync(model);

            return RedirectToAction(nameof(Index));
        }

        // GET: Contracts/Edit
        public async Task<IActionResult> Edit(string rowKey)
        {
            var client = _tableService.GetTableClient(TableName);
            try
            {
                var resp = await client.GetEntityAsync<Contract>(Partition, rowKey);
                return View(resp.Value);
            }
            catch (RequestFailedException)
            {
                return NotFound();
            }
        }

        // POST: Contracts/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string rowKey, Contract model, IFormFile fileUpload)
        {
            if (rowKey != model.RowKey)
                return NotFound();

            // ✅ Ensure dates are UTC
            model.StartDate = DateTime.SpecifyKind(model.StartDate, DateTimeKind.Utc);
            model.EndDate = DateTime.SpecifyKind(model.EndDate, DateTimeKind.Utc);

            if (!ModelState.IsValid)
                return View(model);

            // Replace file if uploaded
            if (fileUpload != null)
            {
                model.FileUrl = await _blobService.UploadImageAsync(fileUpload, "contract-files");
            }

            var client = _tableService.GetTableClient(TableName);
            await client.UpdateEntityAsync(model, ETag.All, TableUpdateMode.Replace);

            return RedirectToAction(nameof(Index));
        }

        // GET: Contracts/Details
        public async Task<IActionResult> Details(string rowKey)
        {
            var client = _tableService.GetTableClient(TableName);
            try
            {
                var resp = await client.GetEntityAsync<Contract>(Partition, rowKey);
                return View(resp.Value);
            }
            catch (RequestFailedException)
            {
                return NotFound();
            }
        }

        // GET: Contracts/Delete
        public async Task<IActionResult> Delete(string rowKey)
        {
            var client = _tableService.GetTableClient(TableName);
            try
            {
                var resp = await client.GetEntityAsync<Contract>(Partition, rowKey);
                return View(resp.Value);
            }
            catch (RequestFailedException)
            {
                return NotFound();
            }
        }

        // POST: Contracts/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string rowKey)
        {
            var client = _tableService.GetTableClient(TableName);
            await client.DeleteEntityAsync(Partition, rowKey);
            return RedirectToAction(nameof(Index));
        }
    }
}

