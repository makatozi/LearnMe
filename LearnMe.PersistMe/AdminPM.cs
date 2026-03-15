using LearnMe.DefineMe.Admin;
using LearnMe.HepMe;
using LearnMe.HepMe.Enumerations;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnMe.PersistMe
{
    public class AdminPM
    {
        public void UpdateProject(Project p_project)
        {
            if (p_project != null && p_project.ProjectId.HasValue)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("ProjectId", p_project.ProjectId));
                myParameters.Add(new SqlParameter("Title", p_project.ProjectTitle));

                DatabaseHelper.PerformProcedureCommand("Admin_Update_Project", myParameters, DataSourceEnum.LearnThis);

            }
        }


        public int? CreateProject(Project p_project)
        {
            if (p_project != null)
            {
                List<SqlParameter> myParameters = new List<SqlParameter>();

                myParameters.Add(new SqlParameter("Title", p_project.ProjectTitle));

                var myTable = DatabaseHelper.PerformProcedureQuery("Admin_Create_Project", myParameters, DataSourceEnum.LearnThis);
                if(myTable.Rows.Count > 0) 
                {
                   return ConversionHelper.ObjToIntegerNullable(myTable.Rows[0]); 
                }

            }
            return null;
        }


        public List<Project> GetProjectList()
        {
            List<Project> r_projectList = null;

            var myTableResult = DatabaseHelper.PerformProcedureQuery("Admin_Read_Project_List", null, DataSourceEnum.LearnThis);

            if (myTableResult != null && myTableResult.Rows.Count > 0)
            {
                r_projectList = new List<Project>();
                foreach (DataRow myDataRow in myTableResult.Rows)
                {
                    var myProject = new Project
                    {
                        ProjectId = ConversionHelper.ObjToInteger(myDataRow["ProjectId"]),
                        ProjectTitle = ConversionHelper.ObjToString(myDataRow["Title"]),
                    };

                    r_projectList.Add(myProject);
                };
            }
            return r_projectList;
        }

    }
}
