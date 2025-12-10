using OnlineExamSystem.DAL.Mapper;
using OnlineExamSystem.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineExamSystem
{
    public partial class UploadIt : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        private void Upload()
        {
            string connectionString = "Data Source=cybermarine.database.windows.net; Initial Catalog=CyberMarineAnnualEvent2023; User id=cybermarine; Password=India1237$;";
            SqlConnection con = new SqlConnection(connectionString);
            try
            {                
                con.Open();

                foreach (HttpPostedFile file in FileUpload.PostedFiles)
                {
                    // Create an instance of UploadModel and bind form data
                    UploadItModel uploadItModel = new UploadItModel();
                    uploadItModel.UploadID = 1;
                    uploadItModel.TeamName = teamName.SelectedValue;
                    uploadItModel.EventDescription = eventName.SelectedValue;

                    // Read the uploaded file into a byte array
                    byte[] mediaBytes;
                    using (BinaryReader br = new BinaryReader(file.InputStream))
                    {
                        mediaBytes = br.ReadBytes(file.ContentLength);
                    }
                    uploadItModel.Media = mediaBytes; // Set the media byte array

                    SqlCommand cmd = new SqlCommand("INSERT INTO UploadIt_2024 ([TeamName], [EventDescription], [Media]) VALUES (@TeamName, @EventDescription, @Media)", con);
                    cmd.Parameters.AddWithValue("@TeamName", uploadItModel.TeamName);
                    cmd.Parameters.AddWithValue("@EventDescription", uploadItModel.EventDescription);
                    cmd.Parameters.AddWithValue("@Media", uploadItModel.Media);

                    // Execute the command
                    cmd.ExecuteNonQuery();
                    Response.Write("<script>alert('Uploaded!');</script>");


                }
                con.Close();
            }
            catch (Exception ex)
            {
                con.Close();
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
        }

        protected void Upload_Click(object sender, EventArgs e)
        {
            Upload();
        }
    }
}