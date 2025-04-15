namespace App.Framework.ApplicationServices.Pipeline
{
    public class ShortCircuitPipe : IPipe
    {
        public PipelineContext Context { get; set; }
        public IPipe Next { get; set; } = null;

        public Task<TResponse> InvokeAsync<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            throw new EndOfPipelineException();
        }
    }
}
