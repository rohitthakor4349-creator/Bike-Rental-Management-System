using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using Newtonsoft.Json;

/// <summary>
/// Summary description for FuelTypeWebService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class FuelTypeWebService : System.Web.Services.WebService {

    SqlConnection con;
    SqlCommand cmd;
    SqlDataAdapter da;
    DataSet ds;

    void mycon()
    {

        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=|DataDirectory|\BikeRentalDataBase.mdf;Integrated Security=True");
        con.Open();
    }
    public FuelTypeWebService () {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public string InsertFuelType(string FuelTypeName, string Status)
    {

        try
        {

            mycon();

            cmd = new SqlCommand("Insert Into FuelTypeTbl values(@nm, @st, GETDATE())", con);
            cmd.Parameters.AddWithValue("@nm", FuelTypeName);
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
    public string UpdateFuelType(string FuelTypeId, string FuelTypeName, string Status)
    {
        try
        {

            mycon();

            cmd = new SqlCommand("Update  FuelTypeTbl Set FuelTypeName=@nm, Status=@st where FuelTypeId=@FuelTypeID", con);
            cmd.Parameters.AddWithValue("@nm", FuelTypeName);
            cmd.Parameters.AddWithValue("@st", Status);
            cmd.Parameters.AddWithValue("@FuelTypeID", FuelTypeId);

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
    public string EditFuelType(string FuelTypeId)
    {
        try
        {

            mycon();

            cmd = new SqlCommand("Select * from  FuelTypeTbl where FuelTypeId=@FuelTypeID", con);

            cmd.Parameters.AddWithValue("@FuelTypeID", FuelTypeId);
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
    public string ListFuelType()
    {
        try
        {

            mycon();

            cmd = new SqlCommand("Select * from  FuelTypeTbl", con);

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
    public string DeleteFuelType(string FuelTypeId)
    {
        try
        {

            mycon();

            cmd = new SqlCommand("Delete  from  FuelTypeTbl where FuelTypeId=@FuelTypeID", con);
            cmd.Parameters.AddWithValue("@FuelTypeID", FuelTypeId);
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
