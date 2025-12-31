using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using Newtonsoft.Json;
/// <summary>
/// Summary description for RegistrationWebService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class RegistrationWebService : System.Web.Services.WebService
{


    SqlConnection con;
    SqlCommand cmd;
    SqlDataAdapter da;
    DataSet ds;

    void mycon()
    {

        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=|DataDirectory|\BikeRentalDataBase.mdf;Integrated Security=True");
        con.Open();
    }
    public RegistrationWebService()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public string InsertRegistration(string UserName, string Email, string Password, string Mobile, string Gender)
    {


        try
        {

            mycon();

            cmd = new SqlCommand("Insert Into RegistrationTbl values(@UserNm, @em, @ps, @Mo, @Gen, GETDATE())", con);
            cmd.Parameters.AddWithValue("@UserNm", UserName);
            cmd.Parameters.AddWithValue("@em", Email);
            cmd.Parameters.AddWithValue("@ps", Password);
            cmd.Parameters.AddWithValue("@Mo", Mobile);
            cmd.Parameters.AddWithValue("@Gen", Gender);



            cmd.ExecuteNonQuery();

            return "SuccessFully Insert Date!";

        }
        catch (Exception Ex)
        {

            return Ex.ToString();
        }
        finally
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
                cmd.Dispose();
            }
        }

    }

    [WebMethod]

    public int UserLogin(string Email, string password)
    {
        try
        {
            mycon();

            cmd = new SqlCommand("select * from RegistrationTbl where Email=@em And Password=@ps", con);
            cmd.Parameters.AddWithValue("@em", Email);
            cmd.Parameters.AddWithValue("@ps", password);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                return Convert.ToInt32(ds.Tables[0].Rows[0]["RegistrationId"].ToString());
            }
            else
            {
                return 0;
            }
          

        }
        catch (Exception Ex)
        {

            throw Ex;
        }
        finally
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
                cmd.Dispose();
                da.Dispose();
                da.Dispose();
            }
        }
    }

   
}
