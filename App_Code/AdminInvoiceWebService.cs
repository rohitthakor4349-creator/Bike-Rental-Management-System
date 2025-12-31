using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using Newtonsoft.Json;

/// <summary>
/// Summary description for AdminInvoiceWebService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
 [System.Web.Script.Services.ScriptService]
public class AdminInvoiceWebService : System.Web.Services.WebService {

    SqlConnection con;
    SqlCommand cmd;
    SqlDataAdapter da;
    DataSet ds;

    void mycon()
    {

        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=|DataDirectory|\BikeRentalDataBase.mdf;Integrated Security=True");
        con.Open();
    }
    public AdminInvoiceWebService () {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public string HelloWorld() {
        return "Hello World";
    }

    [WebMethod]
    public string BookDetaile(string BookingId)
    {

        try
        {
            mycon();

            cmd = new SqlCommand("Select Bt.*,Pt.VehicleTitle,rt.UserName From BookingTbl as Bt Inner Join  PostVehicleTbl as Pt on Bt.VehicleTypeId = Pt.VehicleTypeId Inner Join RegistrationTbl as rt on Bt.RegistrationId = rt.RegistrationId WHERE  BookingId= @BookingNo", con);
            cmd.Parameters.AddWithValue("@BookingNo", BookingId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            cmd.ExecuteNonQuery();

            return JsonConvert.SerializeObject(ds.Tables[0]);
        }
        catch (Exception)
        {

            throw;
        }
        finally
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();

            }
            cmd.Dispose();
            da.Dispose();
            ds.Dispose();
        }
    }

    
}
