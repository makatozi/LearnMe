using LearnMe.RestMe.Models;

namespace LearnMe.RestMe.Repository
{
    public interface ITokenRepository
    {
        Token Authenticate(User user);
    }
}
