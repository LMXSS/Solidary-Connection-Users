namespace Users.Domain.Accounts;

public interface ITokenGenerator
{
    AccessToken Generate(User user);
}
