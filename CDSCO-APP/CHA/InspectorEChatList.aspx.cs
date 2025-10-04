using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CHA;
using FSSAI_ImportLogin;
using FSSAI_Officer;

public partial class CHA_InspectorEChatList : System.Web.UI.Page
{
    string IECODE;
    string commonDocId = null;


    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "CHA")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["LicenseNo"] != null)
        {
            IECODE = Session["LicenseNo"].ToString();
        }
        else
        {
            Response.Redirect("../logout.aspx");
        }

        if (!IsPostBack)
        {
            bindApplication();
        }
    }

    /// <summary>
    /// Purpose : Bind application for Clarifation.
    /// Created by : FICS Development Team.
    /// Created on : Feb 2011
    /// 27/08/2012 : Comments Added By Bhanu
    /// </summary>

    void bindApplication()
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindApplicationForEchat(IECODE);
            client.Close();

            Session["dtGrid"] = ds.Tables[4];
            gvApplications.DataSource = ds.Tables[3];
            gvApplications.DataBind();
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
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }
    }
    /// <summary>
    /// Purpose :               : To Bind the grid with added dtattable column.
    /// Created by              : FICS Development Team
    /// Created on              : July, 2011
    /// Modification History    : Comments Added By Bhanu on 27-08-2012.
    /// </summary>

    protected void gvApplications_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                GridView gvAppDetails = (GridView)e.Row.FindControl("gvAppDetails");
                string lblAppID = ((HiddenField)e.Row.FindControl("hdn_CID")).Value;
                Session["CID_A"] = lblAppID.ToString();

                DataTable dtGrid = (DataTable)Session["dtGrid"];
                string expression = "C_ID = '" + lblAppID.ToString() + "'";
                DataRow[] foundrows;
                foundrows = dtGrid.Select(expression);
                DataTable dt = new DataTable();

                DataColumn Importer = new DataColumn("Importer");
                dt.Columns.Add(Importer);

                DataColumn BOE = new DataColumn("BOEDate");
                dt.Columns.Add(BOE);

                DataColumn HS = new DataColumn("HS");
                dt.Columns.Add(HS);

                DataColumn Prd = new DataColumn("PRDCTS");
                dt.Columns.Add(Prd);

                for (int i = 0; i < foundrows.Length; i++)
                {
                    dt.Rows.Add(foundrows[i]["Importer"].ToString(), foundrows[i]["BOEDate"].ToString(), foundrows[i]["HS"].ToString(), foundrows[i]["PRDCTS"].ToString());
                }

                gvAppDetails.DataSource = dt;
                gvAppDetails.DataBind();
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
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    /// <summary>
    /// Purpose :               : To process for clarification..
    /// Created by              : FICS Development Team
    /// Created on              : July, 2011
    /// Modification History    : Comments Added By Bhanu on 27-08-2012.
    /// </summary>

    protected void lnkProcess_Click(object sender, EventArgs e)
    {
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            LinkButton lnk = (LinkButton)sender;
            GridViewRow Row = (GridViewRow)lnk.NamingContainer;
            HiddenField hdn = (HiddenField)Row.FindControl("hdn_CID");
            HiddenField hdnHSCODE = (HiddenField)Row.FindControl("hdnHSCODE");
            HiddenField hdnCreatedby = (HiddenField)Row.FindControl("hdnCreatedby");
            HiddenField hdnInsp = (HiddenField)Row.FindControl("hdnInsp");
            Label Labl_PADR = (Label)Row.FindControl("Labl_PADR"); //-Added By Nandan Rai date 21/01/2016 for show PADR or NON PADR
            Session["CID_A"] = hdn.Value;
            Session["HSCODE"] = hdnHSCODE.Value;
            Session["AppliedBy"] = hdnCreatedby.Value;
            Session["InspectorID"] = hdnInsp.Value;
            Response.Redirect("e_Chatbox.aspx");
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
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    protected void lnk_AppView_Click(object sender, EventArgs e)
    {
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            LinkButton lnk = (LinkButton)sender;
            GridViewRow Row = (GridViewRow)lnk.NamingContainer;
            HiddenField hdn = (HiddenField)Row.FindControl("hdn_CID");
            Session["CID_A"] = hdn.Value;
            Response.Redirect("ViewApp.aspx");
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
        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }
    protected void gvApplications_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvApplications.PageIndex = e.NewPageIndex;
        bindApplication();
    }
}
