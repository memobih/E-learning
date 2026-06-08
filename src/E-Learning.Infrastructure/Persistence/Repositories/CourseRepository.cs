using E_Learning.Domain.Entities;
using E_Learning.Domain.Repositories;

namespace E_Learning.Infrastructure.Persistence.Repositories;

public class CourseRepository : Repository<Course>, ICourseRepository
{
    public CourseRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }
}
