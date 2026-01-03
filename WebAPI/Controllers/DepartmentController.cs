using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebAPI.Models;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace WebAPI.Controllers
{
    public class DepartmentController : ApiController
    {
        public HttpResponseMessage Get()
        {
            DataTable dt = new DataTable();

            string query = @"Select DepartmentID,DepartmentName from dbo.Departments";

            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["EmployeeDB"].ConnectionString))
            {

                using (var cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (var da=new SqlDataAdapter(cmd))
                    {
                        cmd.CommandType = CommandType.Text;
                        da.Fill(dt);
                    }
                }


            }


            return Request.CreateResponse(HttpStatusCode.OK, dt);

        }

        public string Post(Department dep)
        {
            try
            {

                DataTable dt = new DataTable();

              

                using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["EmployeeDB"].ConnectionString))
                {

                    using (var cmd = new SqlCommand("uspInsertUpdateDeleteDepartment", con))
                    {
                            con.Open();
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@DepartmentID", 0);
                            cmd.Parameters.AddWithValue("@type", "Insert");
                            cmd.Parameters.AddWithValue("@departmentName", dep.DepartmentName.ToString());
                            cmd.ExecuteNonQuery();
                        
                    }


                }

                return "Added Successfully";
            }
            catch(Exception ex )
            {
                return "Failed to Add";
            }
        }

        public string Put(Department dep)
        {
            try
            {

                using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["EmployeeDB"].ConnectionString))
                {

                    using (var cmd = new SqlCommand("uspInsertUpdateDeleteDepartment", con))
                    {
                        con.Open();
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DepartmentID", dep.DepartmentID);
                        cmd.Parameters.AddWithValue("@type", "Update");
                        cmd.Parameters.AddWithValue("@departmentName", dep.DepartmentName.ToString());
                        cmd.ExecuteNonQuery();

                    }


                }

                return "Updated Successfully";
            }
            catch (Exception ex)
            {
                return "Failed to Update";
            }
        }

        public string Delete(int id)
        {
            try
            {
                using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["EmployeeDB"].ConnectionString))
                {

                    using (var cmd = new SqlCommand("uspInsertUpdateDeleteDepartment", con))
                    {
                        con.Open();
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DepartmentID", id);
                        cmd.Parameters.AddWithValue("@type", "Delete");
                        cmd.Parameters.AddWithValue("@departmentName", "Not Required");
                        cmd.ExecuteNonQuery();

                    }


                }

                return "Deleted Successfully";
            }
            catch (Exception ex)
            {
                return "Failed to Delete";
            }
        }


    }
}
