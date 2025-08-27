using DAL.Models;
using DAL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Service
{
    public class ResearcherService
    {
        private readonly ResearcherRepository researcherRepository;

        public ResearcherService()
        {
           researcherRepository = new ResearcherRepository();
        }
        public List<Researcher> GetAllResearcher()
        {
            return researcherRepository.GetAllResearcher();
        }
    }
}
