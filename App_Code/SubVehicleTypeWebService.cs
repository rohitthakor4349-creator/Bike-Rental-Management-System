using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using Newtonsoft.Json;

/// <summary>
/// Summary description for SubVehicleTypeWebService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
  [System.Web.Script.Services.ScriptService]
public class SubVehicleTypeWebService : System.Web.Services.WebService {

    SqlConnection con;
    SqlCommand cmd;
    SqlDataAdapter da;
    DataSet ds;

    void mycon()
    {

        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=|DataDirectory|\BikeRentalDataBase.mdf;Integrated Security=True");
        con.Open();
    }
    public SubVehicleTypeWebService () {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public string InsertSubVehicleType(int VehicleTypeId, string Name, string Status)
    {

        try
        {
            mycon();

            cmd = new SqlCommand("insert Into SubVehicleTbl values(@VTId, @SVTnm, @st, GETDATE())", con);
            cmd.Parameters.AddWithValue("@VTId", VehicleTypeId);
            cmd.Parameters.AddWithValue("@SVTnm", Name);
            cmd.Parameters.AddWithValue("@st", Status);

            cmd.ExecuteNonQuery();
            return "SuccessFully Insert SubVehiclesType Data With Us!";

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
    public string UpdateSubVehicleType(int SubVehicleId, int VehicleTypeId, string Name, string Status)
    {

        try
        {
            mycon();

            cmd = new SqlCommand("Update  SubVehicleTbl Set VehicleTypeId=@VTId, Name=@VTnm, Status=@st where SubVehicleId=@vId", con);
            cmd.Parameters.AddWithValue("@VTId", VehicleTypeId);
            cmd.Parameters.AddWithValue("@VTnm", Name);
            cmd.Parameters.AddWithValue("@st", Status);
            cmd.Parameters.AddWithValue("@vId", SubVehicleId);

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
    public string EditSubVehicleType(string SubVehicleId)
    {
        
        try
        {
            
            mycon();

            cmd = new SqlCommand("select * from SubVehicleTbl  where SubVehicleId = @SubvtId", con);
            cmd.Parameters.AddWithValue("@SubvtId", SubVehicleId);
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
    public string FillDropDown()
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
    public string ListSubVehicleType()
    {

        try
        {
            mycon();

            cmd = new SqlCommand("select * from SubVehicleTbl", con);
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
    public string DeleteSubVehicleType(string SubVehicleId)
    {

        try
        {
            mycon();

            cmd = new SqlCommand("Delete From SubVehicleTbl  where SubVehicleId=@SubvtId", con);

            cmd.Parameters.AddWithValue("@SubvtId", SubVehicleId);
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

    //[WebMethod]

    //public string DropDownVehicleType()
    //{
    //    try
    //    {
    //        mycon();

    //        cmd = new SqlCommand("select * from VehicleTypeTbl", con);
    //        da = new SqlDataAdapter(cmd);
    //        ds = new DataSet();
    //        da.Fill(da);
            
            
    //    }
    //    catch (Exception Ex)
    //    {

    //        return Ex.ToString();
    //    }
    //    finally
    //    {
    //        if (con.State == ConnectionState.Open)
    //        {
    //            con.Close();

    //        }
    //        con.Dispose();
    //        cmd.Dispose();

    //    }
    //}
}


