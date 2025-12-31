using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using Newtonsoft.Json;

/// <summary>
/// Summary description for BrandsWebService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
 [System.Web.Script.Services.ScriptService]
public class BrandsWebService : System.Web.Services.WebService {

    SqlConnection con;
    SqlCommand cmd;
    SqlDataAdapter da;
    DataSet ds;

    void mycon()
    {

        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=|DataDirectory|\BikeRentalDataBase.mdf;Integrated Security=True");
        con.Open();
    }
    public BrandsWebService () {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }
    [WebMethod]
    public string InsertBrand(string BrandName, string Status)
    {

        try
        {

            mycon();

            cmd = new SqlCommand("Insert Into BrandTbl values(@nm, @st, GETDATE())", con);
            cmd.Parameters.AddWithValue("@nm", BrandName);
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
    public string UpdateBrand(string BrandId, string BrandName, string Status)
    {
        try
        {

            mycon();

            cmd = new SqlCommand("Update  BrandTbl Set BrandName=@nm, Status=@st where BrandId=@BrandID", con);
            cmd.Parameters.AddWithValue("@nm", BrandName);
            cmd.Parameters.AddWithValue("@st", Status);
            cmd.Parameters.AddWithValue("@BrandID", BrandId);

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
    public string EditBrand(string BrandId)
    {
        try
        {

            mycon();

            cmd = new SqlCommand("Select * from  BrandTbl where BrandId=@BrandID", con);

            cmd.Parameters.AddWithValue("@BrandID", BrandId);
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
    public string ListBrand()
    {
        try
        {

            mycon();

            cmd = new SqlCommand("Select * from  BrandTbl", con);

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
    public string DeleteBrand(string BrandId)
    {
        try
        {

            mycon();

            cmd = new SqlCommand("Delete  from  BrandTbl where BrandId=@BrandID", con);
            cmd.Parameters.AddWithValue("@BrandID", BrandId);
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
