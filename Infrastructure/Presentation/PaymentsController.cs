using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.DataTransferObject.basketDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PaymentsController(IServiceManger serviceManger):ControllerBase
    {
        [HttpPost("{BasketId:alpha}")]

        public async Task<ActionResult<BasketDTO>> CreateOrUpdatePaymentIntent(string BasketId)
        {
            var Basket = await serviceManger.PaymentService.CreateOrUpdatePaymentAsync(BasketId);

            return Ok(Basket);

        }
    }
}
