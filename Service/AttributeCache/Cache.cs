using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.AttributeCache
{
    public class CacheAttribute:ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var Key = CreateKey(context.HttpContext.Request);

            ICacheService cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();

            var CacheValue = await cacheService.GetAsync(Key);

            if(CacheValue is not null)
            {
                context.Result = new ContentResult()
                {
                    Content = CacheValue,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };

                return;
            }

            var ExecutedContested = await next.Invoke();

            if(ExecutedContested.Result is OkObjectResult result)
            {
                await cacheService.SetAsync(Key,result.Value!,TimeSpan.FromSeconds(1));
            }


        }

        private string CreateKey(HttpRequest request)
        {
            StringBuilder Key = new StringBuilder();

            Key.Append(request.Path + '?');

            foreach(var item in request.Query.OrderBy(q => q.Key))
            {
                Key.Append($"{item.Key}={item.Value}$");
            }

            return Key.ToString();
        }
    }
}
