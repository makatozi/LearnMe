using LearnMe.DefineMe.Admin;
using LearnMe.HepMe;
using LearnMe.InformMe;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LearnMe.User_Controls
{
    public partial class ucAdmin : UserControl
    {
        private int? _SelectedProjectUpdateRowIndex = null;

        public ucAdmin()
        {
            InitializeComponent();
        }

        public void Initialise()
        {
            InitialiseControls();

            PopulateControls();

        }

        private void InitialiseControls()
        {
            InitialiseProjectGrid();
        }

        private void PopulateControls()
        {
            PopulateProjectGrid();
        }

        private void PopulateProjectGrid()
        {
            dgvProjects.Rows.Clear();
            List<Project> projectList = AdminIM.GetProjectList();
            if (projectList != null)
            {
                foreach (var myProject in projectList)
                {
                    int rowIndex = dgvProjects.Rows.Add();
                    dgvProjects.Rows[rowIndex].Cells["ProjectId"].Value = myProject.ProjectId;
                    dgvProjects.Rows[rowIndex].Cells["ProjectTitle"].Value = myProject.ProjectTitle;
                }
            }
        }


        private void InitialiseProjectGrid()
        {

            dgvProjects.Width = tbpProjects.Width - 5;
            dgvProjects.Height = tbpProjects.Height - 5;

            dgvProjects.Columns.Clear();
            dgvProjects.Rows.Clear();
            dgvProjects.Columns.Add("ProjectId", "Project Id");
            dgvProjects.Columns.Add("ProjectTitle", "Project Title");

            dgvProjects.Columns[0].Width = (int)(dgvProjects.Width * 0.1);
            dgvProjects.Columns[1].Width = (int)(dgvProjects.Width * 0.9);

            InitialiseDynamicProjectUpdateControls();
        }

        private void InitialiseDynamicProjectUpdateControls()
        {
            ValidateDynamicProjectUpdateControls(false);
        }



        private void ValidateDynamicProjectUpdateControls(bool p_isVisible, int? p_rowIndex = null, int columnIndex = 0)
        {
            var selectedColumn = dgvProjects.Columns[columnIndex];

            if (p_isVisible)
            {
                dyn_ProjectTitle.Top = dgvProjects.GetCellDisplayRectangle(dgvProjects.Rows[p_rowIndex.Value].Cells["ProjectTitle"].ColumnIndex,
                    p_rowIndex.Value, false).Top + dgvProjects.Top;
                dyn_ProjectTitle.Left = dgvProjects.GetCellDisplayRectangle(dgvProjects.Rows[p_rowIndex.Value].Cells["ProjectTitle"].ColumnIndex,
                        p_rowIndex.Value, false).Left + dgvProjects.Left;
                dyn_ProjectTitle.Width = dgvProjects.Columns["ProjectTitle"].Width;
                dyn_ProjectTitle.Height = dgvProjects.Rows[p_rowIndex.Value].Height;

            }
            dyn_ProjectTitle.Visible = p_isVisible;
            if (p_isVisible)
            {
                dyn_ProjectTitle.BringToFront();
            }

            switch (selectedColumn.Name)
            {
                case "ProjectName":
                    dyn_ProjectTitle.Focus();
                    dyn_ProjectTitle.Text = dgvProjects.Rows[p_rowIndex.Value].Cells["ProjectTitle"].Value == null
                        ? string.Empty
                        : dgvProjects.Rows[p_rowIndex.Value].Cells["ProjectTitle"].Value.ToString();
                    break;

            }
            _SelectedProjectUpdateRowIndex = p_rowIndex;

        }

        private void dgvProjects_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (_SelectedProjectUpdateRowIndex.HasValue)
            {
                CommitChangesToDynamicProjectUpdateControls();
            }
            int rowIndex = e.RowIndex;
            if (rowIndex < 0)
            {
                rowIndex = dgvProjects.Rows.Add();
            }

            ValidateDynamicProjectUpdateControls(true, rowIndex, e.ColumnIndex);
        }

        private void CommitChangesToDynamicProjectUpdateControls()
        {
            if (_SelectedProjectUpdateRowIndex == dgvProjects.Rows.Count - 1)
            {
                dgvProjects.Rows[_SelectedProjectUpdateRowIndex.Value].Cells["ProjectId"].Value = "TBD";
            }
            dgvProjects.Rows[_SelectedProjectUpdateRowIndex.Value].Cells["ProjectTitle"].Value = dyn_ProjectTitle.Text;
        }

        private void dyn_ProjectTitle_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    CommitChangesToDynamicProjectUpdateControls();
                    _SelectedProjectUpdateRowIndex = null;
                    ValidateDynamicProjectUpdateControls(false);
                    break;
                case Keys.Escape:
                    _SelectedProjectUpdateRowIndex = null;
                    ValidateDynamicProjectUpdateControls(false);
                    break;

            }
        }


        private void saveProjectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach(DataGridViewRow myRow in dgvProjects.Rows)
            {
                Project myProject = new Project()
                {
                    ProjectId = myRow.Cells["ProjectId"].Value.ToString() == "TBD"
                     ? null
                     : ConversionHelper.ObjToIntegerNullable(myRow.Cells["ProjectId"].Value),
                    ProjectTitle = myRow.Cells["ProjectTitle"].Value.ToString()
                };
                AdminIM.UpdateProject(myProject);
            }
            PopulateControls();
        }

        private void dgvProjects_KeyUp(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Delete)
            {
                if (dgvProjects.SelectedRows != null)
                {
                    dgvProjects.Rows.RemoveAt(dgvProjects.SelectedRows[0].Index);
                }
            }
        }
    }
}
