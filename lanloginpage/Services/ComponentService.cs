using lanloginpage.Models;
using lanloginpage.Repositories;
using System;
using System.Collections.Generic;

namespace lanloginpage.Services
{
    public class ComponentService
    {
        private readonly ComponentRepository _compRepo = new ComponentRepository();
        private readonly ProjectRepository _projRepo = new ProjectRepository();

        public List<Component> LoadAllComponents() => _compRepo.GetAll();

        public List<Component> FindComponents(string criteria) => _compRepo.Search(criteria);

        public bool RegisterComponent(Component comp, out string validationMessage)
        {
            if (string.IsNullOrWhiteSpace(comp.ComponentCode))
            {
                validationMessage = "Component Code is strictly mandatory and cannot be left blank.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(comp.ComponentName))
            {
                validationMessage = "Component Title cannot be left blank.";
                return false;
            }
            if (comp.Rate < 0)
            {
                validationMessage = "Financial purchase rate metrics cannot represent negative variables.";
                return false;
            }

            validationMessage = "Success";
            return _compRepo.Add(comp);
        }

        public bool ModifyComponent(Component comp, out string validationMessage)
        {
            if (comp.ComponentID <= 0)
            {
                validationMessage = "Invalid Component Target Identifier provided for lookup update.";
                return false;
            }
            validationMessage = "Success";
            return _compRepo.Update(comp);
        }

        public bool TerminateComponent(int id) => _compRepo.Delete(id);

        public List<Project> LoadAllProjects() => _projRepo.GetAll();

        public List<Project> SearchProjects(string name, string number) => _projRepo.Search(name, number);

        public bool ProvisionNewProject(Project proj)
        {
            if (string.IsNullOrWhiteSpace(proj.ProjectNumber) || string.IsNullOrWhiteSpace(proj.ProjectName))
                return false;
            return _projRepo.Add(proj);
        }
    }
}