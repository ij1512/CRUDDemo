using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApp
{
    public partial class Employee : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["EmployeeDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                BindEmployees();
        }

        void BindEmployees()
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_GetAllEmployees", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                rptEmployees.DataSource = cmd.ExecuteReader();
                rptEmployees.DataBind();
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            ClearForm();
            btnSave.Text = "Save";
            btnSave.Enabled = false;
            ScriptManager.RegisterStartupScript(this, GetType(), "open", "openModal();", true);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            bool isEdit = !string.IsNullOrEmpty(hfEmployeeId.Value);

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(isEdit ? "sp_UpdateEmployee" : "sp_CreateEmployee", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (isEdit)
                    cmd.Parameters.AddWithValue("@EmployeeId", hfEmployeeId.Value);
                else
                    cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Direction = ParameterDirection.Output;

                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@Department", ddlDepartment.SelectedValue);
                cmd.Parameters.AddWithValue("@Salary", txtSalary.Text.Trim());

                con.Open();
                cmd.ExecuteNonQuery();
            }

            BindEmployees();

            string msg = isEdit ? "Employee updated successfully." : "Employee added successfully.";
            ScriptManager.RegisterStartupScript(this, GetType(), "toast",
                $"showToast('{msg}','success');", true);
        }

        protected void rptEmployees_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditRow")
            {
                using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand("sp_GetEmployeeById", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmployeeId", id);
                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        hfEmployeeId.Value = id.ToString();
                        txtFirstName.Text = dr["FirstName"].ToString();
                        txtLastName.Text = dr["LastName"].ToString();
                        txtEmail.Text = dr["Email"].ToString();
                        txtPhone.Text = dr["Phone"].ToString();
                        ddlDepartment.SelectedValue = dr["Department"].ToString();
                        txtSalary.Text = dr["Salary"].ToString();
                    }
                }

                btnSave.Text = "Update";
                btnSave.Enabled = false;
                ScriptManager.RegisterStartupScript(this, GetType(), "open", "openModal();", true);
            }

            if (e.CommandName == "DeleteRow")
            {
                using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand("sp_DeleteEmployee", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmployeeId", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                BindEmployees();
                ScriptManager.RegisterStartupScript(this, GetType(), "toast",
                    "showToast('Employee deleted successfully.','danger');", true);
            }
        }

        void ClearForm()
        {
            hfEmployeeId.Value = "";
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            ddlDepartment.SelectedIndex = 0;
            txtSalary.Text = "";
        }
    }
}
