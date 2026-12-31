using System.Globalization;
using Common.Domain.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Common.API.Results;

internal sealed class ThrottledObjectResult(ThrottledError error) : ObjectResult(ProblemDetailsFactory.Create(error))
{
    public override void OnFormatting(ActionContext context)
    {
        base.OnFormatting(context);

        context.HttpContext.Response.Headers.RetryAfter =
            ((int)Math.Ceiling(error.RetryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
    }
}
