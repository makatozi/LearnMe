using LearnMe.DefineMe.Admin;
using LearnMe.PersistMe;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.InformMe
{
    public class AdminIM
    {
        public static int? UpdateProject(Project p_project)
        {
            if (p_project.ProjectId.HasValue)
            {
                new AdminPM().UpdateProject(p_project);
            }
            else
            {
                return new AdminPM().CreateProject(p_project);

            }
            return null;
        }

        public static List<Project> GetProjectList()
        {
            return new AdminPM().GetProjectList();
        }
    }
}
