using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public class UserAccountRepository
    {
        private readonly Su25researchDbContext _context;

        public UserAccountRepository()
        {
            _context = new Su25researchDbContext();
        }
        public UserAccount GetUserByEmail(string email)
        {
            return _context.UserAccounts.FirstOrDefault(x => x.Email == email);
        }

    }
}
