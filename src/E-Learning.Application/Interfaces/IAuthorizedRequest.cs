namespace E_Learning.Application.Interfaces;

public interface IAuthorizedRequest
{
    string[] AllowedRoles { get; }
}
