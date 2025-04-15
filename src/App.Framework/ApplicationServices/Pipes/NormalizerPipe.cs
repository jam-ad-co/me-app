using App.Framework.ApplicationServices.Pipeline;
using App.Framework.Validation;

namespace App.Framework.ApplicationServices.Pipes
{
    public class NormalizerPipe : Pipe
    {
        public override async Task<TResponse> InvokeAsync<TResponse>(IRequest<TResponse> request, PipelineContext context, CancellationToken cancellationToken = default)
        {
            if (request is IShouldNormalize requestNormalize)
                requestNormalize.Normalize();

            return await Next.InvokeAsync(request, context, cancellationToken);
        }
    }
}