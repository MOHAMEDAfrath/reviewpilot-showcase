using System;
using System.Data;
using System.Web;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using SchoolWebFormsVS;


namespace SchoolWebFormsVS
{
    public partial class Courses : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        private void BindGrid()
        {
            try
            {
                var dt = DBHelper.ExecuteSelect("SELECT CourseId, Title, Credits FROM Courses");
                gvCourses.DataSource = dt;
                gvCourses.DataBind();
            }
            catch (Exception ex)
            {
                ShowError("Error loading courses: " + ex.Message);
            }
        }

        protected void btnAddCourse_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    string title = txtTitle.Text.Trim();
                    int credits = int.Parse(txtCredits.Text.Trim());

                    string sql = "INSERT INTO Courses (Title, Credits) VALUES (@title, @credits)";
                    int result = DBHelper.ExecuteNonQuery(sql,
                        new SqlParameter("@title", title),
                        new SqlParameter("@credits", credits)
                    );

                    if (result > 0)
                    {
                        txtTitle.Text = txtCredits.Text = "";
                        BindGrid();
                        ShowSuccess("Course added successfully!");
                    }
                }
                catch (Exception ex)
                {
                    ShowError("Error adding course: " + ex.Message);
                }
            }
        }

        protected void gvCourses_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvCourses.EditIndex = e.NewEditIndex;
            BindGrid();
        }

        protected void gvCourses_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvCourses.EditIndex = -1;
            BindGrid();
        }

        protected void gvCourses_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(gvCourses.DataKeys[e.RowIndex].Value);
                GridViewRow row = gvCourses.Rows[e.RowIndex];

                string title = ((TextBox)row.Cells[1].Controls[0]).Text.Trim();
                int credits = int.Parse(((TextBox)row.Cells[2].Controls[0]).Text.Trim());

                string sql = "UPDATE Courses SET Title=@title, Credits=@credits WHERE CourseId=@id";
                int result = DBHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@title", title),
                    new SqlParameter("@credits", credits),
                    new SqlParameter("@id", id)
                );

                if (result > 0)
                {
                    gvCourses.EditIndex = -1;
                    BindGrid();
                    ShowSuccess("Course updated successfully!");
                }
            }
            catch (Exception ex)
            {
                ShowError("Error updating course: " + ex.Message);
            }
        }

        protected void gvCourses_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(gvCourses.DataKeys[e.RowIndex].Value);
                int result = DBHelper.ExecuteNonQuery("DELETE FROM Courses WHERE CourseId=@id",
                    new SqlParameter("@id", id));

                if (result > 0)
                {
                    BindGrid();
                    ShowSuccess("Course deleted successfully!");
                }
            }
            catch (Exception ex)
            {
                ShowError("Error deleting course: " + ex.Message);
            }
        }

        private void ShowError(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "showError",
                $"alert('Error: {HttpUtility.JavaScriptStringEncode(message)}');", true);
        }

        private void ShowSuccess(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "showSuccess",
                $"alert('Success: {HttpUtility.JavaScriptStringEncode(message)}');", true);
        }
    }
}