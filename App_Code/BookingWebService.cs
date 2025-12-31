using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using Newtonsoft.Json;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Net;

/// <summary>
/// Summary description for BookingWebService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class BookingWebService : System.Web.Services.WebService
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
    public BookingWebService()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]

    public int PostVehicleperdayPrice(string PostVehicleId)
    {
        try
        {

            mycon();
            cmd = new SqlCommand("SELECT * FROM  PostVehicleTbl WHERE PostVehicleId = @PostVehiId", con);
            cmd.Parameters.AddWithValue("@PostVehiId", PostVehicleId);


           
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {

                return Convert.ToInt32(ds.Tables[0].Rows[0]["PerdayPrice"].ToString());
            }
            else
            {
                return 0;
            }
        }
        catch
        {
            return -1;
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
    public void InsertBooking()
    {

        var path = HttpContext.Current.Server.MapPath("~/Uploads");

        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }

        HttpPostedFile postedFile1 = HttpContext.Current.Request.Files[0];

        var UserId = HttpContext.Current.Request.Form["RegistrationId"];
        var BookingNo = HttpContext.Current.Request.Form["BookingNo"];
        var PostVehicleId = HttpContext.Current.Request.Form["PostVehicleId"];
        var Pickdate = HttpContext.Current.Request.Form["Pickdate"];
        var EndDate = HttpContext.Current.Request.Form["EndDate"];
        var TotalDays = HttpContext.Current.Request.Form["TotalDays"];
        var paymentMethod = HttpContext.Current.Request.Form["paymentMethod"];
        var TotalRant = HttpContext.Current.Request.Form["TotalRant"];
        var File1 = HttpContext.Current.Request.Files["file1"];

        var BookingStatus = HttpContext.Current.Request.Form["BookingStatus"];

        string fileName1 = Path.GetExtension(postedFile1.FileName);


        HttpContext.Current.Response.StatusCode = (int)HttpStatusCode.OK;
        HttpContext.Current.Response.Write(fileName1);

        HttpContext.Current.Response.Flush();

        try
        {

            mycon();
            cmd = new SqlCommand("Insert Into BookingTbl Values(@UserId,@BookingNumber,@VehicleId,@PickDate,@EndDate,@TotalDays,@PayMentMethod,@TotalRent,@IdProofImage,@BookingStatus,GETDATE())", con);
            cmd.Parameters.AddWithValue("@UserId", UserId);
            cmd.Parameters.AddWithValue("@BookingNumber", BookingNo);
            cmd.Parameters.AddWithValue("@VehicleId", PostVehicleId);
            cmd.Parameters.AddWithValue("@PickDate", Pickdate);
            cmd.Parameters.AddWithValue("@EndDate", EndDate);
            cmd.Parameters.AddWithValue("@TotalDays", TotalDays);
            cmd.Parameters.AddWithValue("@PayMentMethod", paymentMethod);
            cmd.Parameters.AddWithValue("@TotalRent", TotalRant);


            File1.SaveAs(Server.MapPath("~/Uploads" + File1.FileName));
            var Img1 = "~/Uploads/" + File1.FileName;
            cmd.Parameters.AddWithValue("@IdProofImage", Img1);


            cmd.Parameters.AddWithValue("@BookingStatus", BookingStatus);
            cmd.ExecuteNonQuery();
        }
        catch (Exception)
        {
            
            throw;
        }



    }


    [WebMethod]

    public string SelectBookDataList()
    {
        try
        {
            mycon();

            cmd = new SqlCommand("select bt.*,rt.UserName,pvt.VehicleTitle from BookingTbl as bt inner join RegistrationTbl as rt on bt.RegistrationId=rt.RegistrationId inner join PostVehicleTbl as pvt on bt.PostVehicleId=pvt.PostVehicleId", con);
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

    public string UpdateBookingAccept(string BookingId, string BookingStatus)
    {
        try
        {
            mycon();

            cmd = new SqlCommand("update BookingTbl set BookingStatus=@bookStatus where  BookingId=@BookId", con);
            cmd.Parameters.AddWithValue("bookStatus", BookingStatus);
            cmd.Parameters.AddWithValue("BookId", BookingId);
            cmd.ExecuteNonQuery();
            return "Seccessfully Update Accepted a Bookin Status";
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

    public string UpdateBookingReject(string BookingId, string BookingStatus)
    {
        try
        {
            mycon();

            cmd = new SqlCommand("update BookingTbl set BookingStatus=@bookStatus where  BookingId=@BookId", con);
            cmd.Parameters.AddWithValue("bookStatus", BookingStatus);
            cmd.Parameters.AddWithValue("BookId", BookingId);
            cmd.ExecuteNonQuery();
            return "Seccessfully Update Rejected a Bookin Status";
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

    public string DateWiseSelectData(string EntryDate)
    {
        try
        {
            mycon();

            cmd = new SqlCommand("select bt.*,rt.UserName,vt.VehicleTitle from BookingTbl as bt inner join RegistrationTbl as rt on bt.RegistrationId=rt.RegistrationId inner join PostVehicleTbl as vt on bt.PostVehicleId=vt.PostVehicleId  where convert(date, bt.EntryDate) = convert(date, @EntryDate)", con);
            cmd.Parameters.AddWithValue("@EntryDate", EntryDate);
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

    public string MonthWiseSelectData(string EntryDate)
    {
        try
            {
            string[] mandy = EntryDate.Split('-');
            mycon();

            cmd = new SqlCommand("select bt.*,rt.UserName,vt.VehicleTitle from BookingTbl as bt inner join RegistrationTbl as rt on bt.RegistrationId=rt.RegistrationId inner join PostVehicleTbl as vt on bt.PostVehicleId=vt.PostVehicleId  where  MONTH(bt.EntryDate) = @Month  AND YEAR(bt.EntryDate) = @Year", con);
            cmd.Parameters.AddWithValue("@Month", mandy[1]);
            cmd.Parameters.AddWithValue("@Year", mandy[0]);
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

    public string YearWiseSelectData(string EntryDate)
    {
        try
        {
            //string[] mandy = EntryDate.Split('-');
            mycon();

            cmd = new SqlCommand("select bt.*,rt.UserName,vt.VehicleTitle from BookingTbl as bt inner join RegistrationTbl as rt on bt.RegistrationId=rt.RegistrationId inner join PostVehicleTbl as vt on bt.PostVehicleId=vt.PostVehicleId  where  YEAR(bt.EntryDate) = @Year", con);
        
            cmd.Parameters.AddWithValue("@Year",EntryDate);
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
}
