using DAL.Models;
using DAL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Service
{
    public class ResearchProjectService
    {
        private readonly ResearchProjectRepository researchProjectRepository;

        public ResearchProjectService()
        {
            researchProjectRepository = new ResearchProjectRepository();
        }
        public List<ResearchProject> GetAllByProjects()
        {
            return researchProjectRepository.GetAllProjects();
        }
        public List<ResearchProject> SearchByProjectTitle(string title)
        {
            return researchProjectRepository.SearchByProjectTitle(title);
        }
        public List<ResearchProject> SearchByResearchField(string field)
        {
            return researchProjectRepository.SearchByResearchField(field);
        }

        public bool isExistedProjectId(string projectId)
        {
            try
            {
                var projects = researchProjectRepository.GetAllProjects();
                int projectIdInt = int.Parse(projectId);
                return projects.Any(p => p.ProjectId == projectIdInt);
            }
            catch
            {
                return false;
            }
        }

        public void DeleteProject(int projectId)
        {
            researchProjectRepository.DeleteProject(projectId);
        }

        public void AddProject(ResearchProject project)
        {
            if (project != null)
            {
                researchProjectRepository.AddProject(project);
            }
            else
            {
                throw new ArgumentNullException(nameof(project), "Project cannot be null");
            }
        }

        public void UpdateProject(ResearchProject project)
        {
            if (project != null)
            {
                researchProjectRepository.UpdateProject(project);
            }
            else
            {
                throw new ArgumentNullException(nameof(project), "Project cannot be null");
            }
        }
    }
}
