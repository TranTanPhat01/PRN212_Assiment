using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public class ResearchProjectRepository
    {
        private readonly Su25researchDbContext _context;

        public ResearchProjectRepository()
        {
            _context = new Su25researchDbContext();
        }
        public List<ResearchProject> GetAllProjects()
        {
            return _context.ResearchProjects.Include(x=>x.LeadResearcher).ToList();
        }
        public List<ResearchProject> SearchByProjectTitle(string title)
        {
            return _context.ResearchProjects.Include(x=>x.LeadResearcher).Where(x=>x.ProjectTitle.Contains(title)).ToList();
        }
        public List<ResearchProject> SearchByResearchField(string field)
        {
            return _context.ResearchProjects.Include(x=>x.LeadResearcher).Where(x=>x.ResearchField.Contains(field)).ToList();
        }

        public void DeleteProject(int projectId)
        {
            var project = _context.ResearchProjects.Find(projectId);
            if (project != null)
            {
                _context.ResearchProjects.Remove(project);
                _context.SaveChanges();
            }
        }

        public void AddProject(ResearchProject researchProject)
        {
            if (researchProject != null)
            {
                _context.ResearchProjects.Add(researchProject);
                _context.SaveChanges();
            }
        }

        public void UpdateProject(ResearchProject researchProject)
        {
            if (researchProject != null)
            {
                _context.ResearchProjects.Update(researchProject);
                _context.SaveChanges();
            }
        }
    }
}
