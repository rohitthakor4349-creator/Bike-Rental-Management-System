using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using Newtonsoft.Json;
using System.Data.SqlClient;
using System.Data;


/// <summary>
/// Summary description for MasterClientWebService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
 [System.Web.Script.Services.ScriptService]
public class MasterClientWebService : System.Web.Services.WebService {

    SqlConnection con;
    SqlCommand cmd;
    SqlDataAdapter da;
    DataSet ds;

    void mycon()
    {

        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=|DataDirectory|\BikeRentalDataBase.mdf;Integrated Security=True");
        con.Open();
    }
    public MasterClientWebService () {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public string SelectVehicleType() {


        try
        {
            mycon();

            cmd = new SqlCommand("select * from VehicleTypeTbl", con);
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
    public string FindVehicleType(string VehicleTypeId)
    {


        try
        {
            mycon();

            cmd = new SqlCommand("select * from PostVehicleTbl where VehicleTypeId=@VehiId", con);
            cmd.Parameters.AddWithValue("@VehiId", VehicleTypeId);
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



    //[WebMethod]
    //public List<string> FindSearchBoxList(string VehicleTitle)
    //{
    //    List<string> result = new List<string>();

    //    try
    //    {
    //        mycon();

    //        cmd = new SqlCommand("SELECT PostVehicleId, VehicleTitle FROM PostVehicleTbl WHERE VehicleTitle LIKE '%' + @VehiTitle + '%'", con);
    //        cmd.Parameters.AddWithValue("@VehiTitle", VehicleTitle);

    //        SqlDataReader dr = cmd.ExecuteReader();
    //        while (dr.Read())
    //        {
    //            result.Add(dr["VehicleTitle"].ToString());
               


    //        }
        

    //        return result; 
    //    }
    //    catch (Exception Ex)
    //    {
          
    //        return new List<string>() { "Error: " + Ex.Message };
    //    }
    //    finally
    //    {
    //        if (con.State == ConnectionState.Open)
    //        {
    //            con.Close();
    //        }
    //        cmd.Dispose();
    //    }
    //}


    [WebMethod]
    public List<object> FindSearchBoxList(string VehicleTitle)
    {
        List<object> result = new List<object>();

        try
        {
            mycon();

            cmd = new SqlCommand("SELECT PostVehicleId, VehicleTitle FROM PostVehicleTbl WHERE VehicleTitle LIKE '%' + @VehiTitle + '%'", con);
            cmd.Parameters.AddWithValue("@VehiTitle", VehicleTitle);

            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                result.Add(new
                {
                    VehicleId = dr["PostVehicleId"].ToString(),
                    VehicleTitle = dr["VehicleTitle"].ToString()
                });
            }
        }
        catch (Exception Ex)
        {
            result.Add(new { PostVehicleId = "0", VehicleTitle = "Error: " + Ex.Message });
        }
        finally
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            cmd.Dispose();
        }

        return result;
    }


    [WebMethod]
    public void GetVehicleDetails(int PostVehicleId)
    {
       
        try
        {
            mycon();
            cmd = new SqlCommand(@"SELECT  * FROM PostVehicleTbl  WHERE PostVehicleId = @VehicleId", con);
            cmd.Parameters.AddWithValue("@VehicleId", PostVehicleId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
        }
        catch(Exception)
        {
            throw;
            
        }
        finally
        {
            if (con.State == ConnectionState.Open)
                con.Close();
            cmd.Dispose();
            da.Dispose();
            ds.Dispose();
        }
      
    }

}
