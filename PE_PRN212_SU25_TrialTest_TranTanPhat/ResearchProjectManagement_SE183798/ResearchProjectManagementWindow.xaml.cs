using BAL.Service;
using DAL.Models;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ResearchProjectManagement_SE183798
{
    /// <summary>
    /// Interaction logic for ResearchProjectManagementWindow.xaml
    /// </summary>
    public partial class ResearchProjectManagementWindow : Window
    {
        private readonly ResearchProjectService researchProjectService;
        private readonly int _role;
        public ResearchProjectManagementWindow(int role)
        {
            InitializeComponent();
            researchProjectService = new ResearchProjectService();
            _role = role;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e) { 
            if (_role == 2)
            {
                btnDelete.IsEnabled = false;
            }
            if(_role == 3)
            {
                btnDelete.IsEnabled = false;
                btnAdd.IsEnabled = false;
                btnUpdate.IsEnabled = false;
            }
            LoadResearcher();
            LoadResearchProject();
        }
        private void LoadResearchProject()
        {
            dgvDisplay.ItemsSource = researchProjectService.GetAllByProjects();
        }
        private void LoadResearcher()
        {
            cbxResearcher.ItemsSource = new ResearcherService().GetAllResearcher();
            cbxResearcher.DisplayMemberPath = "FullName";
            cbxResearcher.SelectedValuePath = "ResearcherId";
        }
       
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var project = dgvDisplay.SelectedItem as DAL.Models.ResearchProject;

            if (project != null)
            {
                MessageBoxResult result = MessageBox.Show($"Are you sure you want to delete the project '{project.ProjectTitle}'?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    researchProjectService.DeleteProject(project.ProjectId);
                    LoadResearchProject();
                    MessageBox.Show("Project deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Please select a project to delete.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            string projectId = txtProjecId.Text.Trim();
            string projectTitle = txtProjectTitle.Text.Trim();
            string researchField = txtResearchField.Text.Trim();
            DateTime startDate = dpkStartDate.SelectedDate ?? DateTime.Now;
            DateTime endDate = dpkEndDate.SelectedDate ?? DateTime.Now;
            var selectedResearcher = cbxResearcher.SelectedItem;
            string budget = txtBudget.Text.Trim();

            if (!System.Text.RegularExpressions.Regex.IsMatch(projectId, @"^[1-9]\d*$"))
            {
                MessageBox.Show("Project ID must be a positive number (e.g. 123).", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (researchProjectService.isExistedProjectId(projectId))
            {
                MessageBox.Show("Project ID already exists. Please enter a unique Project ID.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (string.IsNullOrEmpty(projectTitle) || string.IsNullOrEmpty(researchField) || selectedResearcher == null || string.IsNullOrEmpty(budget))
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!decimal.TryParse(budget, out decimal parsedBudget))
            {
                MessageBox.Show("Please enter a valid budget.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (parsedBudget <= 0)
            {
                MessageBox.Show("Budget must be greater than 0.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }


            if (startDate > endDate)
            {
                MessageBox.Show("Start date cannot be later than end date.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (projectTitle.Length < 5 || projectTitle.Length > 100
               || !char.IsUpper(projectTitle[0])
               || Regex.IsMatch(projectTitle, @"[^a-zA-Z0-9\s]"))
            {
                MessageBox.Show("Project title must be between 5 and 100 characters, start with an uppercase letter, and must not contain special characters.",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            ResearchProject newProject = new ResearchProject
            {
                ProjectId = int.Parse(projectId),
                ProjectTitle = projectTitle,
                ResearchField = researchField,
                StartDate = DateOnly.FromDateTime(startDate),
                EndDate = DateOnly.FromDateTime(endDate),
                LeadResearcherId = (selectedResearcher as DAL.Models.Researcher).ResearcherId,
                Budget = parsedBudget
            };

            researchProjectService.AddProject(newProject);
            LoadResearchProject();
            MessageBox.Show("Project added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            string projectId = txtProjecId.Text.Trim();
            string projectTitle = txtProjectTitle.Text.Trim();
            string researchField = txtResearchField.Text.Trim();
            DateTime startDate = dpkStartDate.SelectedDate ?? DateTime.Now;
            DateTime endDate = dpkEndDate.SelectedDate ?? DateTime.Now;
            var selectedResearcher = cbxResearcher.SelectedItem;
            string budget = txtBudget.Text.Trim();

            var selectedProject = dgvDisplay.SelectedItem as DAL.Models.ResearchProject;

            if (selectedProject == null)
            {
                MessageBox.Show("Please select a project from the table.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Nếu người dùng cố ý đổi Project ID
            if (selectedProject.ProjectId.ToString() != projectId)
            {
                MessageBox.Show("You cannot change the Project ID. Please keep the original ID.", "Invalid Action", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtProjecId.Text = selectedProject.ProjectId.ToString(); // reset lại
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(projectId, @"^[1-9]\d*$"))
            {
                MessageBox.Show("Project ID must be a positive number (e.g. 123).", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (string.IsNullOrEmpty(projectTitle) || string.IsNullOrEmpty(researchField) || selectedResearcher == null || string.IsNullOrEmpty(budget))
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!decimal.TryParse(budget, out decimal parsedBudget))
            {
                MessageBox.Show("Please enter a valid budget.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (parsedBudget < 0)
            {
                MessageBox.Show("Budget must be a positive number.", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (startDate > endDate)
            {
                MessageBox.Show("Start date cannot be later than end date.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (projectTitle.Length < 5 || projectTitle.Length > 100
                        || !char.IsUpper(projectTitle[0])
                        || Regex.IsMatch(projectTitle, @"[^a-zA-Z0-9\s]"))
            {
                MessageBox.Show("Project title must be between 5 and 100 characters, start with an uppercase letter, and must not contain special characters.",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (selectedProject != null)
            {
                selectedProject.ProjectTitle = projectTitle;
                selectedProject.ResearchField = researchField;
                selectedProject.StartDate = DateOnly.FromDateTime(startDate);
                selectedProject.EndDate = DateOnly.FromDateTime(endDate);
                selectedProject.LeadResearcherId = (selectedResearcher as DAL.Models.Researcher).ResearcherId;
                selectedProject.Budget = parsedBudget;
                researchProjectService.UpdateProject(selectedProject);
                LoadResearchProject();
            }
            MessageBox.Show("Project updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

        }

        private void dgvDisplay_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
        {
            if (dgvDisplay.SelectedItem is DAL.Models.ResearchProject selectedProject)
            {
                dpkStartDate.SelectedDate = selectedProject.StartDate.ToDateTime(new TimeOnly(0, 0));
                dpkEndDate.SelectedDate = selectedProject.EndDate.ToDateTime(new TimeOnly(0, 0));
                cbxResearcher.SelectedValue = selectedProject.LeadResearcherId;
            }
        }

        private void btnSearchByProjectTitle_Click_1(object sender, RoutedEventArgs e)
        {
            string title = txtProjectTitleSearching.Text;
            if (title.IsNullOrEmpty())
            {
                dgvDisplay.ItemsSource = researchProjectService.GetAllByProjects();
            }
            else
            {
                dgvDisplay.ItemsSource = researchProjectService.SearchByProjectTitle(title);
            }
        }

        private void btnSearchByResearchField_Click_1(object sender, RoutedEventArgs e)
        {
            string field = txtResearchFieldSearching.Text;
            if (field.IsNullOrEmpty())
            {
                dgvDisplay.ItemsSource = researchProjectService.GetAllByProjects();
            }
            else
            {
                dgvDisplay.ItemsSource = researchProjectService.SearchByResearchField(field);
            }
        }
    }
    
}
