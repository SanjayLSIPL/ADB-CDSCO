using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using System.IO;
using System.Text;
using FSSAI_ImportLogin;
using FSSAI_Officer;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.xml;
using System.Xml;
using iTextSharp.text.html.simpleparser;
using Laboratory;
using System.Globalization;
using CHA;

public partial class BOEtoberejectedbyADC : System.Web.UI.Page
{
    string LabID;
    string SampleID = "", Result = "", ResultDeclaredfrmDate = "", ResultDeclaredToDate = "", PortID = "", LabCode = "";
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
        if (Session["DDCID"] == null)
        {
            Response.Redirect("~/error.htm");
        }
        else
        {
            LabID = Session["DDCID"].ToString();
            if (!IsPostBack)
            {
                BindAllFails();
            }
        }
        
    }

    void BindAllFails()
    {
        /// <summary>
        /// Purpose                     : To bind the List and Summary of Tested Sample(s).
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();

        try
        {
            Client.Open();
            ds = Client.BOEtoberejectedbyADC();
            Client.Close();
            grd_Summary.DataSource = ds;
            grd_Summary.DataBind();

            drpPortName.DataSource = ds.Tables[1];
            drpPortName.DataTextField = "port_name";
            drpPortName.DataValueField = "port_id";
            drpPortName.DataBind();

            drpPortName.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-Select-", "0"));

            Sflag = true;
        }
        catch (Exception Ex)
        {
            string ssn;
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            if (Session["USERTYPE"] == null)
            {
                ssn = "Time Out";
            }
            else
            {
                ssn = Session["USERTYPE"].ToString();
            }
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, MassageST, ssn);
            LGN.Close();
        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
            ds.Dispose();
            ds = null;
        }

    }
  
    protected void grd_Summary_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        /// <summary>
        /// Purpose                     : grd_Summary_PageIndexChanging used to cange the Page Index.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by Bhanu on 27-08-2012
        /// </summary>
        grd_Summary.PageIndex = e.NewPageIndex;
        if (Sflag == true)
        {
            BindAllFails();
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
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        BindAllFails();
        ResetSearch();
    }
    void Search()
    {
        /// <summary>
        /// Purpose                     : this Function is used  to search the List of Summary of Tested Sample(s).
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        MyProperties MyProp = new MyProperties();

        DataSet DS = new DataSet();

        if (txtSrchSampleID.Text == "6090220134DVXXX" || txtSrchSampleID.Text == "")
        {
            SampleID = "";
        }
        else
        {
            SampleID = txtSrchSampleID.Text.Trim();
        }
        if (txtResult.Text == "Pass Or Fail" || txtResult.Text == "")
        {
            Result = "";
        }
        else
        {
            Result = txtResult.Text.Trim();
        }

        if (txtResultDeclaredfrmDate.Text == "DD/MM/YYYY" || txtResultDeclaredfrmDate.Text == "")
        {
            ResultDeclaredfrmDate = "";
        }
        else
        {
            ResultDeclaredfrmDate = txtResultDeclaredfrmDate.Text;
        }
        if (txtResultDeclaredToDate.Text == "DD/MM/YYYY" || txtResultDeclaredToDate.Text == "")
        {
            ResultDeclaredToDate = "";
        }
        else
        {
            ResultDeclaredToDate = txtResultDeclaredToDate.Text;
        }

        if (drpPortName.SelectedIndex == 0)
        {
            PortID = "";

        }
        else
        {
            PortID = drpPortName.SelectedValue;
        }

        if (txtLabCodeNo.Text == "")
        {
            LabCode = "";

        }
        else
        {
            LabCode = txtLabCodeNo.Text.Trim();
        }

        MyProp.SampleID = SampleID;
        MyProp.Result = Result;
        MyProp.ResultDeclaredfrmDate = ResultDeclaredfrmDate;
        MyProp.ResultDeclaredToDate = ResultDeclaredToDate;
        MyProp.LabID = Session["LabID"].ToString();
        MyProp.LabCodeNo = LabCode;
        MyProp.PortId = PortID;


        try
        {
            Client.Open();
            DS = Client.BindAllTestedSearch(MyProp);
            Client.Close();
            grd_Summary.DataSource = DS;
            grd_Summary.DataBind();

            Sflag = false;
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
            CF.WCFProxyHandlingContracts(ref Client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
    void ResetSearch()
    {
        txtSrchSampleID.Text = "";
        txtResult.Text = "";
        txtResultDeclaredfrmDate.Text = "";
        txtResultDeclaredToDate.Text = "";
    }



    protected void imgBtnClose_Click(object sender, EventArgs e)
    {
        MPE1.Hide();
        Response.Redirect("BOEtoberejectedbyADC.aspx");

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
        LaboratoryClient client = new LaboratoryClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        DataSet ds = new DataSet();

        try
        {
            client.Open();
            ds = client.BindListNOCProcessFailsDetails( ConignmentID);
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
        Response.Redirect("BOEtoberejectedbyADC.aspx");

    }


    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        try
        {
            if (txt_RemarksOfficer.Text.Trim() != "")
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
                //if (Status == "TRA")
                //{
                //    sts = "TESTING RESULT AWAITED";
                //}
                //if (Status == "Clarification")
                //{
                //    sts = "CLARIFICATION";
                //}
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
                        //HiddenField hdnCustomFlag = (HiddenField)gvRow.FindControl("hdnCustomFlag");
                        HiddenField hdnIECODE = (HiddenField)gvRow.FindControl("hdnIECODE");
                        HiddenField hdnBillofEntryDate = (HiddenField)gvRow.FindControl("hdnBillofEntryDate");
                        HiddenField hdnINVOICE_SR_NO = (HiddenField)gvRow.FindControl("hdnINVOICE_SR_NO");
                        //client.Open();
                        totalHSCODE = totalHSCODE + ',' + hdnHS.Value;
                        totalBOE = totalBOE + ',' + hdnBOE.Value;
                        client.InsertNOCLOG(Context.Request.ServerVariables["REMOTE_ADDR"].ToString(), Session["AOID"].ToString(), sts.Trim(), hdnAppID.Value, hdnBOE.Value, hdnItem.Value, sts.Trim(), RemarkOfficer.Trim());

                        //client.Close();
                        ProcessNOC(sts.Trim(), hdnAppID.Value, hdnHS.Value, hdnBOE.Value, RemarkOfficer.Trim(), hdnItem.Value, hdnRptDt.Value, hdnITMDES.Value, "Y", hdnIECODE.Value, hdnBillofEntryDate.Value, hdnINVOICE_SR_NO.Value);

                    }


                }
                if (count == 0)
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Key", string.Format("alert('{0}');", "Please select the item. "), true);
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('The NOC has been generated for the selected items.\\n Selected HSCODE-" + totalHSCODE + "\\n selected BOE-" + totalBOE + "')", true);
                    //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Key", string.Format("alert('{0}');", "The FINAL NOC has been generated for the selected items."), true);

                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Key", string.Format("alert('{0}');", "Please Enter the Remarks. "), true);
            }
            BindAllFails();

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
