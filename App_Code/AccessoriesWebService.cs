using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using Newtonsoft.Json;

/// <summary>
/// Summary description for AccessoriesWebService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class AccessoriesWebService : System.Web.Services.WebService {


    SqlConnection con;
    SqlCommand cmd;
    SqlDataAdapter da;
    DataSet ds;

    void mycon()
    {

        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=|DataDirectory|\BikeRentalDataBase.mdf;Integrated Security=True");
        con.Open();
    }
    public AccessoriesWebService () {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public string InsertAccesories(string Name, string Status) {

        try
        {

            mycon();

            cmd = new SqlCommand("Insert Into AccessoriesTbl values(@nm, @st, GETDATE())", con);
            cmd.Parameters.AddWithValue("@nm",Name);
            cmd.Parameters.AddWithValue("@st", Status);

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
    public string UpdateAccesories(string AccessoriesId, string Name, string Status)
    {
        try
        {

            mycon();

            cmd = new SqlCommand("Update  AccessoriesTbl Set Name=@nm, Status=@st where AccessoriesId=@AccessoeisID", con);
            cmd.Parameters.AddWithValue("@nm", Name);
            cmd.Parameters.AddWithValue("@st", Status);
            cmd.Parameters.AddWithValue("@AccessoeisID", AccessoriesId);

            cmd.ExecuteNonQuery();

            return "SuccessFully Update Date!";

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
     public string EditAccesories(string AccessoriesId)
     {
         try
         {

             mycon();

             cmd = new SqlCommand("Select * from  AccessoriesTbl where AccessoriesId=@AccessoeisID", con);
      
             cmd.Parameters.AddWithValue("@AccessoeisID", AccessoriesId);
             da = new SqlDataAdapter(cmd);
             ds = new DataSet();
             da.Fill(ds);
             return JsonConvert.SerializeObject(ds.Tables[0]);
         
            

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
                 da.Dispose();
                 ds.Dispose();
             }
         }
     }

     [WebMethod]
     public string ListAccesories()
     {
         try
         {

             mycon();

             cmd = new SqlCommand("Select * from  AccessoriesTbl", con);

             da = new SqlDataAdapter(cmd);
             ds = new DataSet();
             da.Fill(ds);
             return JsonConvert.SerializeObject(ds.Tables[0]);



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
                 da.Dispose();
                 ds.Dispose();
             }
         }
     }

     [WebMethod]
     public string DeleteAccesories( string AccessoriesId)
     {
         try
         {

             mycon();

             cmd = new SqlCommand("Delete  from  AccessoriesTbl where AccessoriesId=@accessories", con);
             cmd.Parameters.AddWithValue("@accessories", AccessoriesId);
             cmd.ExecuteNonQuery();

             return "SuccessFully Delete Date";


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
}
