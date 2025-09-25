using Double_V_Partner_Facturacion.DTOs.Invoice;
using Double_V_Partner_Facturacion.IRepositories.Invoice;
using Microsoft.AspNetCore.Mvc;

namespace Double_V_Partner_Facturacion.Controllers.InvoiceController
{
    [ApiController]
    [Route("Api/[Controller]")]
    public class InvoiceController : ControllerBase
    {
        private readonly IInvoiceRepository invoiceRepository;

        public InvoiceController(IInvoiceRepository invoiceRepository)
        {
            this.invoiceRepository = invoiceRepository;
        }

        [HttpGet]
        [Route("GetInvoices")]
        public async Task<IActionResult> GetInvoices()
        {
            var response = await invoiceRepository.GetInvoicesAsync();
            return Ok(response);
        }

        [HttpPost]
        [Route("CreateInvoice")]
        public async Task<IActionResult> CreateInvoice([FromBody] CreateInvoiceRequestDTO createInvoice) {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await invoiceRepository.CreateInvoiceAsync(createInvoice);
            return Ok();
        }
    }
}
