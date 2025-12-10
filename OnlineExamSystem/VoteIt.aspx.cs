using OnlineExamSystem.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineExamSystem
{
    public partial class VoteIt : System.Web.UI.Page
    {
        List<EmployeeModel> EmployeeModelList { get; set; }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadGroupedPhotos();

                var groupedPhotos = (Dictionary<string, List<UploadItModel>>)ViewState["GroupedPhotos"];
                GroupRepeater.DataSource = groupedPhotos;
                GroupRepeater.DataBind();

                EmployeeModelList = DAL.DataProvider.EmployeeList();
                employeeComboBox.DataSource = EmployeeModelList.Select(t => t.EmployeeName);
                employeeComboBox.DataBind();
            }
        }
        private void LoadGroupedPhotos()
        {
            string connectionString = "Data Source=cybermarine.database.windows.net; Initial Catalog=CyberMarineAnnualEvent2023; User id=cybermarine; Password=India1237$;";
            SqlConnection con = new SqlConnection(connectionString);

            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("SELECT UploadID, TeamName, EventDescription, Media FROM UploadIt_2024", con);
                SqlDataReader reader = cmd.ExecuteReader();

                // Dictionary to hold grouped data
                var groupedPhotos = new Dictionary<string, List<UploadItModel>>();

                while (reader.Read())
                {
                    var photo = new UploadItModel
                    {
                        UploadID = (int)reader["UploadID"],
                        TeamName = reader["TeamName"].ToString(),
                        EventDescription = reader["EventDescription"].ToString(),
                        Media = (byte[])reader["Media"]// Assuming Media is stored as byte[]
                    };

                    if (!groupedPhotos.ContainsKey(photo.EventDescription))
                    {
                        groupedPhotos[photo.EventDescription] = new List<UploadItModel>();
                    }

                    groupedPhotos[photo.EventDescription].Add(photo);
                }
                reader.Close();
               
                foreach (KeyValuePair<string, List<UploadItModel>> groupedPhoto in groupedPhotos)
                {
                    foreach(UploadItModel uploadItModel in groupedPhoto.Value)
                    {
                        SqlCommand readVotes = new SqlCommand("Select count(*) from [Votes_2024] where UploadID = " + uploadItModel.UploadID + "", con);
                        uploadItModel.voteCount = (int)readVotes.ExecuteScalar();
                    }
                }

                ViewState["GroupedPhotos"] = groupedPhotos; // Store grouped photos in ViewState for use in the front-end
            }
            catch (Exception ex)
            {
                // Handle exception
            }
            finally
            {
                con.Close();
            }
        }
        protected void GroupRepeater_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                // Retrieve the KeyValuePair (Key: EventDescription, Value: List<PhotoItem>)
                var group = (KeyValuePair<string, List<UploadItModel>>)e.Item.DataItem;

                // Find the nested PhotoRepeater
                var photoRepeater = (Repeater)e.Item.FindControl("PhotoRepeater");

                // Bind the list of photos (Value) to the nested repeater
                photoRepeater.DataSource = group.Value;
                photoRepeater.DataBind();
            }
        }

        protected void voteButton_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=cybermarine.database.windows.net; Initial Catalog=CyberMarineAnnualEvent2023; User id=cybermarine; Password=India1237$;";
            SqlConnection con = new SqlConnection(connectionString);
            try
            {
                con.Open();


                // Create an instance of UploadModel and bind form data
                VoteItModel voteItModel = new VoteItModel();
                voteItModel.UserId = DAL.DataProvider.EmployeeList().Where(t => t.EmployeeName == employeeComboBox.SelectedValue).FirstOrDefault().EmployeeID;
                voteItModel.UploadID = Convert.ToInt32(hiddenUploadID.Value);//GroupRepeater;
                voteItModel.Vote = 1;



                SqlCommand cmd = new SqlCommand("INSERT INTO Votes_2024 ([UserId],[UploadID],[Vote]) VALUES (@UserId, @UploadID, @Vote)", con);
                cmd.Parameters.AddWithValue("@UserId", voteItModel.UserId);
                cmd.Parameters.AddWithValue("@UploadID", voteItModel.UploadID);
                cmd.Parameters.AddWithValue("@Vote", voteItModel.Vote);

                // Execute the command
                cmd.ExecuteNonQuery();
                Response.Write("<script>alert('Voted SuccessFully!');</script>");

                var groupedPhotos = (Dictionary<string, List<UploadItModel>>)ViewState["GroupedPhotos"];
                foreach (KeyValuePair<string, List<UploadItModel>> groupedPhoto in groupedPhotos)
                {
                    foreach (UploadItModel uploadItModel in groupedPhoto.Value)
                    {
                        SqlCommand readVotes = new SqlCommand("Select count(*) from [Votes_2024] where UploadID = " + uploadItModel.UploadID + "", con);
                        uploadItModel.voteCount = (int)readVotes.ExecuteScalar();
                    }
                }

                ViewState["GroupedPhotos"] = groupedPhotos; // Store grouped photos in ViewState for use in the front-end
                GroupRepeater.DataSource = groupedPhotos;
                GroupRepeater.DataBind();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) // Unique constraint violation
                {
                    Response.Write("<script>alert('You have already voted for this item!');</script>");
                }
                else
                {
                    Response.Write("<script>alert('An error occurred while submitting your vote. Please try again.');</script>");
                }
            }
            finally
            {
                con.Close();
            }
        }
    }
}