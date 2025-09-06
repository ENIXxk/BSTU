using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfAppL4_5.Repositories
{
    public interface IUserRepository
    {
        Task<UserSnapshot> GetUserProfileAsync(int userId);
        Task SaveUserProfileAsync(int userId, UserSnapshot user);
    }

}
