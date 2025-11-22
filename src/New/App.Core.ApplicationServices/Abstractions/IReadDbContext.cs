using App.Core.ApplicationServices.Common.Banks.DTOs;
using Microsoft.EntityFrameworkCore;

namespace App.Core.ApplicationServices.Abstractions
{
    public interface IReadDbContext
    {
        DbSet<BankReadModel> Banks { get; set; }
    }
}
