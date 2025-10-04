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
using System.IO;

public partial class AO_EChatList : System.Web.UI.Page
{
    string LicenseNo;


    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "FAO")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["AOID"] == null)
        {
            Response.Redirect("~/AOLogin.aspx");
        }
        else
        {
            LicenseNo = Session["AOID"].ToString();
            if (!IsPostBack)
            {
                bindApplication();
            }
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
            ds = client.BindApplicationForEchat(Session["AOID"].ToString(),"");
            client.Close();

            Session["dsDetails"] = ds.Tables[1];
            gvApplications.DataSource = ds.Tables[0];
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
        if (e.Row.RowType == DataControlRowType.DataRow)

        {
            HiddenField hdnToAssigned = (HiddenField)e.Row.FindControl("hdnToAssigned");
            Label lblDeniedbyTO = (Label)e.Row.FindControl("lblDeniedbyTO");
            //Panel pnl = (Panel)e.Row.FindControl("pnl");
            if (!string.IsNullOrEmpty(hdnToAssigned.Value))
            {
                if (hdnToAssigned.Value == "Denied")
                {
                    lblDeniedbyTO.Visible = true;
                    lblDeniedbyTO.Text = "[Denied by TO]";
                    //pnl.Visible = true;
                }
                if (hdnToAssigned.Value == "Recalled")
                {
                    lblDeniedbyTO.Visible = true;
                    lblDeniedbyTO.Text = "[Recalled by AO]";
                    //pnl.Visible = true;
                }

            }
            else
            {
                lblDeniedbyTO.Visible = false;
                //pnl.Visible = false;
            }
            Image img = (Image)e.Row.FindControl("img_Cnt");
            string path = img.ImageUrl.ToString();
            if (!(File.Exists(Server.MapPath(path))))
            {
                img.ImageUrl = "../Country/22.gif";
            }

            GridView Products = (GridView)e.Row.FindControl("grd_Products");
            HiddenField hdnCID = (HiddenField)e.Row.FindControl("hdnAppID1");

            string expression = "App_ID = '" + hdnCID.Value + "'";
            DataRow[] foundrows;
            DataTable dtDet = (DataTable)Session["dsDetails"];
            foundrows = dtDet.Select(expression);
            DataTable dt = new DataTable();

            DataColumn IMP = new DataColumn("IMP");
            dt.Columns.Add(IMP);

            DataColumn BOE = new DataColumn("BOE");
            dt.Columns.Add(BOE);

            DataColumn BOED = new DataColumn("BOED");
            dt.Columns.Add(BOED);

            DataColumn PRD = new DataColumn("PRD");
            dt.Columns.Add(PRD);

            DataColumn HS = new DataColumn("HS");
            dt.Columns.Add(HS);


            DataColumn ITM = new DataColumn("ITM");
            dt.Columns.Add(ITM);

            DataColumn CNTR = new DataColumn("CNTR");
            dt.Columns.Add(CNTR);


            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["IMP"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["BOED"].ToString(), foundrows[i]["PRD"].ToString(), foundrows[i]["HS"].ToString(), foundrows[i]["ITM"].ToString(), foundrows[i]["CNTR"].ToString() );
            }

            Products.DataSource = dt;
            Products.DataBind();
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
            HiddenField hdn = (HiddenField)Row.FindControl("hdnAppIDL");
            HiddenField hdnHSCODE = (HiddenField)Row.FindControl("hdnHSCODE");
            HiddenField hdnCreatedby = (HiddenField)Row.FindControl("hdnCreatedby");
            HiddenField hdnInsp = (HiddenField)Row.FindControl("hdnInsp");
            Label Labl_PADR = (Label)Row.FindControl("Labl_PADR"); //-Added By Nandan Rai date 21/01/2016 for show PADR or NON PADR
            Session["CID_A"] = hdn.Value;
           // Session["HSCODE"] = hdnHSCODE.Value;
           // Session["AOID"] = hdnCreatedby.Value;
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

    protected void lnkeChat_Click(object sender, EventArgs e)
    {
        LinkButton lnkeChat = (LinkButton)sender;
        HiddenField hdnCID = (HiddenField)lnkeChat.FindControl("hdnCID");
        HiddenField hdnCHA = (HiddenField)lnkeChat.FindControl("hdnCreatedby");
        HiddenField hdnInsp = (HiddenField)lnkeChat.FindControl("hdnInsp");

        Session["CID_A"] = hdnCID.Value;
        //Session["HSCODE"] = hdnHS.Value;
        Session["AppliedBy"] = hdnCHA.Value;
        Session["InspectorID"] = hdnInsp.Value;
        Response.Redirect("e_Chatbox.aspx");
    }

    protected void BtnSearch_Click(object sender, EventArgs e)
    {
        bindSearch();
    }
    void bindSearch()
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            string BOE = "";
            if (txtBoe.Text == "")
            {
                BOE = "";
            }
            else
            {
                BOE = txtBoe.Text;
            }

            client.Open();
            ds = client.BindApplicationForEchat(Session["AOID"].ToString(), txtBoe.Text);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0 && ds.Tables[1].Rows.Count > 0)
            {
                Session["dsDetails"] = ds.Tables[1];
                gvApplications.DataSource = ds.Tables[0];
                gvApplications.DataBind();
                ViewState["CustomFlag"] = ds.Tables[0].Rows[0]["CustomFlag"].ToString();
            }
            else
            {
                gvApplications.DataSource = ds.Tables[0];
                gvApplications.DataBind();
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
            ds.Dispose();
            ds = null;
        }
    }

    protected void BtnShowAll_Click(object sender, EventArgs e)
    {
        bindSearchShowall();
    }

    void bindSearchShowall()
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            txtBoe.Text = "";

            client.Open();
            //ds = client.Get_DraftApplications(Session["AOID"].ToString(), BOE.ToString());
            ds = client.BindApplicationForEchat(Session["AOID"].ToString(), txtBoe.Text);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0 && ds.Tables[1].Rows.Count > 0)
            {
                Session["dsDetails"] = ds.Tables[1];
                gvApplications.DataSource = ds.Tables[0];
                gvApplications.DataBind();
                ViewState["CustomFlag"] = ds.Tables[0].Rows[0]["CustomFlag"].ToString();
            }
            else
            {
                gvApplications.DataSource = ds.Tables[0];
                gvApplications.DataBind();
            }
            txtBoe.Text = string.Empty;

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

}
