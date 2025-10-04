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
using FSSAI_Officer;
using FSSAI_ImportLogin;

public partial class AO_ListScrRejected : System.Web.UI.Page
{
    static int dir;
    string consignmentID = "", SourceC = "", FromDate = "", Todate = "", BOES = "", IECODES = "", BOEFrmDate = "", BOEToDate = "", Year="";
    static bool Sflag;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (!IsPostBack)
        {
            BindYear();
            ddlYear.SelectedValue = DateTime.Now.Year.ToString();
            GetRejectedListOfApplication();
            dir = 1;
        }
     
    }
    void GetRejectedListOfApplication()
    {
        /// <summary>
        /// Purpose                     : To get the reject/Accept application(s)
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.BindRejectedAppForProcess(Session["AOID"].ToString(), ddlYear.SelectedValue);
            client.Close();
            Sflag = true;
            Session["PRDDetails"] = ds.Tables[4];
            grd_AllScrRejected.DataSource = ds.Tables[3];
            grd_AllScrRejected.DataBind();

            drpSrchSourceCountry.DataSource = ds.Tables[2];

            drpSrchSourceCountry.DataValueField = "Country_Code";
            drpSrchSourceCountry.DataTextField = "Country_Name";
            drpSrchSourceCountry.DataBind();
            drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));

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
        }

    }
    //protected void grd_AllScrRejected_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    if (e.Row.RowType == DataControlRowType.DataRow)
    //    {
    //        GridView Products = (GridView)e.Row.FindControl("grd_Products");
    //        HiddenField hdnCID = (HiddenField)e.Row.FindControl("hdnAppID1");

    //        string expression = "ConsignmentID = '" + hdnCID.Value + "'";
    //        DataRow[] foundrows;
    //        DataTable dtDet = (DataTable)Session["PRDDetails"];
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

    //        for (int i = 0; i < foundrows.Length; i++)
    //        {
    //            dt.Rows.Add(foundrows[i]["IMP"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["BOED"].ToString(), foundrows[i]["PRD"].ToString(), foundrows[i]["HS"].ToString());
    //        }


    //        Products.DataSource = dt;
    //        Products.DataBind();
    //    }
    //}
    protected void grd_AllScrRejected_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_AllScrRejected.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            GetRejectedListOfApplication();
        }
        else
        {
            Search();
        }
    }
    protected void lnk_View_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;
        HiddenField hdnCID = (HiddenField)row.FindControl("hdnAppIDL");
        Session["CID_A"] = hdnCID.Value.ToString();
        Response.Redirect("AppView.aspx");

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }
    void Search()
    {
        /// <summary>
        /// Purpose                     : To search the reject/Accept application(s) details
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAIProperty MyProp = new FSSAIProperty();

        if (txtSrchAppID.Text == "" || txtSrchAppID.Text.Trim() == "ICA2012110000XXXX")
        {
            consignmentID = "";
        }
        else
        {
            consignmentID = txtSrchAppID.Text.Trim();
        }

        if (txtSrchFDate.Text == "" || txtSrchFDate.Text.Trim() == "DD/MM/YYYY")
        {
            FromDate = "";
        }
        else
        {
            FromDate = txtSrchFDate.Text;
        }

        if (txtSrchTDate.Text == "" || txtSrchTDate.Text.Trim() == "DD/MM/YYYY")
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
            BOES = txtBOES.Text.Trim();
        }

        if (txtIECODS.Text == "0306001XXX")
        {
            IECODES = "";
        }
        else
        {
            IECODES = txtIECODS.Text.Trim();
        }

        if (txtBOEFrmDate.Text == "" || txtBOEFrmDate.Text == "DD/MM/YYYY")
        {
            BOEFrmDate = "";
        }
        else
        {
            BOEFrmDate = txtBOEFrmDate.Text;
        }


        if (txtBOEToDate.Text == "" || txtBOEToDate.Text == "DD/MM/YYYY")
        {
            BOEToDate = "";
        }
        else
        {
            BOEToDate = txtBOEToDate.Text;
        }
        if (ddlYear.SelectedValue.ToString() == "0")
        {
            Year = "";
        }
        else
        {
            Year = ddlYear.SelectedValue.ToString();
        }

        MyProp.AOID = Session["AOID"].ToString();
        MyProp.ConsignmentID = consignmentID;
        MyProp.Country = SourceC;
        MyProp.BOE = BOES;
        MyProp.IECode = IECODES;
        MyProp.BOEFromDate = BOEFrmDate;
        MyProp.BOEToDate = BOEToDate;
        MyProp.AppliedFDate = FromDate;
        MyProp.AppliedTDate = Todate;
        MyProp.Year = Year;

        try
        {
            client.Open();
            DataSet ds = client.BindRejectedAppForProcessSearch(MyProp);
            client.Close();
            Sflag = false;
            Session["PRDDetails"] = ds.Tables[1];
            grd_AllScrRejected.DataSource = ds.Tables[0];
            grd_AllScrRejected.DataBind();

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
        }
    }
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        ddlYear.SelectedValue = "0";
        if (Sflag == true)
        {
            ResetSearch();
        }
        else
        {
            Search();
        }
        GetRejectedListOfApplication();
        
    }
    void ResetSearch()
    {
        /// <summary>
        /// Purpose                     : This function used to Reset all search control.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        txtBOEFrmDate.Text = "";
        txtBOES.Text = "";
        txtBOEToDate.Text = "";
        txtIECODS.Text = "";
        txtSrchAppID.Text = "";
        txtSrchFDate.Text = "";
        txtSrchTDate.Text = "";
        ddlYear.SelectedValue = "0";

    }
    protected void grd_AllScrRejected_Sorting(object sender, GridViewSortEventArgs e)
    {
        if (Sflag == true)
        {
            GetRejectedListOfApplication();
        }
        else
        {
            Search();
        }

        DataTable ds = (DataTable)grd_AllScrRejected.DataSource;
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

            grd_AllScrRejected.DataSource = dvSortedView;
            grd_AllScrRejected.DataBind();

            Session["SortedView"] = dvSortedView;
        }
    }
    private string getSortDirectionString(SortDirection sortDireciton)
    {
        /// <summary>
        /// Purpose                     : This function used to shorting of data.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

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

    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        MPE1.Hide();
        Response.Redirect("ListScrRejected.aspx");
    }
    protected void lnkViewDetails_Click(object sender, EventArgs e)
    {
        MPE1.Show();
        LinkButton lnkNOC = (LinkButton)sender;
        HiddenField hdnAppID = (HiddenField)lnkNOC.FindControl("hdnAppID1");
        BindListRejectedViewDetails(hdnAppID.Value);
    }

    void BindListRejectedViewDetails(string ConignmentID)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindRejectedAppForViewDetails(Session["AOID"].ToString(), ConignmentID);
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
