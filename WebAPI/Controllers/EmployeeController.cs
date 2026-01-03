using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using WebAPI.Models;

namespace WebAPI.Controllers
{
    public class EmployeeController : ApiController
    {

        public HttpResponseMessage Get()
        {
            DataTable dt = new DataTable();

            string query = @"Select  EmployeeID,  EmployeeName ,  Department ,  MailID ,  convert(varchar(10),DOJ,120) as DOJ from dbo.Employees";

            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["EmployeeDB"].ConnectionString))
            {

                using (var cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        cmd.CommandType = CommandType.Text;
                        da.Fill(dt);
                    }
                }


            }


            return Request.CreateResponse(HttpStatusCode.OK, dt);

        }


        public string Post(Employee emp)
        {
            try
            {

                DataTable dt = new DataTable();



                using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["EmployeeDB"].ConnectionString))
                {

                    using (var cmd = new SqlCommand("uspInsertUpdateDeleteEmployee", con))
                    {
                        con.Open();
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@EmployeeName", emp.EmployeeName);
                        cmd.Parameters.AddWithValue("@Department", emp.Department);
                        cmd.Parameters.AddWithValue("@MailID", emp.MailID);
                        cmd.Parameters.AddWithValue("@DOJ", emp.DOJ);
                        cmd.Parameters.AddWithValue("@type", "Insert");
                        cmd.Parameters.AddWithValue("@EmployeeID", 0);
                        cmd.ExecuteNonQuery();

                    }


                }

                return "Added Successfully";
            }
            catch (Exception ex)
            {
                return "Failed to Add";
            }
        }


        public string Put(Employee emp)
        {
            try
            {

                DataTable dt = new DataTable();



                using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["EmployeeDB"].ConnectionString))
                {

                    using (var cmd = new SqlCommand("uspInsertUpdateDeleteEmployee", con))
                    {
                        con.Open();
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@EmployeeName", emp.EmployeeName);
                        cmd.Parameters.AddWithValue("@Department", emp.Department);
                        cmd.Parameters.AddWithValue("@MailID", emp.MailID);
                        cmd.Parameters.AddWithValue("@DOJ", emp.DOJ);
                        cmd.Parameters.AddWithValue("@type", "Update");
                        cmd.Parameters.AddWithValue("@EmployeeID",emp.EmployeeID);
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

                DataTable dt = new DataTable();



                using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["EmployeeDB"].ConnectionString))
                {

                    using (var cmd = new SqlCommand("uspInsertUpdateDeleteEmployee", con))
                    {
                        con.Open();
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@EmployeeName", "Not Required");
                        cmd.Parameters.AddWithValue("@Department", "Not Required");
                        cmd.Parameters.AddWithValue("@MailID", "Not Required");
                        cmd.Parameters.AddWithValue("@DOJ", "09-01-2020");
                        cmd.Parameters.AddWithValue("@type", "Delete");
                        cmd.Parameters.AddWithValue("@EmployeeID", id);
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
