using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public class ResearcherRepository
    {
        private readonly Su25researchDbContext _context;

        public ResearcherRepository()
        {
            _context = new Su25researchDbContext();
        }

        public List<Researcher> GetAllResearcher()
        {
            return _context.Researchers.ToList();
        }
    }
}
