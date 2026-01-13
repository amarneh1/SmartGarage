using Microsoft.EntityFrameworkCore;
using SmartGarage.Domain.Customers;
using SmartGarage.Domain.Customers.Vehicles;
using SmartGarage.Domain.Employees;
using SmartGarage.Domain.Identity;
using SmartGarage.Domain.RepairTasks.Parts;
using SmartGarage.Domain.WorkOrders.Billing;
using SmartGarage.Domain.WorkOrders;

namespace SmartGarage.Application.Common.Interfaces;
public interface IAppDbContext
{
    public DbSet<Customer> Customers { get; }
    public DbSet<Part> Parts { get; }
    public DbSet<RepairTask> RepairTasks { get; }
    public DbSet<Vehicle> Vehicles { get; }
    public DbSet<WorkOrder> WorkOrders { get; }
    public DbSet<Employee> Employees { get; }
    public DbSet<Invoice> Invoices { get; }
    public DbSet<RefreshToken> RefreshTokens { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}