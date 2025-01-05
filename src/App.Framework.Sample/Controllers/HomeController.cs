using App.Framework.Sample.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace App.Framework.Sample.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HomeController : ControllerBase
    {
        private readonly SampleDbContext sampleDbContext;

        public HomeController(SampleDbContext sampleDbContext)
        {
            this.sampleDbContext = sampleDbContext;
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] TodoCreateModel model, CancellationToken cancellationToken) 
        {
            var transaction = sampleDbContext.Database.BeginTransaction();

            try
            {
                var todo = new Todo()
                {
                    Title = model.Title,
                    Description = model.Description
                };

                todo.RaiseDomainEvent(new TodoCreatedEvent()
                {
                    Title = todo.Title
                });

                await sampleDbContext.Todos.AddAsync(todo, cancellationToken);
                await sampleDbContext.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            }
            catch (Exception)
            {

                await transaction.RollbackAsync(cancellationToken);
            }

            
            return Ok(model);
        }
    }

    public class TodoCreateModel
    {
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
