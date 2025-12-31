using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;
using Newtonsoft.Json;

/// <summary>
/// Summary description for VehiclesTypeWebService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class VehiclesTypeWebService : System.Web.Services.WebService {

    SqlConnection con;
    SqlCommand cmd;
    SqlDataAdapter da;
    DataSet ds;

    void mycon()
    {

        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=|DataDirectory|\BikeRentalDataBase.mdf;Integrated Security=True");
        con.Open();
    }
    public VehiclesTypeWebService () {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public string VehicleTypeInsert(string Name, string Status)
    {

        try
        {
            mycon();

            cmd = new SqlCommand("insert Into VehicleTypeTbl values(@VTnm,@st, GETDATE())", con);
            cmd.Parameters.AddWithValue("@VTnm", Name);
            cmd.Parameters.AddWithValue("@st",Status);

            cmd.ExecuteNonQuery();
            return "SuccessFully Insert Vehicles Data With Us!";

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
                
            }
            con.Dispose();
            cmd.Dispose();

        }
    }


    [WebMethod]
    public string VehicleTypeUpdate(string VehicleTypeId, string Name, string Status)
    {

       try
       {
           mycon();

           cmd = new SqlCommand("Update  VehicleTypeTbl Set Name=@VTnm, Status=@st where VehicleTypeId=@vtId", con);
           cmd.Parameters.AddWithValue("@VTnm", Name);
           cmd.Parameters.AddWithValue("@st", Status);
           cmd.Parameters.AddWithValue("@vtId", VehicleTypeId);

           cmd.ExecuteNonQuery();
           return "SuccessFully Update Vehicles Data With Us!";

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

           }
           con.Dispose();
           cmd.Dispose();

       }
    }


    [WebMethod]
    public string VehicleTypeEdit(string VehicleTypeId)
    {

       try
       {
           mycon();

           cmd = new SqlCommand("Select * From VehicleTypeTbl  where VehicleTypeId=@vtId", con);
   
           cmd.Parameters.AddWithValue("@vtId", VehicleTypeId);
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

           }
           con.Dispose();
           cmd.Dispose();
           da.Dispose();
           ds.Dispose();

       }
    }

    [WebMethod]
    public string VehicleTypeList()
    {

       try
       {
           mycon();

           cmd = new SqlCommand("Select * From VehicleTypeTbl ", con);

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

           }
           con.Dispose();
           cmd.Dispose();
           da.Dispose();
           ds.Dispose();

       }
    }


    [WebMethod]
    public string VehicleTypeDelete(string VehicleTypeId)
    {

       try
       {
           mycon();

           cmd = new SqlCommand("Delete From VehicleTypeTbl  where VehicleTypeId=@vtId", con);

           cmd.Parameters.AddWithValue("@vtId", VehicleTypeId);
           cmd.ExecuteNonQuery();
           return "Your Data Is SuccessFully Delete";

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

           }
           con.Dispose();
           cmd.Dispose();
       

       }
    }
}
