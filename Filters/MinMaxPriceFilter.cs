public class MinMaxPriceFilter : IEndpointFilter
{
  public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
  {
    var query = context.HttpContext.Request.Query;

    if (int.TryParse(query["minPrice"], out int minPrice)
        && int.TryParse(query["maxPrice"], out int maxPrice)
        && minPrice > maxPrice)
    {
      context.Arguments[3] = (int?)maxPrice;
      context.Arguments[4] = (int?)minPrice;
    }

    return await next(context);
  }
}