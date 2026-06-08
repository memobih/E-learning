namespace E_Learning.Application.Interfaces;

public interface ICurrentUser
{
    Guid? Id { get; }
    string? Role { get; }
    bool IsAdmin => Role == "Admin";
    bool IsManager => Role == "Manager";
    bool IsLearner => Role == "Learner";
}
