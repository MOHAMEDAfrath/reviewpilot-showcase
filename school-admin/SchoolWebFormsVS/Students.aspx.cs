using System;
using System.Data;
using System.Web;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using SchoolWebFormsVS;


namespace SchoolWebFormsVS
{
    public partial class Students : System.Web.UI.Page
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
                var dt = DBHelper.ExecuteSelect("SELECT StudentId, FullName, Email FROM Students");
                gvStudents.DataSource = dt;
                gvStudents.DataBind();
            }
            catch (Exception ex)
            {
                // Handle database errors
                ShowError("Error loading students: " + ex.Message);
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    string name = txtName.Text.Trim();
                    string email = txtEmail.Text.Trim();

                    string sql = "INSERT INTO Students (FullName, Email) VALUES (@name, @email)";
                    int result = DBHelper.ExecuteNonQuery(sql,
                        new SqlParameter("@name", name),
                        new SqlParameter("@email", email)
                    );

                    if (result > 0)
                    {
                        // Clear form and refresh grid
                        txtName.Text = txtEmail.Text = "";
                        BindGrid();
                        ShowSuccess("Student added successfully!");
                    }
                }
                catch (Exception ex)
                {
                    ShowError("Error adding student: " + ex.Message);
                }
            }
        }

        protected void gvStudents_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvStudents.EditIndex = e.NewEditIndex;
            BindGrid();
        }

        protected void gvStudents_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvStudents.EditIndex = -1;
            BindGrid();
        }

        protected void gvStudents_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(gvStudents.DataKeys[e.RowIndex].Value);
                GridViewRow row = gvStudents.Rows[e.RowIndex];

                string fullName = ((TextBox)row.Cells[1].Controls[0]).Text.Trim();
                string email = ((TextBox)row.Cells[2].Controls[0]).Text.Trim();

                string sql = "UPDATE Students SET FullName=@full, Email=@email WHERE StudentId=@id";
                int result = DBHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@full", fullName),
                    new SqlParameter("@email", email),
                    new SqlParameter("@id", id)
                );

                if (result > 0)
                {
                    gvStudents.EditIndex = -1;
                    BindGrid();
                    ShowSuccess("Student updated successfully!");
                }
            }
            catch (Exception ex)
            {
                ShowError("Error updating student: " + ex.Message);
            }
        }

        protected void gvStudents_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(gvStudents.DataKeys[e.RowIndex].Value);
                int result = DBHelper.ExecuteNonQuery("DELETE FROM Students WHERE StudentId=@id",
                    new SqlParameter("@id", id));

                if (result > 0)
                {
                    BindGrid();
                    ShowSuccess("Student deleted successfully!");
                }
            }
            catch (Exception ex)
            {
                ShowError("Error deleting student: " + ex.Message);
            }
        }

        // Helper methods for user feedback
        private void ShowError(string message)
        {
            // You can implement this to show error messages to the user
            // For example: using a Literal control or JavaScript alert
            ScriptManager.RegisterStartupScript(this, GetType(), "showError",
                $"alert('Error: {HttpUtility.JavaScriptStringEncode(message)}');", true);
        }

        private void ShowSuccess(string message)
        {
            // You can implement this to show success messages to the user
            ScriptManager.RegisterStartupScript(this, GetType(), "showSuccess",
                $"alert('Success: {HttpUtility.JavaScriptStringEncode(message)}');", true);
        }
    }
}