using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.IO;
using AdminReport;
using FSSAI_ImportLogin;
using FSSAI_Officer;

public partial class AO_Reports : System.Web.UI.Page
{
    static int dir;
    string consignmentID = "", SourceC = "", FromDate = "", Todate = "", BOES = "", IECODES = "", HSCode = "", Manufacturer = "", DrugName = "", PortName = "", CountryOrigin = "";
    static bool Sflag;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BindPageData();
            
        }

    }


    void BindPageData()
    {
        /// <summary>
        /// Purpose                     : To List Of Application(s) For Which scrutiny to be generated.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.
        /// </summary>
        Div1.Visible = false;
        lbl_Div1.Text = "";
        //Fieldset2.Visible = true;
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindNewAppForProcess(Session["AOID"].ToString());
            client.Close();
            Sflag = true;
            Session["Details1"] = ds.Tables[1];

            Session["MainDs"] = ds.Tables[0];
            // grd_AllNew.DataSource = ds.Tables[0];
            //grd_AllNew.DataBind();

            drpSrchSourceCountry.DataSource = ds.Tables[2];
            drpSrchSourceCountry.DataTextField = "Country_Name";
            drpSrchSourceCountry.DataValueField = "Country_Code";
            drpSrchSourceCountry.DataBind();
            drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));

            ddlCountryOrgin.DataSource = ds.Tables[2];
            ddlCountryOrgin.DataTextField = "Country_Name";
            ddlCountryOrgin.DataValueField = "Country_Code";
            ddlCountryOrgin.DataBind();
            ddlCountryOrgin.Items.Insert(0, new ListItem("Select", "0"));

            txtPortName.DataSource = ds.Tables[4];
            txtPortName.DataTextField = "port_name";
            txtPortName.DataValueField = "port_id";
            txtPortName.DataBind();
            txtPortName.Items.Insert(0, new ListItem("Select", "0"));


        }
        catch (Exception Ex)
        {
            Div1.Visible = true;
            lbl_Div1.Text = "An error occourred while loading the data, Please try again later.".ToUpper();
            //Fieldset2.Visible = false;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();

        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
    //protected void grd_AllNew_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    if (e.Row.RowType == DataControlRowType.DataRow)

    //    {
    //        HiddenField hdnToAssigned = (HiddenField)e.Row.FindControl("hdnToAssigned");
    //        Label lblDeniedbyTO = (Label)e.Row.FindControl("lblDeniedbyTO");
    //        //Panel pnl = (Panel)e.Row.FindControl("pnl");
    //        if (!string.IsNullOrEmpty(hdnToAssigned.Value))
    //        {
    //            if (hdnToAssigned.Value == "Denied")
    //            {
    //                lblDeniedbyTO.Visible = true;
    //                lblDeniedbyTO.Text = "[Denied by TO]";
    //                //pnl.Visible = true;
    //            }
    //            if (hdnToAssigned.Value == "Recalled")
    //            {
    //                lblDeniedbyTO.Visible = true;
    //                lblDeniedbyTO.Text = "[Recalled by AO]";
    //                //pnl.Visible = true;
    //            }

    //        }
    //        else
    //        {
    //            lblDeniedbyTO.Visible = false;
    //            //pnl.Visible = false;
    //        }
    //        Image img = (Image)e.Row.FindControl("img_Cnt");
    //        string path = img.ImageUrl.ToString();
    //        if (!(File.Exists(Server.MapPath(path))))
    //        {
    //            img.ImageUrl = "../Country/22.gif";
    //        }

    //        GridView Products = (GridView)e.Row.FindControl("grd_Products");
    //        HiddenField hdnCID = (HiddenField)e.Row.FindControl("hdnAppID1");

    //        string expression = "ConsignmentID = '" + hdnCID.Value + "'";
    //        DataRow[] foundrows;
    //        DataTable dtDet = (DataTable)Session["Details1"];
    //        foundrows = dtDet.Select(expression);
    //        DataTable dt = new DataTable();

    //        DataColumn IMP = new DataColumn("IMP");
    //        dt.Columns.Add(IMP);

    //        DataColumn BOE = new DataColumn("BOE");
    //        dt.Columns.Add(BOE);

    //        DataColumn BOED = new DataColumn("BOED");
    //        dt.Columns.Add(BOED);

    //        DataColumn PRD = new DataColumn("PRD");
    //        dt.Columns.Add(PRD);

    //        DataColumn HS = new DataColumn("HS");
    //        dt.Columns.Add(HS);


    //        DataColumn ITM = new DataColumn("ITM");
    //        dt.Columns.Add(ITM);

    //        DataColumn CNTR = new DataColumn("CNTR");
    //        dt.Columns.Add(CNTR);


    //        DataColumn DrugMedicalCosmetics = new DataColumn("DrugMedicalCosmetics");
    //        dt.Columns.Add(DrugMedicalCosmetics);

    //        DataColumn ManufacturerDetails = new DataColumn("ManufacturerDetails");
    //        dt.Columns.Add(ManufacturerDetails);


    //        DataColumn CountryOPM = new DataColumn("CountryOPM");
    //        dt.Columns.Add(CountryOPM);

    //        DataColumn IECODE = new DataColumn("IECODE");
    //        dt.Columns.Add(IECODE);



    //        for (int i = 0; i < foundrows.Length; i++)
    //        {
    //            dt.Rows.Add(foundrows[i]["IMP"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["BOED"].ToString(), foundrows[i]["PRD"].ToString(), foundrows[i]["HS"].ToString(), foundrows[i]["ITM"].ToString(), foundrows[i]["CNTR"].ToString(), foundrows[i]["DrugMedicalCosmetics"].ToString(), foundrows[i]["ManufacturerDetails"].ToString(), foundrows[i]["CountryOPM"].ToString(),foundrows[i]["IECODE"].ToString());
    //        }

    //        Products.DataSource = dt;
    //        Products.DataBind();
    //    }
    //}

    protected void grd_AllNew_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_AllNew.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            BindPageData();
        }
        else
        {
            Search();
        }
    }


    protected void btnSearch_Click(object sender, EventArgs e)
    {

        Search();
    }

    void Search()
    {
        /// <summary>
        /// Purpose                     : To List Of Application(s) For Which scrutiny to be generated(After Search).
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.
        /// </summary>

        if (txtSrchFDate.Text == "" && txtSrchFDate.Text == "")
        {
            Div1.Visible = true;
            lbl_Div1.Text = "Kindly Enter From Date and To Date";
        }
        else
        {
            Div1.Visible = false;
            lbl_Div1.Text = "";
            FSSAI_OfficerClient client = new FSSAI_OfficerClient();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            CommonFunctions CF = new CommonFunctions();
            FSSAIProperty MyProp = new FSSAIProperty();
            if (txtSrchAppID.Text == "" || txtSrchAppID.Text == "ICA2012110000XXXX")
            {
                consignmentID = "";
            }
            else
            {
                consignmentID = txtSrchAppID.Text.Trim();
            }

            if (txtSrchFDate.Text == "" || txtSrchFDate.Text == "DD/MM/DDDD")
            {
                FromDate = "";
            }
            else
            {
                FromDate = txtSrchFDate.Text;
            }

            if (txtSrchTDate.Text == "" || txtSrchTDate.Text == "DD/MM/DDDD")
            {
                Todate = "";
            }

            else
            {
                Todate = txtSrchTDate.Text;
            }
            if (drpSrchSourceCountry.SelectedValue.ToString() == "0")
            {
                SourceC = "";
            }
            else
            {
                SourceC = drpSrchSourceCountry.SelectedValue.ToString();
            }
            if (txtBOES.Text == "6788XXX")
            {
                BOES = "";
            }
            else
            {
                BOES = txtBOES.Text;
            }

            if (txtIECODS.Text == "0306001XXX")
            {
                IECODES = "";
            }
            else
            {
                IECODES = txtIECODS.Text.Trim();
            }
            if (txtHSCode.Text == "")
            {
                HSCode = "";
            }
            else
            {
                HSCode = txtHSCode.Text;
            }
            if (txtManufacturer.Text == "")
            {
                Manufacturer = "";
            }
            else
            {
                Manufacturer = txtManufacturer.Text;
            }

            if (txtDrugName.Text == "")
            {
                DrugName = "";
            }
            else
            {
                DrugName = txtDrugName.Text;
            }

            if (txtPortName.SelectedValue.ToString() == "0")
            {
                PortName = "";
            }
            else
            {
                PortName = txtPortName.SelectedValue.ToString();
            }

            if (ddlCountryOrgin.SelectedValue.ToString() == "0")
            {
                CountryOrigin = "";
            }
            else
            {
                CountryOrigin = ddlCountryOrgin.SelectedValue.ToString();
            }

            MyProp.AOID = Session["AOID"].ToString();
            MyProp.ConsignmentID = consignmentID;
            MyProp.Country = SourceC;
            MyProp.IECode = IECODES;
            MyProp.BOE = BOES;
            MyProp.HS = HSCode;
            MyProp.Importer = Manufacturer;
            MyProp.AppliedFDate = FromDate;
            MyProp.AppliedTDate = Todate;
            MyProp.LabName = DrugName;
            MyProp.PortID = PortName;
            MyProp.CfsLocation = CountryOrigin;

            try
            {
                client.Open();
                DataSet ds = client.BindSearchReport(MyProp);
                client.Close();

                Sflag = false;
                Session["Details1"] = ds.Tables[1];
                Session["MainDs"] = ds.Tables[0];
                grd_AllNew.DataSource = ds.Tables[0];
                grd_AllNew.DataBind();
                linkExportExcel.Visible = true;
            }

            catch (Exception Ex)
            {
                Div1.Visible = true;
                lbl_Div1.Text = "An error occourred while loading the data, Please try again later.".ToUpper();
                //Fieldset2.Visible = false;
                string PageName = System.IO.Path.GetFileName(Request.Path);
                string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
                string ssn = Session["USERTYPE"].ToString();
                LGN.Open();
                int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
                LGN.Close();

            }
            finally
            {
                CF.WCFProxyHandlingContracts(ref client);
                CF.WCFProxyHandlingContracts(ref LGN);
            }
        }
    }
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindPageData();
        ResetSearch();
    }

    void ResetSearch()
    {
        txtSrchAppID.Text = "";
        txtDrugName.Text = "";
        txtHSCode.Text = "";
        txtBOES.Text = "";
        txtIECODS.Text = "";
        txtSrchFDate.Text = "";
        txtSrchTDate.Text = "";
        drpSrchSourceCountry.SelectedValue = "0";
        ddlCountryOrgin.SelectedValue = "0";
        txtPortName.SelectedValue = "0";
        txtManufacturer.Text = "";
    }



    protected void linkExportExcel_Click(object sender, EventArgs e)
    {

        grd_AllNew.Visible = true;
        Response.Clear();
        Response.ClearHeaders();
        string attachment = "attachment; filename=Reportdetails.xls";
        Response.Charset = "UTF-8";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        Response.ContentType = "application/ms-excel";
        StringWriter sw = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(sw);
        grd_AllNew.RenderControl(htw);
        Response.Write(sw.ToString());
        Response.End();
        grd_AllNew.Visible = false;
    }
    //public override void VerifyRenderingInServerForm(Control control)
    //{
    //    return;
    //}

    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        MPE1.Hide();
        //Response.Redirect("Reports.aspx");

    }
    protected void lnkViewDetails_Click(object sender, EventArgs e)
    {
        MPE1.Show();
        LinkButton lnkNOC = (LinkButton)sender;
        HiddenField hdnAppID = (HiddenField)lnkNOC.FindControl("hdnAppIDL");
        BindReportsViewDetail(hdnAppID.Value);
    }

    void BindReportsViewDetail(string ConignmentID)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.BindReportsViewDetail(Session["AOID"].ToString(), ConignmentID);
            client.Close();
            Sflag = true;
            grd_Products.DataSource = ds.Tables[0];
            grd_Products.DataBind();

        }

        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }

    }

}
