using CSharpFunctionalExtensions;
using DirectoryService.Application;
using DirectoryService.Contracts;
using DirectoryService.Domain.Departments;

namespace DirectoryService.Infrastructure.Postgres.DepartmentRepository;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly DirectoryServiceDbContext _dbContext;

    public DepartmentRepository(DirectoryServiceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Guid> AddAsyncDepartment(Department department, CancellationToken cancellationToken)
    {
        await _dbContext.Departments.AddAsync(department, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return department.Id.Value;
    }

    public async Task<Result<Department>> GetByIdAsync(Guid? departmentId, CancellationToken cancellationToken)
    {
        Result<Department> departmentResult;

        if (departmentId == Guid.Empty) // Если строка пуста - вернуть null, считая корнем
        {
            return null;
        }
          
        departmentResult = await _dbContext.Departments.FindAsync(departmentId, cancellationToken);
        return  departmentResult;
        

    }
}