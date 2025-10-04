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
using System.Globalization;
using FSSAI_Officer;
using FSSAI_ImportLogin;


public partial class AO_NotInScope_ListRejNOC : System.Web.UI.Page
{
    static int dir;
    string consignmentID = "", SourceC = "", FromDate = "", Todate = "";
    static bool Sflag;
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (!Page.IsPostBack)
        {
            BindYear();
            ddlYear.SelectedValue = DateTime.Now.Year.ToString();
            bindApplication();
            dir = 1;
        }
 }  
    void bindApplication()
    {
        /// <summary>
        /// Purpose                     : To Get the list of application for rejected NOC.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.BindNotinScopeRejectedScrutiny(Session["AOID"].ToString(), ddlYear.SelectedValue);
            client.Close();
            Sflag = true;
            gvApplication.DataSource = ds.Tables[0];
            gvApplication.DataBind();

            drpSrchSourceCountry.DataSource = ds.Tables[1];
            drpSrchSourceCountry.DataTextField = "Country_Name";
            drpSrchSourceCountry.DataValueField = "Country_Code";
            drpSrchSourceCountry.DataBind();
            drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));
        }

        catch (Exception Ex)
        {

            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C704')", true);

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }

    }
    protected void gvApplication_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvApplication.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            bindApplication();
        }
        else
        {
            Search();
        }

    }
  
    protected void lnkReport_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : lnkReport link button click event to use to display the LAB  report of the application.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            LinkButton lnkReport = (LinkButton)sender;

            HiddenField hdnAppID = (HiddenField)lnkReport.FindControl("hdnAppID");
            HiddenField hdnHS = (HiddenField)lnkReport.FindControl("hdnHS");
            HiddenField hdnItem = (HiddenField)lnkReport.FindControl("hdnItem");
            HiddenField hdnBOE = (HiddenField)lnkReport.FindControl("hdnBOE");

            //DataTable d1 = (DataTable)Session["Details"];
            //DataRow[] foundrows = d1.Select(" App_ID = '" + hdnAppID.Value + "' AND HS = '" + hdnHS.Value + "' AND Item='" + hdnItem.Value + "'");


            //Session["BOE"] = foundrows[0].ItemArray[1].ToString();
            //Session["HS"] = foundrows[0].ItemArray[8].ToString();
            //Session["App_ID"] = foundrows[0].ItemArray[9].ToString();
            //Session["Item"] = foundrows[0].ItemArray[2].ToString();
            Session["BOE"] = hdnBOE.Value;
            Session["HS"] = hdnHS.Value;
            Session["App_ID"] = hdnAppID.Value;
            Session["Item"] = hdnItem.Value;

           //--Code Added by vishwa For Bulk Import Without BOE

            HiddenField hdnSr_Num = (HiddenField)lnkReport.FindControl("hdnSr_Num");
            Session["hdnSr_Num"] = hdnSr_Num.Value;

            Response.Redirect("ViewLabDetals.aspx");
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C704')", true);
        }

    }
    
    protected void lnkNOC_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : lnkNOC link button click event to use to display the NOC of the application which has been rejected.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            LinkButton lnkNOC = (LinkButton)sender;
            HiddenField hdnBOE = (HiddenField)lnkNOC.FindControl("hdnBOE");
            HiddenField hdnAppID = (HiddenField)lnkNOC.FindControl("hdnAppID");
            HiddenField hdnHS = (HiddenField)lnkNOC.FindControl("hdnHS");
            HiddenField hdnItem = (HiddenField)lnkNOC.FindControl("hdnItem");
            HiddenField hdnNCCDt = (HiddenField)lnkNOC.FindControl("hdnNCCDt");
            HiddenField hdnStatus = (HiddenField)lnkNOC.FindControl("hdnStatus");
            //DataTable d2 = (DataTable)Session["Details"];
            //DataRow[] foundrows = d2.Select(" App_ID = '" + hdnAppID.Value + "' AND HS = '" + hdnHS.Value + "' AND Item='" + hdnItem.Value + "'");

            this.Context.Items["App_ID"] = hdnAppID.Value;
            this.Context.Items["HS"] = hdnHS.Value;
            this.Context.Items["BOE"] = hdnBOE.Value;
            this.Context.Items["Item"] = hdnItem.Value;
           
            DateTimeFormatInfo format = new DateTimeFormatInfo();
            format.ShortDatePattern = "dd/MM/yyyy";
            string CheckDt = "14/04/2013";
            DateTime NocCheckDt = DateTime.Parse(CheckDt, format);
            DateTime NocDate = DateTime.Parse(hdnNCCDt.Value.ToString(), format);
            if (NocDate < NocCheckDt)
            {
                //Response.Redirect("Rej_CertificateOld.aspx", false);
                Server.Transfer("Rej_CertificateOld.aspx", true);
            }
            else
            {
                // Added by mansi on 07.08.2018
                if (hdnStatus.Value == "Reject")
                {
                    Server.Transfer("NCC_Certificate.aspx", true);
                }
                else
                    // Ended by mansi  on 07.08.2018
                    Server.Transfer("NotInScope_NCC_Certificate.aspx", true);
                //Response.Redirect("NotInScope_NCC_Certificate.aspx", false);

            }


        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C704')", true);
        }


    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }
    void Search()
    {
        /// <summary>
        /// Purpose                     : To Get the list of application for rejected NOC(After Search).
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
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

        if (TxtBOE.Text == "Bill of Entry" || TxtBOE.Text == "")
        {
            MyProp.BOE = "";
        }

        else
        {
            MyProp.BOE = TxtBOE.Text.Trim();
        }

        MyProp.AOID = Session["AOID"].ToString();
        MyProp.ConsignmentID = consignmentID;
        MyProp.Country = SourceC;
        MyProp.AppliedFDate = FromDate;
        MyProp.AppliedTDate = Todate;
        MyProp.Year = ddlYear.SelectedValue;

        try
        {
            client.Open();
            ds = client.SearchBindNotinScopeRejectedScrutiny(MyProp);
            Sflag = false;
            client.Close();
            gvApplication.DataSource = ds.Tables[0];
            gvApplication.DataBind();

        }
        catch (Exception Ex)
        {

            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred : An error occurred while loading the page.Error Code : C704')", true);

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }
    }
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        ddlYear.SelectedValue = "0";
        bindApplication();
        ResetSearch();
    }
    void ResetSearch()
    {
        /// <summary>
        /// Purpose                     : This used to Reset all search control.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        txtSrchAppID.Text = "";
        txtSrchFDate.Text = "";
        txtSrchTDate.Text = "";
        drpSrchSourceCountry.SelectedValue = "0";
        TxtBOE.Text = "";
        ddlYear.SelectedValue = "0";
    }
    protected void gvApplication_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        gvApplication.PageIndex = e.NewSelectedIndex;
        bindApplication();
    }
    protected void gvApplication_Sorting(object sender, GridViewSortEventArgs e)
    {
        if (Sflag == true)
        {
            bindApplication();
        }
        else
        {
            Search();
        }
        DataTable ds = (DataTable)gvApplication.DataSource;
        DataTable dtSortTable = ds;

        if (dtSortTable != null)
        {
            if (dir == 1)
            {
                e.SortDirection = SortDirection.Ascending;
            }
            else
            {
                e.SortDirection = SortDirection.Descending;
            }

            DataView dvSortedView = new DataView(dtSortTable);
            dvSortedView.Sort = e.SortExpression + " " + getSortDirectionString(e.SortDirection);

            gvApplication.DataSource = dvSortedView;
            gvApplication.DataBind();

            Session["SortedView"] = dvSortedView;
        }
    }
    private string getSortDirectionString(SortDirection sortDireciton)
    {
        /// <summary>
        /// Purpose                     : This function used to shorting of data.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Saurabh on 27-08-2012.
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        string newSortDirection = String.Empty;
        if (sortDireciton == SortDirection.Ascending)
        {
            newSortDirection = "ASC";
            dir = 2;
        }
        else
        {
            newSortDirection = "DESC";
            dir = 1;
        }
        return newSortDirection;
    }
    protected void btn_ListNOC_Click(object sender, EventArgs e)
    {

    }

    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        MPE1.Hide();
        Response.Redirect("NotInScope_ListRejNOC.aspx");

    }
    protected void lnkViewDetails_Click(object sender, EventArgs e)
    {
        MPE1.Show();
        LinkButton lnkNOC = (LinkButton)sender;
        HiddenField hdnAppID = (HiddenField)lnkNOC.FindControl("hdnAppID");
        bindApplicationDetailsNotinScope(hdnAppID.Value);
    }

    void bindApplicationDetailsNotinScope(string ConignmentID)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.bindApplicationDetailsNotinScope(Session["AOID"].ToString(), ConignmentID);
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

    void BindYear()
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindYear();
            client.Close();
            Sflag = true;
            ddlYear.DataSource = ds.Tables[0];
            ddlYear.DataTextField = "YEAR";
            ddlYear.DataValueField = "YEAR";
            ddlYear.DataBind();
            ddlYear.Items.Insert(0, new ListItem("Select", "0"));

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
