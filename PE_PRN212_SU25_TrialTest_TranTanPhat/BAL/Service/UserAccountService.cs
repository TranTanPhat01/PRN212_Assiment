using DAL.Models;
using DAL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Service
{
    public class UserAccountService
    {
        private readonly UserAccountRepository userAccountRepository;

        public UserAccountService()
        {
            userAccountRepository = new UserAccountRepository();
        }
        public bool ValidateUser(string email, string password)
        {
            var user = userAccountRepository.GetUserByEmail(email);
            if (user == null)
            {
                return false;
            }
            return user.Password.Equals(password);
        }
        public bool ValidateRole(string email)
        {
            var user = userAccountRepository.GetUserByEmail(email);
            if(user.Role == 4)
            {
                return false ;
            }
            return true;
        }

        public int GetUserRole(string email)
        {
            var user = userAccountRepository.GetUserByEmail(email);
            if (user == null)
            {
                throw new Exception("User not found");
            }
            return user.Role ?? 0;
        }
    }
}
