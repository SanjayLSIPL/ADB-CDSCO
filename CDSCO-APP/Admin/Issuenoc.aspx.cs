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
using Laboratory;

public partial class AO_Issuenoc : System.Web.UI.Page
{
    static int dir;
    string DDCID;
    string consignmentID = "", AppliedBy = "", InspectedBy = "", SourceC = "", FromDate = "", Todate = "", SampleID = "";
    static bool Sflag;
    string IMP_email = "";
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "DDC")
        {
            Response.Redirect("~/error.htm");
        }
        
        else
        {
            DDCID = Session["DDCID"].ToString();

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
        LaboratoryClient client = new LaboratoryClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindListISSUEDNOC(DDCID);
            client.Close();
            gvApplication.DataSource = ds.Tables[0];
            gvApplication.DataBind();
            Sflag = true;
            drpSrchSourceCountry.DataSource = ds.Tables[3];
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

        MyProp.AOID = DDCID;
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


}
