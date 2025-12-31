using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using Newtonsoft.Json;
using System.IO;
using System.Net;

/// <summary>
/// Summary description for PostVehicleWebService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class PostVehicleWebService : System.Web.Services.WebService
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
    public PostVehicleWebService()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    // DropDwonBrand Method
    [WebMethod]
    public string DropDownBrand()
    {

        try
        {
            mycon();

            cmd = new SqlCommand("Select * From BrandTbl ", con);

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

    // DropDwonVehicle Method

    [WebMethod]
    public string DropDownVehicle()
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

    // DropDwonAccessories Method

    [WebMethod]
    public string DropDownAccessories()
    {

        try
        {
            mycon();

            cmd = new SqlCommand("Select * From AccessoriesTbl ", con);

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

    // DropDwonFuelType Method

    [WebMethod]
    public string DropDownFuelType()
    {

        try
        {
            mycon();

            cmd = new SqlCommand("Select * From FuelTypeTbl ", con);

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

    // DropDwonSubVehicleType Method

    [WebMethod]
    public string DropDownSubVehicleType(string VehiclTypeId)
    {

        try
        {
            mycon();

            cmd = new SqlCommand("Select * From SubVehicleTbl where VehicleTypeId=@VehId", con);
            cmd.Parameters.AddWithValue("@VehId", VehiclTypeId);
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

    // insert Post Vehicle Method


    [WebMethod]
    public string InsertPostVehicle()
    {


        var VehicleTitle = HttpContext.Current.Request.Form["VehicleTitle"];
        var BrandId = HttpContext.Current.Request.Form["Brand"];
        var VehicleTypeId = HttpContext.Current.Request.Form["VehicleType"];
        var SubVehicleTypeId = HttpContext.Current.Request.Form["SubVehicleType"];
        var VehicleOverView = HttpContext.Current.Request.Form["VehiclesOverview"];
        var perdayprice = HttpContext.Current.Request.Form["Price"];
        var FuelTypeId = HttpContext.Current.Request.Form["FuelType"];
        var Modelyear = HttpContext.Current.Request.Form["ModelYear"];
        var SeatingCapacity = HttpContext.Current.Request.Form["SeatingCapacity"];
        var image1 = HttpContext.Current.Request.Files["image1"];
        var image2 = HttpContext.Current.Request.Files["image2"];
        var image3 = HttpContext.Current.Request.Files["image3"];
        var image4 = HttpContext.Current.Request.Files["image4"];
        var image5 = HttpContext.Current.Request.Files["image5"];
        var AccesoriesId = HttpContext.Current.Request.Form["Accessores"];
        var Status = HttpContext.Current.Request.Form["Status"];


        try
        {

            mycon();

            cmd = new SqlCommand("Insert Into PostVehicleTbl values(@VeTitle, @VeTypeId, @SubVeTypeId, @BraId, @PerDayP, @FuelTId, @VeOverV, @modelY, @SeatCap, @img1, @img2, @img3, @img4, @img5, @AccessId, @st, GETDATE())", con);
            cmd.Parameters.AddWithValue("@VeTitle", VehicleTitle);
            cmd.Parameters.AddWithValue("@VeTypeId", VehicleTypeId);
            cmd.Parameters.AddWithValue("@SubVeTypeId", SubVehicleTypeId);
            cmd.Parameters.AddWithValue("@BraId", BrandId);
            cmd.Parameters.AddWithValue("@PerDayP", perdayprice);
            cmd.Parameters.AddWithValue("@FuelTId", FuelTypeId);
            cmd.Parameters.AddWithValue("@VeOverV", VehicleOverView);
            cmd.Parameters.AddWithValue("@modelY", Modelyear);
            cmd.Parameters.AddWithValue("@SeatCap", SeatingCapacity);

            image1.SaveAs(Server.MapPath("../Uploads/" + image1.FileName));
            var img1 = "../Uploads/" + image1.FileName;

            image2.SaveAs(Server.MapPath("../Uploads/" + image2.FileName));
            var img2 = "../Uploads/" + image2.FileName;

            image3.SaveAs(Server.MapPath("../Uploads/" + image3.FileName));
            var img3 = "../Uploads/" + image3.FileName;

            image4.SaveAs(Server.MapPath("../Uploads/" + image4.FileName));
            var img4 = "../Uploads/" + image4.FileName;

            image5.SaveAs(Server.MapPath("../Uploads/" + image5.FileName));
            var img5 = "../Uploads/" + image5.FileName;


            cmd.Parameters.AddWithValue("@img1", img1);
            cmd.Parameters.AddWithValue("@img2", img2);
            cmd.Parameters.AddWithValue("@img3", img3);
            cmd.Parameters.AddWithValue("@img4", img4);
            cmd.Parameters.AddWithValue("@img5", img5);
            cmd.Parameters.AddWithValue("@AccessId", AccesoriesId);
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


    // Edit Post Vehicle Method
    [WebMethod]
    public string PostVehicleEdit(string PostVehicleId)
    {

        try
        {
            mycon();

            cmd = new SqlCommand("Select * From PostVehicleTbl where PostVehicleId=@PostVeId ", con);
            cmd.Parameters.AddWithValue("@PostVeId", PostVehicleId);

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

    // List Of PostVehicle
    [WebMethod]
    public string PostVehicleList()
    {

        try
        {
            mycon();

            cmd = new SqlCommand("select pvt.*,Vt.VehicleTypeName,svt.SubVehicleName,bt.BrandName,ft.FuelTypeName from PostVehicleTbl as pvt inner join VehicleTypeTbl as Vt on pvt.VehicleTypeId=Vt.VehicleTypeId inner join SubVehicleTbl as svt on pvt.SubVehicleTypeId=svt.SubVehicleId inner join BrandTbl as bt on pvt.BrandId=bt.BrandId inner join FuelTypeTbl as ft on pvt.FuelTypeId=ft.FuelTypeId ", con);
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

    // Update Post Vehicle Method
    [WebMethod]
    public void UpdatePostVehicle() 
    {

        var PostVehicleId = HttpContext.Current.Request.Form["PostVehicleId"];

        var VehicleTitle = HttpContext.Current.Request.Form["VehicleTitle"];
        var BrandId = HttpContext.Current.Request.Form["Brand"];
        var VehicleTypeId = HttpContext.Current.Request.Form["VehicleType"];
        var SubVehicleTypeId = HttpContext.Current.Request.Form["SubVehicleType"];
        var VehicleOverView = HttpContext.Current.Request.Form["VehiclesOverview"];
        var perdayprice = HttpContext.Current.Request.Form["Price"];
        var FuelTypeId = HttpContext.Current.Request.Form["FuelType"];
        var Modelyear = HttpContext.Current.Request.Form["ModelYear"];
        var SeatingCapacity = HttpContext.Current.Request.Form["SeatingCapacity"];

        var image1 = HttpContext.Current.Request.Files["image1"];
        var image2 = HttpContext.Current.Request.Files["image2"];
        var image3 = HttpContext.Current.Request.Files["image3"];
        var image4 = HttpContext.Current.Request.Files["image4"];
        var image5 = HttpContext.Current.Request.Files["image5"];

        string img1Path = null, img2Path = null, img3Path = null, img4Path = null, img5Path = null;

        if (image1 != null && image1.ContentLength > 0)
        {
            image1.SaveAs(Server.MapPath("../Uploads/" + image1.FileName)); img1Path = "../Uploads/" + image1.FileName;
        }
        if (image2 != null && image2.ContentLength > 0)
        {
            image2.SaveAs(Server.MapPath("../Uploads/" + image2.FileName)); img2Path = "../Uploads/" + image2.FileName;
        }
        if (image3 != null && image3.ContentLength > 0)
        {
            image3.SaveAs(Server.MapPath("../Uploads/" + image3.FileName)); img3Path = "../Uploads/" + image3.FileName;
        }
        if (image4 != null && image4.ContentLength > 0)
        {
            image4.SaveAs(Server.MapPath("../Uploads/" + image4.FileName)); img4Path = "../Uploads/" + image4.FileName;
        }
        if (image5 != null && image5.ContentLength > 0)
        {
            image5.SaveAs(Server.MapPath("../Uploads/" + image5.FileName)); img5Path = "../Uploads/" + image5.FileName;
        }


        var AccesoriesId = HttpContext.Current.Request.Form["Accessores"];
        var Status = HttpContext.Current.Request.Form["Status"];



        try
        {
             mycon();

            string query = "UPDATE PostVehicleTbl SET VehicleTitle=@VeTitle, VehicleTypeId=@VeTypeId, SubVehicleTypeId=@SubVeTypeId, BrandId=@BraId, PerdayPrice=@PerDayP, FuelTypeId=@FuelTId, VehicleOverView=@VeOverV, ModelYear=@modelY, SeatingCapacity=@SeatCap, AccesoriesId=@AccessId, Status=@st";

            if (img1Path != null)
            {
                query += ", Image1=@img1";

            }
            if (img2Path != null)
            {
                query += ", Image2=@img2";

            }
            if (img3Path != null)
            {
                query += ", Image3=@img3";

            }
            if (img4Path != null)
            {
                query += ", Image4=@img4";

            }
            if (img5Path != null)
            {
                query += ", Image5=@img5";

            }

            query += " WHERE PostVehicleId=@PostVehId";

            cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@VeTitle", VehicleTitle);
            cmd.Parameters.AddWithValue("@VeTypeId", VehicleTypeId);
            cmd.Parameters.AddWithValue("@SubVeTypeId", SubVehicleTypeId);
            cmd.Parameters.AddWithValue("@BraId", BrandId);
            cmd.Parameters.AddWithValue("@PerDayP", perdayprice);
            cmd.Parameters.AddWithValue("@FuelTId", FuelTypeId);
            cmd.Parameters.AddWithValue("@VeOverV", VehicleOverView);
            cmd.Parameters.AddWithValue("@modelY", Modelyear);
            cmd.Parameters.AddWithValue("@SeatCap", SeatingCapacity);
            if (img1Path != null)
            {
                cmd.Parameters.AddWithValue("@img1", img1Path);

            }
            if (img2Path != null)
            {

                cmd.Parameters.AddWithValue("@img2", img2Path);

            }
            if (img3Path != null)
            {

                cmd.Parameters.AddWithValue("@img3", img3Path);

            }
            if (img4Path != null)
            {

                cmd.Parameters.AddWithValue("@img4", img4Path);

            }
            if (img5Path != null)
            {

                cmd.Parameters.AddWithValue("@img5", img5Path);

            }


            cmd.Parameters.AddWithValue("@AccessId", AccesoriesId);
            cmd.Parameters.AddWithValue("@st", Status);
            cmd.Parameters.AddWithValue("@PostVehId", PostVehicleId);


            cmd.ExecuteNonQuery();



        }
        catch (Exception Ex)
        {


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

    // Delete Post Vehicle Method
    [WebMethod]
    public string PostVehicleDelete(string PostVehicleId)
    {

        try
        {
            mycon();

            cmd = new SqlCommand("Delete  From PostVehicleTbl where PostVehicleId=@PostVeId ", con);
            cmd.Parameters.AddWithValue("@PostVeId", PostVehicleId);

            cmd.ExecuteNonQuery();
            return "Delete SunccessFully!";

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
         

        }
    }

}
