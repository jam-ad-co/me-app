using App.Framework.ApplicationServices.Pipeline;
using App.Framework.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace App.Framework.ApplicationServices.Pipes
{
    public class ValidationPipe : Pipe
    {
        private readonly IServiceProvider _serviceProvider;

        public ValidationPipe(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public override async Task<TResponse> InvokeAsync<TResponse>(IRequest<TResponse> request, PipelineContext context, CancellationToken cancellationToken = default)
        {
            var validationResult = new ValidationResult();

            if (request is IShouldValidate validatable)
                validationResult.AddErrors(validatable.Validate(cancellationToken).Errors.ToArray());

            var validators = _serviceProvider.GetServices<IValidator>();
            if (validators.Any()) 
            {
                foreach (var validator in validators)
                {
                    validationResult.AddErrors(validator.ValidateAsync(request, cancellationToken).Result.Errors.ToArray());
                }
            }

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult);

            return await Next.InvokeAsync(request, context, cancellationToken);
        }
    }
}