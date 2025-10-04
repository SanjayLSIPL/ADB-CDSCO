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
using System.Web.Services;
using System.Collections.Generic;
using System.Text;
using System.IO;
using CHA;

public partial class AO_Issuenoc : System.Web.UI.Page
{
    static int dir;
    string AoID;
    string consignmentID = "", AppliedBy = "", InspectedBy = "", SourceC = "", FromDate = "", Todate = "", SampleID = "";
    static bool Sflag;
    string IMP_email = "";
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
        if (Session["AOID"] == null)
        {
            Response.Redirect("~/AOLogin.aspx");
        }
        else
        {
            AoID = Session["AOID"].ToString();

            if (!IsPostBack)
            {
                bindApplication();
                dir = 1;
            }
        }
    }
    void bindApplication()
    {
        /// <summary>
        /// Purpose                     : To bind the List of application for issue NOC.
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
            ds = client.BindListNOC(AoID);
            // Session["Details"] = ds.Tables[1];
            //  Session["SubDetails"] = ds.Tables[2];
            client.Close();
            gvApplication.DataSource = ds.Tables[0];
            gvApplication.DataBind();
            Sflag = true;
            drpSrchSourceCountry.DataSource = ds.Tables[3];
            drpSrchSourceCountry.DataTextField = "Country_Name";
            drpSrchSourceCountry.DataValueField = "Country_Code";
            drpSrchSourceCountry.DataBind();
            drpSrchSourceCountry.Items.Insert(0, new ListItem("Select", "0"));

            drp_Inspectors.DataSource = ds.Tables[4];
            drp_Inspectors.DataTextField = "INS";
            drp_Inspectors.DataValueField = "INID";
            drp_Inspectors.DataBind();
            drp_Inspectors.Items.Insert(0, new ListItem("-Select-", "0"));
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
    protected void gvApplication_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");
            GridView gvProducts = (GridView)e.Row.FindControl("gvProducts");

            DataTable dt = new DataTable();
            DataTable dtDetail = (DataTable)Session["Details"];
            DataRow[] foundrows = dtDetail.Select(" App_ID = '" + hdnAppID.Value + "' ");
            DataColumn dcAppID = new DataColumn("App_ID");
            dt.Columns.Add(dcAppID);

            DataColumn dcImporter = new DataColumn("Importer");
            dt.Columns.Add(dcImporter);

            DataColumn dcBOE = new DataColumn("BOE");
            dt.Columns.Add(dcBOE);

            DataColumn dcBOEDate = new DataColumn("BOEDate");
            dt.Columns.Add(dcBOEDate);

            DataColumn dcInsOff = new DataColumn("InsOff");
            dt.Columns.Add(dcInsOff);

            DataColumn dcPrd = new DataColumn("Prd");
            dt.Columns.Add(dcPrd);

            DataColumn dcStatus = new DataColumn("st");
            dt.Columns.Add(dcStatus);

            DataColumn dcinsOff = new DataColumn("InspOff");
            dt.Columns.Add(dcinsOff);

            DataColumn dcHS = new DataColumn("HS");
            dt.Columns.Add(dcHS);

            DataColumn Item = new DataColumn("Item");
            dt.Columns.Add(Item);

            DataColumn Imp = new DataColumn("IMP");
            dt.Columns.Add(Imp);

            DataColumn ITMDES = new DataColumn("ITMDES");
            dt.Columns.Add(ITMDES);

            DataColumn CFSLoc = new DataColumn("CFS");
            dt.Columns.Add(CFSLoc);

            DataColumn Lab = new DataColumn("LabName");
            dt.Columns.Add(Lab);

            // Sr_Num added by vishwa case of Bulk Import BOE

            DataColumn Sr_Num = new DataColumn("Sr_Num");
            dt.Columns.Add(Sr_Num);

            DataColumn SampleID = new DataColumn("SampleID");
            dt.Columns.Add(SampleID);
            DataColumn REJFLAG = new DataColumn("REJFLAG");
            dt.Columns.Add(REJFLAG);
            DataColumn RecallFlag = new DataColumn("RECALLFLAG");
            dt.Columns.Add(RecallFlag);

            DataColumn INSPNAME = new DataColumn("INSPNAME");
            dt.Columns.Add(INSPNAME);

            DataColumn NoofSample = new DataColumn("NoofSample");
            dt.Columns.Add(NoofSample);

            DataColumn TestResult = new DataColumn("TestResult");
            dt.Columns.Add(TestResult);

            DataColumn Createdby = new DataColumn("Createdby");
            dt.Columns.Add(Createdby);

            DataColumn INSPOFFICERID = new DataColumn("INSPOFFICERID");
            dt.Columns.Add(INSPOFFICERID);

            for (int i = 0; i < foundrows.Length; i++)
            {
                dt.Rows.Add(foundrows[i]["App_ID"].ToString(), foundrows[i]["Importer"].ToString(), foundrows[i]["BOE"].ToString(), foundrows[i]["BOEDate"].ToString(),
                foundrows[i]["InsOff"].ToString(), foundrows[i]["Prd"].ToString(), foundrows[i]["st"].ToString(), foundrows[i]["InspOff"].ToString(),
                foundrows[i]["HS"].ToString(), foundrows[i]["Item"].ToString(), foundrows[i]["IMP"].ToString(), foundrows[i]["ITMDES"].ToString(),
                foundrows[i]["CFS"].ToString(), foundrows[i]["LabName"].ToString(), foundrows[i]["Sr_Num"].ToString(), foundrows[i]["SampleID"].ToString(),
                foundrows[i]["REJFLAG"].ToString(), foundrows[i]["RECALLFLAG"].ToString(), foundrows[i]["INSPNAME"].ToString(), foundrows[i]["NoofSample"].ToString(), foundrows[i]["TestResult"].ToString(), foundrows[i]["Createdby"].ToString(), foundrows[i]["INSPOFFICERID"].ToString());
            }

            gvProducts.DataSource = dt;
            gvProducts.DataBind();
            #region===================== Merge Column===============================//

            foreach (DataRow dr in dt.Rows)
            {
                if (Convert.ToInt32(dr["NoofSample"].ToString()) > 1)
                {
                    for (int rowIndex = gvProducts.Rows.Count - 2; rowIndex >= 0; rowIndex--)
                    {
                        GridViewRow row = gvProducts.Rows[rowIndex];
                        GridViewRow previousRow = gvProducts.Rows[rowIndex + 1];

                        HiddenField row1 = (HiddenField)gvProducts.Rows[rowIndex].FindControl("hdnItem");
                        HiddenField previousRow1 = (HiddenField)gvProducts.Rows[rowIndex + 1].FindControl("hdnItem");
                        if (row1.Value == previousRow1.Value)
                        {
                            row.Cells[7].RowSpan = previousRow.Cells[7].RowSpan < 2 ? 2 :
                                                    previousRow.Cells[7].RowSpan + 1;
                            previousRow.Cells[7].Visible = false;
                        }

                    }
                }
            }
            #endregion

        }
    }
    protected void gvProducts_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnAppID = (HiddenField)e.Row.FindControl("hdnAppID");
            LinkButton lnkNoc = (LinkButton)e.Row.FindControl("lnk_deadApp");
            lnkNoc.Attributes.Add("OnClientClick", "javascript: return validate(" + hdnAppID.Value + ")");
            HyperLink lnkHy = (HyperLink)e.Row.FindControl("Hy");

            //*******Added By Jitendra as on 10.03.2015**********************//
            Label lblSampleID = (Label)e.Row.FindControl("lblSampleID");

            HiddenField hdnRejFlag = (HiddenField)e.Row.FindControl("hdnRejFlag");
            HiddenField hdnRecallFlag = (HiddenField)e.Row.FindControl("hdnRecallFlag");

            HyperLink HyTO = (HyperLink)e.Row.FindControl("HyTO");
            HyperLink HyAO = (HyperLink)e.Row.FindControl("HyAO");
            Label lblbrk = (Label)e.Row.FindControl("lblbrk");
            HiddenField hdnNoSam = (HiddenField)e.Row.FindControl("hdnNoSample");
            HiddenField hdnTestRSLT = (HiddenField)e.Row.FindControl("hdnTestRSLT");
            if (!string.IsNullOrEmpty(Convert.ToString(hdnRejFlag.Value)) && !string.IsNullOrEmpty(Convert.ToString(hdnRecallFlag.Value)))
            {

                if (hdnRejFlag.Value == "Y")
                {
                    HyTO.Visible = true;
                    HyAO.Visible = false;
                    lnkHy.Visible = false;
                    lblbrk.Visible = false;
                }
                else if (hdnRecallFlag.Value == "Y")
                {
                    HyTO.Visible = false;
                    HyAO.Visible = true;
                    lnkHy.Visible = false;
                    lblbrk.Visible = false;
                }
                else if (Convert.ToInt32(hdnNoSam.Value) == 1 && hdnTestRSLT.Value == "PASS")
                {

                    HyTO.Visible = false;
                    HyAO.Visible = false;
                    lnkHy.Visible = false;
                    lblbrk.Visible = false;
                }
                else
                {

                    HyTO.Visible = false;
                    HyAO.Visible = false;
                    lnkHy.Visible = false;
                    lblbrk.Visible = false;
                }
            }


            //***************************End**********************************//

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
    protected void lnkNOC_Click(object sender, EventArgs e)
    {
        LinkButton lnkNOC = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnkNOC.NamingContainer;
        HiddenField hdnBOE = (HiddenField)row.FindControl("hdnBOE");
        HiddenField hdnHS = (HiddenField)row.FindControl("hdnHS");
        HiddenField hdnAppID = (HiddenField)row.FindControl("hdnAppID");
        HiddenField hdnItem = (HiddenField)row.FindControl("hdnItem");
        HiddenField hdnCFS = (HiddenField)row.FindControl("hdnCFS");

        //--Code Added by vishwa For Bulk Import Without BOE

        HiddenField hdnSr_Num = (HiddenField)row.FindControl("hdnSr_Num");
        Session["hdnSr_Num"] = hdnSr_Num.Value;

        //------------------------------------------------------

        Session["CFS_NOC"] = hdnCFS.Value;
        Session["BOE"] = hdnBOE.Value;
        Session["HS"] = hdnHS.Value;
        Session["App_ID"] = hdnAppID.Value;
        Session["Item"] = hdnItem.Value;
        Session["RejRecomm"] = "N";

        Response.Redirect("NOC.aspx");

    }
    protected void lnk_deadApp_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To make the inactive to the application
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        LinkButton lnk = (LinkButton)sender;
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        HiddenField hdnApp = (HiddenField)lnk.FindControl("hdnAppID");

        string Chk = "2";
        string App_status = "D";
        string Appinactive_status = "31";
        try
        {
            client.Open();
            client.MakeActive_DeadApps(hdnApp.Value, Session["AOID"].ToString(), Chk, App_status, Appinactive_status);
            client.Close();
            bindApplication();
        }

        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            string MessageSN = Ex.Message + "On" + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MessageSN, ssn);
            LGN.Close();
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }
    void Search()
    {
        /// <summary>
        /// Purpose                     : To search the application(s) which noc is pending.
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAIProperty MyProp = new FSSAIProperty();
        DataSet ds = new DataSet();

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

        if (txtApplicantName.Text == "Company Name of Applicant")
        {
            AppliedBy = "";
        }
        else
        {
            AppliedBy = txtApplicantName.Text.Trim();
        }

        if (txtInspectedBy.Text == "Inspection Officer Name")
        {
            InspectedBy = "";
        }
        else
        {
            InspectedBy = txtInspectedBy.Text.Trim();
        }

        if (TxtBOE.Text == "Bill of Entry" || TxtBOE.Text == "")
        {
            MyProp.BOE = "";
        }

        else
        {
            MyProp.BOE = TxtBOE.Text.Trim();
        }
        if (txtSampleID.Text == "" || txtSampleID.Text == "Sample ID")
        {
            SampleID = "";
        }
        else
        {
            SampleID = txtSampleID.Text.Trim();
        }

        MyProp.AOID = AoID;
        MyProp.ConsignmentID = consignmentID;
        MyProp.AppliedBy = AppliedBy;
        MyProp.Inspector = InspectedBy;
        MyProp.Country = SourceC;
        MyProp.AppliedFDate = FromDate;
        MyProp.AppliedTDate = Todate;
        MyProp.SampleID = SampleID;
        try
        {
            client.Open();
            ds = client.SearchBindListNOC(MyProp);
            // Session["Details"] = ds.Tables[1];
            // Session["SubDetails"] = ds.Tables[2];
            //Sflag = false;
            client.Close();
            gvApplication.DataSource = ds.Tables[0];
            gvApplication.DataBind();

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
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        bindApplication();
        ResetSearch();
    }
    void ResetSearch()
    {
        txtApplicantName.Text = "";
        txtInspectedBy.Text = "";
        txtSrchAppID.Text = "";
        txtSrchFDate.Text = "";
        txtSrchTDate.Text = "";
        drpSrchSourceCountry.SelectedValue = "0";
        TxtBOE.Text = "";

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
    protected void btn_Save_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : To insert the TO assignment detail of the application(s)
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        SendMail mail = new SendMail();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            int i = client.SampleAssignTO("14", hdnSample.Value, drp_Inspectors.SelectedValue, txtRemark.Text, Session["AOID"].ToString());
            client.Close();

            if (i == 1)
            {
                SC_DIV.Visible = true;
                lbl_Success.Text = hdnSample.Value + " has been Assigned to " + drp_Inspectors.SelectedItem.Text; ;
                bindApplication();
            }
            else
            { SC_DIV.Visible = false; }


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

    protected void lnkeChat_Click(object sender, EventArgs e)
    {
        LinkButton lnkeChat = (LinkButton)sender;
        HiddenField hdnAppID = (HiddenField)lnkeChat.FindControl("hdnAppID");
        HiddenField hdnHS = (HiddenField)lnkeChat.FindControl("hdnHS");
        HiddenField hdnCHA = (HiddenField)lnkeChat.FindControl("hdnCHA");
        HiddenField hdnINSP = (HiddenField)lnkeChat.FindControl("hdnINSP");
        Session["InspectorID"] = hdnINSP.Value;
        Session["CID_A"] = hdnAppID.Value;
        Session["HSCODE"] = hdnHS.Value;
        Session["AppliedBy"] = hdnCHA.Value;
        Response.Redirect("e_Chatbox.aspx");
    }

    [WebMethod]

    public static UserDetails[] ShowLogDtails(string SampleId)
    {
        /// <summary>
        /// Purpose                     : To show the TO assignment log detail of the application(s)
        /// Created by                  : FICS Development Team
        /// Created on                  : Aug 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By Bhanu on Aug 2012.

        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        List<UserDetails> details = new List<UserDetails>();
        details.Clear();
        client.Open();
        ds = client.ShowLogDtails(SampleId);
        client.Close();
        if (ds.Tables.Count > 0)
        {
            DataTable dt = new DataTable();
            dt = ds.Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                UserDetails user = new UserDetails();
                user.sampleid = dtrow["SampleID"].ToString();
                user.Name = dtrow["NAME"].ToString();
                user.AssgnDt = dtrow["ASSIGMENT_DT"].ToString();
                user.RejDt = dtrow["REJ_DATE"].ToString();
                user.RejRMK = dtrow["REJRMK"].ToString();
                user.RecallDt = dtrow["RECALL_DATE"].ToString();
                user.RecallRMK = dtrow["Recall_RMK"].ToString();

                details.Add(user);
            }



        }

        return details.ToArray();

    }
    public class UserDetails
    {
        public string sampleid { get; set; }
        public string Name { get; set; }
        public string AssgnDt { get; set; }
        public string RejDt { get; set; }
        public string RecallDt { get; set; }
        public string RecallRMK { get; set; }
        public string RejRMK { get; set; }
    }



    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        MPE1.Hide();
        Response.Redirect("Issuenoc.aspx");

    }
    protected void lnkViewDetails_Click(object sender, EventArgs e)
    {
        MPE1.Show();
        LinkButton lnkNOC = (LinkButton)sender;
        HiddenField hdnAppID = (HiddenField)lnkNOC.FindControl("hdnAppID");
        bindApplicationDetails(hdnAppID.Value);
    }

    void bindApplicationDetails(string ConignmentID)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.BindListNOCProcessDetails(Session["AOID"].ToString(), ConignmentID);
            client.Close();
            Sflag = true;
            gvProducts.DataSource = ds.Tables[0];
            gvProducts.DataBind();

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

    protected void chkAll_CheckedChanged(object sender, EventArgs e)
    {
        MPE1.Show();
        CheckBox chkAll = (sender as CheckBox);
        int count = 0;
        foreach (GridViewRow row in gvProducts.Rows)
        {
            CheckBox chkbox = (CheckBox)row.FindControl("chkBxSelect");
            if (count <= 50)
            {
                (row.FindControl("chkBxSelect") as CheckBox).Checked = chkAll.Checked;
            }
            else
            {
                break;
            }
        }

    }


    protected void btnCancel1_Click(object sender, EventArgs e)
    {
        MPE1.Hide();
        Response.Redirect("Issuenoc.aspx");

    }

    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        try
        {
             
            int count = 0;
            string totalHSCODE = "";
            string totalBOE = "";
            string RemarkOfficer = txt_RemarksOfficer.Text.Trim();
            string Status = Rdlist.SelectedItem.ToString();
            string sts = "";
            if (Status == "NOC")
            {
                sts = "APP";
            }
            if (Status == "Reject")
            {
                sts = "REJ";
            }
            if (Status == "OutofScope")
            {
                sts = "OutofScope";
            }

            if (Status == "NOC(Prov)")
            {
                sts = "NOC(Prov)";
            }
            foreach (GridViewRow gvRow in gvProducts.Rows)
            {
                if ((gvRow.FindControl("chkBxSelect") as CheckBox).Checked == true)
                {
                    count++;
                    HiddenField hdnBOE = (HiddenField)gvRow.FindControl("hdnBOE");
                    HiddenField hdnItem = (HiddenField)gvRow.FindControl("hdnItem");
                    HiddenField hdnAppID = (HiddenField)gvRow.FindControl("hdnAppID");
                    HiddenField hdnHS = (HiddenField)gvRow.FindControl("hdnHS");
                    HiddenField hdnRptDt = (HiddenField)gvRow.FindControl("hdnRptDt");
                    HiddenField hdnITMDES = (HiddenField)gvRow.FindControl("hdnITMDES");
                    HiddenField hdnIECODE = (HiddenField)gvRow.FindControl("hdnIECODE");
                    HiddenField hdnBillofEntryDate = (HiddenField)gvRow.FindControl("hdnBillofEntryDate");
                    HiddenField hdnINVOICE_SR_NO = (HiddenField)gvRow.FindControl("hdnINVOICE_SR_NO");
                    totalHSCODE = totalHSCODE + ',' + hdnHS.Value;
                    totalBOE = totalBOE + ',' + hdnBOE.Value;
                    client.InsertNOCLOG(Context.Request.ServerVariables["REMOTE_ADDR"].ToString(), Session["AOID"].ToString(), sts.Trim(), hdnAppID.Value, hdnBOE.Value, hdnItem.Value, sts.Trim(), RemarkOfficer.Trim());

                    //client.Close();
                    ProcessNOC(sts.Trim(), hdnAppID.Value, hdnHS.Value, hdnBOE.Value,  RemarkOfficer.Trim(), hdnItem.Value, hdnRptDt.Value, hdnITMDES.Value, "Y", hdnIECODE.Value, hdnBillofEntryDate.Value, hdnINVOICE_SR_NO.Value);

                }


            }
            if (count == 0)
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Key", string.Format("alert('{0}');", "Please select the item. "), true);
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('The FINAL NOC has been generated for the selected items.\\n Selected HSCODE-" + totalHSCODE + "\\n selected BOE-" + totalBOE + "')", true);
                //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Key", string.Format("alert('{0}');", "The FINAL NOC has been generated for the selected items."), true);

            }
            bindApplication();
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


    void ProcessNOC(string Status, string AppNo, string HSCODE, string BOE, string Remarks, string Item, string Date, string ITMDES, string CustomFlag, string IECODE, string BillofEntryDate, string INVOICE_SR_NO)
    {
        int returnValue = 0;

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();

        try
        {
            string sts = "";
            if (Status == "APP")
            {
                sts = "APPROVED";
            }
            if (Status == "NOC(Prov)")
            {
                sts = "NOC(LG)";
            }
            if (Status == "REJ")
            {
                sts = "REJECTED";
            }
            if (Status == "OutofScope")
            {
                sts = "OUT OF SCOPE";
            }

            client.Open();



            if (Session["NCCtoNOC"] != null)
            {
                //client.IssueNCCToNOC(lbl_AppNo.Text, Session["HS"].ToString(), Session["BOE"].ToString(), Status, txt_Remarks.Text, Session["AOID"].ToString(), Session["Item"].ToString(), Session["ApprvlfileName"].ToString());
                client.IssueNCCToNOC(AppNo, HSCODE, BOE, Status, Remarks, Session["AOID"].ToString(), Item, Session["ApprvlfileName"].ToString());

            }
            else
            {
                returnValue = client.IssueNOC(AppNo, HSCODE, BOE, Date, Status, Remarks, Session["AOID"].ToString(), Item, INVOICE_SR_NO);
            }

            client.Close();


            if (returnValue == 1)
            {

                if (CustomFlag == "Y")
                {
                    GetDetails(AppNo, HSCODE, BOE, Remarks, Item, Date, BillofEntryDate, INVOICE_SR_NO);
                }
                string MailMsg;
                string MobileMsg = "NOC FOR CONSIGNMENT ID <b>" + AppNo + "</b> FOR PRODUCT <b>" + HSCODE + " " + "[" + ITMDES + "]" + "</b> WITH BILL OF ENTRY ID <b>" + BOE + " HAS BEEN " + sts + " . FOR MORE DETAILS PLEASE LOGIN ON CDSCO Import Clearance System.";
                MailMsg = "<table align=center width=100% cellpadding=1 cellspacing=0>";

                MailMsg = MailMsg + "<tr><td colspan=\"2\" align =\"center\" style=\"border-style: solid; font-weight: bold; border-width: 1px; border-color: #000000\"> NOC STATUS " + sts + " FOR FOLLOWING DETAILS. </td></tr>";

                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> CONSIGNMENT ID </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + AppNo + " </td></tr>";
                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> PRODUCT </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + HSCODE + " " + "[" + ITMDES + "]" + " </td></tr>";
                MailMsg = MailMsg + "<tr><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> BILL OF ENTRY </td><td style=\"border-style: solid; border-width: 1px; border-color: #000000\"> " + BOE + " </td></tr>";


                MailMsg = MailMsg + "</table>";

                MailMsg = MailMsg + "<font color=#666666 face=Cambria>";
                MailMsg = MailMsg + "<br/><a href=http://indialog-pga.commerce.gov.in/cdsco-app/Home.aspx>Click here to login</a>";
                MailMsg = MailMsg + "<br/> <br/><br/> Thanks & Regards <br/> ";
                MailMsg = MailMsg + "<br/>-----------------------";
                MailMsg = MailMsg + "<br/> <br/><br/>Disclaimer";
                MailMsg = MailMsg + "<br/><p>Please do NOT REPLY to this email. This e-mail is confidential and may also be legally privileged. If you are not the intended recipient, please notify CDSCO immediately; you should not copy, forward, disclose or use it for any purpose either partly or completely. If you have received this message in error, please delete it and all copies from your system and notify us immediately. Internet communications cannot be guaranteed to be timely, secure,error or virus-free.Also, the Web/ IT/ Email administrator might not allow E-mails with attachment.Thus the sender does not accept liability for any errors or omissions.</p>";
                MailMsg = MailMsg + "</font>";


                string Rtnval = BindUserDetailsForMailMsg(MailMsg, MobileMsg, AppNo, IECODE);
                //**************Added by jitendra as on 18.08.2014*******************//
                // System.Threading.Thread t = new System.Threading.Thread(delegate()
                //{
                //  string Rtnval = BindUserDetailsForMailMsg(MailMsg, MobileMsg);
                // });
                // t.IsBackground = true;
                //t.Start();
                //*************END********************//
            }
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

    void GetDetails(string AppNo, string HSCODE, string BOE, string Remarks, string Item, string Date, string BillofEntryDate, string INVOICE_SR_NO)
    {
        

        int i = 0;

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();

            //ds = client.GetNOCStatusForCustomTables(lbl_AppNo.Text, lbl_BOE.Text, lbl_BOEDate.Text,hdnHSCODE.Value, hdnItem.Value, Session["AOID"].ToString());
            ds = client.GetNOCStatusForRLO(AppNo, BOE, BillofEntryDate, HSCODE, Item, Session["AOID"].ToString(), INVOICE_SR_NO);

            //Session["App_ID"].ToString(), Session["HS"].ToString(), Session["BOE"].ToString(), Session["Item"].ToString(),Session["hdnSr_Num"].ToString()

            if (ds.Tables[0].Rows.Count > 0)
            {
                DataTable dt = new DataTable();
                StringBuilder str = new StringBuilder();
                dt = ds.Tables[0];
                //string UniqueId = "Error";
                foreach (DataRow dr in dt.Rows)
                {
                    string header = "";
                    string RELEASE_ORDER_TYPE = "";
                    if (dr["header"].ToString().Trim() != "")
                    {
                        header = dr["header"].ToString().Trim();
                        string cfs = header.Substring(8, 6);
                        //header = header.Substring(0, 8) + "CDSCO" + header.Substring(14, 4) + cfs + header.Substring(23, 12) + "SWCHI02" + header.Substring(42, header.Length - 42);
                        string sender = "CDSCO";

                        header = header.Substring(0, 8) + sender + header.Substring(14, 4) + cfs + header.Substring(22, 12) + "SWCHI02" + header.Substring(41, header.Length - 41);

                    }


                    string[] FileName1 = dr["FileName"].ToString().Split('.');
                    str.Append(header);
                    str.Append("\n");
                    str.Append("<BE_RELORDER>");
                    str.Append("\n");
                    str.Append("F" + (char)29);
                    str.Append(dr["UniqueId"].ToString() + (char)29);
                    str.Append(FileName1[0].ToString() + (char)29);
                    str.Append("CDSCO" + (char)29);
                    str.Append(dr["CHA_Code"].ToString() + (char)29);
                    str.Append(dr["BOE_NO"].ToString() + (char)29);
                    str.Append(dr["BOE_Date"].ToString() + (char)29);
                    str.Append(dr["INVOICE_SR_NO"].ToString() + (char)29);
                    str.Append(dr["ITEM_NO"].ToString() + (char)29);
                    str.Append(dr["PERMIT_NO"].ToString() + (char)29);
                    str.Append(dr["PERMIT_DATE"].ToString() + (char)29);
                    str.Append(dr["RELEASE_ORDER_TYPE"].ToString() + (char)29);
                    //str.Append(RELEASE_ORDER_TYPE + (char)29);
                    str.Append(dr["NO_OF_DAYS"].ToString() + (char)29);
                    str.Append(dr["RELEASE_ORDER_NO"].ToString() + (char)29);
                    str.Append(dr["RELEASE_ORDER_DATE"].ToString() + (char)29);
                    str.Append(dr["NATURE_OF_NON_COMPLIANCE"].ToString() + (char)29);
                    str.Append(dr["RO_OFFICE_CODE_OR_NAME"].ToString());
                    // str.Append(dr["ErrorCode"].ToString());

                    str.Append("\n");
                    str.Append("<END_BE_RELORDER>");
                    str.Append("\n");
                    str.Append(dr["Footer"].ToString());
                    str.Append("\n");

                    //UniqueId = dr["UniqueId"].ToString();

                    //}

                    string AckFileName = "CDSCOSWCHI02" + ds.Tables[0].Rows[0]["CHA_CODE"].ToString() + ds.Tables[0].Rows[0]["BOE_DATE"].ToString() + ds.Tables[0].Rows[0]["RELEASE_ORDER_NO"].ToString() + ".rlo";

                    // UpdateRLOFileDetail(AckFileName, ds.Tables[0].Rows[0]["RELEASE_ORDER_NO"].ToString());//--To update RLO file Name (Asad, 23072015)

                    UpdateRLOFileDetail(AckFileName, ds.Tables[0].Rows[0]["RELEASE_ORDER_NO"].ToString(), ds.Tables[0].Rows[0]["RODATE"].ToString(), ds.Tables[0].Rows[0]["RELEASE_ORDER_TYPE"].ToString(), ds.Tables[0].Rows[0]["ItemNo_SW"].ToString(), ds.Tables[0].Rows[0]["BOE_NO"].ToString(), ds.Tables[0].Rows[0]["BOEDATE"].ToString(), ds.Tables[0].Rows[0]["RO_OFFICE_CODE_OR_NAME"].ToString());//--To update RLO details (Asad, 23072015)
                                                                                                                                                                                                                                                                                                                                                                                                            //File.WriteAllText("D:\\FSSAI-Applications\\FICS_SingleWindow\\OUTBOUND\\Out_Tmp\\" + AckFileName, str.ToString());

                    string RLO_Path = ConfigurationManager.AppSettings["FSSAI_RLO_Path"].ToString();
                    File.WriteAllText(RLO_Path + AckFileName, str.ToString());

                }
            }
            client.Close();
        }

        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] != null)
            {
                ssn = Session["USERTYPE"].ToString();
            }
            else
            {
                ssn = "TMO";
            }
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
    protected void UpdateRLOFileDetail(string Filename, string Rlono, string Rlodate, string Rlotype, string Itemno_sw, string Boe, string Boedate, string Aoid)
    {

        int i = 0;

        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            // client.SW_UpdateRLOFileName(Filename, Rlono);
            client.SW_InsertRLODetails(Filename, Rlono, Rlodate, Rlotype, Itemno_sw, Boe, Boedate, Aoid);
            client.Close();
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] != null)
            {
                ssn = Session["USERTYPE"].ToString();
            }
            else
            {
                ssn = "TMO";
            }
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();

        }
    }

    string BindUserDetailsForMailMsg(string Msg, string MobileMsg, string AppID, string IECODE)
    {
        /// <summary>
        /// Purpose                     : BIND APPLICATIONS TO BE SCRUTINIZED.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
        /// Modification History        : Comments Added by Bhanu on OCT 2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet DSUserDetails = new DataSet();
        SendMail mail = new SendMail();
        string Rtn = "";

        try
        {
            client.Open();
            DSUserDetails = client.BindUserDetailsForMailMsg(AppID);
            client.Close();
            string MailSubject = "NOC Application - CDSCO Import Clearance System";
            int? j = 0, k = 0;
            if (DSUserDetails.Tables.Count > 0 && DSUserDetails.Tables[0].Rows.Count > 0)
            {
                //********************Added By Jitendra as on 13.04.2015**************************//
                // IMP_email = bind_IMPEmailID(AppID, IECODE);
                IMP_email = DSUserDetails.Tables[0].Rows[0]["Email"].ToString();

                j = mail.Mail(IMP_email, MailSubject, Msg);
                //int j = mail.Mail(DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), MailSubject, Msg);
                //**********************************End********************************************//
                //Richa 27.12.2023
                // k = mail.SendSMS(DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), MobileMsg);
            }

            if (j == 1 && k == 1)
            {
                Rtn = "Mail and Msg sent successfully.";
            }

            if (j == 1 && k == 0)
            {
                //  Rtn = "Msg not sent and Mail sent successfully.";
                Rtn = "Mail sent successfully.";
            }

            if (j == 0 && k == 1)
            {
                Rtn = "Mail not sent and Msg sent successfully.";
            }

            if (j == 0 && k == 0)
            {
                Rtn = "Mail and Msg are not sent.";
            }
            return Rtn;
            //string aa = mail.SendMailMsgForApplicationScrutiny(DSUserDetails.Tables[0].Rows[0]["CNAME"].ToString(), DSUserDetails.Tables[0].Rows[0]["APPID"].ToString(), DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), Msg);
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();

            return Rtn = "Exception";

        }
        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
            DSUserDetails.Dispose();
            DSUserDetails = null;

        }
        // return Rtn;
    }

    string bind_IMPEmailID(string consignID, string IECODE)
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        string Emails = "";
        try
        {

            client.Open();
            ds = client.BindImporterMailID(consignID);
            client.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DataTable dt = ds.Tables[0];
                foreach (DataRow row in dt.Rows)
                {
                    if (row["IECODE"].ToString() == IECODE.Trim())
                    {
                        Emails = row["IMP_EMAIL"].ToString();
                        break;
                    }

                }

            }
            return Emails;
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            LGN.Close();
            return Emails = "";
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }


    }

}
