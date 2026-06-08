using E_Learning.Domain.Entities;
using E_Learning.Domain.Repositories;

namespace E_Learning.Infrastructure.Persistence.Repositories;

public class LearnerRepository : Repository<Learner>, ILearnerRepository
{
    public LearnerRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }
}
