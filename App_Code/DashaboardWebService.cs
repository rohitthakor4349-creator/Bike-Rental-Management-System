using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using Newtonsoft.Json;

/// <summary>
/// Summary description for DashaboardWebService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
 [System.Web.Script.Services.ScriptService]
public class DashaboardWebService : System.Web.Services.WebService {


    SqlConnection con;
    SqlCommand cmd;
    SqlDataAdapter da;
    DataSet ds;

    void mycon()
    {

        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=|DataDirectory|\BikeRentalDataBase.mdf;Integrated Security=True");
        con.Open();
    }
    public DashaboardWebService () {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public string HelloWorld() {
        return "Hello World";
    }

    [WebMethod]

    public int TodayBooking()
    {
        try
        {
            mycon();

            cmd = new SqlCommand("SELECT COUNT(*) AS TodayOrders FROM BookingTbl WHERE CAST(Entrydate AS DATE) = CAST(GETDATE() AS DATE)",con);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if(ds.Tables[0].Rows.Count > 0)
            {
              return Convert.ToInt32(ds.Tables[0].Rows[0]["TodayOrders"].ToString());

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
                ds.Dispose();
            }
        }
    }



    [WebMethod]

    public int MonthBooking()
    {
        try
        {
            mycon();

            cmd = new SqlCommand("SELECT COUNT(*) AS MonthOrder FROM BookingTbl GROUP BY FORMAT(Entrydate, 'MMMM yyyy') ORDER BY MIN(Entrydate)", con);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                return Convert.ToInt32(ds.Tables[0].Rows[0]["MonthOrder"].ToString());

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
                ds.Dispose();
            }
        }
    }

    [WebMethod]

    public int YearBooking()
    {
        try
        {
            mycon();

            cmd = new SqlCommand("SELECT COUNT(*) AS YearlyOrderCount FROM BookingTbl GROUP BY YEAR(Entrydate)", con);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                return Convert.ToInt32(ds.Tables[0].Rows[0]["YearlyOrderCount"].ToString());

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
                ds.Dispose();
            }
        }
    }

    [WebMethod]

    public int FincialYearBooking()
    {
        try
        {
            mycon();

            cmd = new SqlCommand("SELECT CASE WHEN MONTH(Entrydate) >= 4 THEN CONCAT(YEAR(Entrydate), '-', YEAR(Entrydate) + 1) ELSE CONCAT(YEAR(Entrydate) - 1, '-', YEAR(Entrydate)) END AS FinancialYear, COUNT(*) AS OrderCount FROM BookingTbl GROUP BY  CASE  WHEN MONTH(Entrydate) >= 4  THEN CONCAT(YEAR(Entrydate), '-', YEAR(Entrydate) + 1) ELSE CONCAT(YEAR(Entrydate) - 1, '-', YEAR(Entrydate)) END ORDER BY FinancialYear", con);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                return Convert.ToInt32(ds.Tables[0].Rows[0]["OrderCount"].ToString());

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
                ds.Dispose();
            }
        }
    }
    
}
