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
    public class BasketController(IServiceManger serviceManger):ControllerBase
    {
        // GetBasket
        [HttpGet]

        public async Task<ActionResult<BasketDTO>> GetBasket(string key)
        {
            var Basket  = await serviceManger.basketService.GetBasketAsync(key);
            return Ok(Basket);
        }
        [HttpPost]

        public async Task<ActionResult<BasketDTO>> CreateOrUpdateBasket(BasketDTO basketDTO)
        {
            var Basket = await serviceManger.basketService.CreateOrUpdateBasketAsync(basketDTO);
            return Ok(Basket);
        }
        [HttpDelete("{key}")]
        public async Task<ActionResult<bool>> DeletBasket(string key)
        {
            var res = await serviceManger.basketService.DeleteBasketAsync(key);
            return res;
        }

    }
}
