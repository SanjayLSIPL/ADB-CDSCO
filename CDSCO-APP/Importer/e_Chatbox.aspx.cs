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
using System.Text;
using FSSAI_ImportLogin;
using FSSAI_Officer;
using CHA;
using System.IO;

public partial class Importer_e_Chatbox : System.Web.UI.Page
{
    string Scrutiny;
    string SmplR;
    string NoSMPL;
    string Remarks;
    string mesage;
    string Clarfi;
    string IMP_email = "";
    // bool a = false;
    bool b = false;
    bool c = false;
    URLRandomNumber rndnum = new URLRandomNumber();
    int a, Check; //Added BY jitendra as on 26-02-2014
    protected void Page_Load(object sender, EventArgs e)
    {
       
        this.MaintainScrollPositionOnPostBack = true;
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "IMP")
        {
            Response.Redirect("~/error.htm");
        }

        if (!IsPostBack)
        {
            hdnConsignID.Value = Session["CID_A"].ToString();
            bind_Documents();
            GetListOfApplicationForScrutiny();
            BindechatSendTo();
        }
        if (hdnConsignID.Value != Session["CID_A"].ToString())
        {
            Response.Redirect("../error.htm");
        }
    }
    
   
  
   
    string BindUserDetailsForMailMsg(string Msg, string MobileMsg)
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
            DSUserDetails = client.BindUserDetailsForMailMsg(Session["CID_A"].ToString());
            client.Close();
            string MailSubject = "NOC Application - CDSCO Import Clearance System";
            //********************Added By Jitendra as on 13.04.2015**************************//
            IMP_email = bind_IMPEmailID(hdnConsignID.Value.ToString());
            IMP_email = DSUserDetails.Tables[0].Rows[0]["Email"].ToString() + "," + IMP_email;
            int j = mail.Mail(IMP_email, MailSubject, Msg);
           //  int j = mail.Mail(DSUserDetails.Tables[0].Rows[0]["Email"].ToString(), MailSubject, Msg);
  
            //********************End**********************************************************//
           
            int k = mail.SendSMS(DSUserDetails.Tables[0].Rows[0]["Mobile"].ToString(), MobileMsg);

            if (j == 1 && k == 1)
            {
                Rtn = "Mail and Msg sent successfully.";
            }

            if (j == 1 && k == 0)
            {
                Rtn = "Msg not sent and Mail sent successfully.";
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
            ER.Visible = true;
            lbl_ER.Text = "ERROR OCCURRED : A TECHNICAL ERROR OCCURRED WHILE PROCESSING YOUR LAST REQUEST, PLEASE NOTIFY CDSCO Import Clearance System SUPPORT TEAM ABOUT THIS ERROR";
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
        return Rtn;
    }
    private void Bind_CHA_Details()
    {
        CHAClient client = new CHAClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
        try
        {
            client.Open();
            ds = client.BindAppDetailsForCHA(hdnConsignID.Value.ToString(), "");
            client.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                fldset_CHADetails.Visible = true;
            }
            else
            {
                fldset_CHADetails.Visible = false;
            }
        }
        catch (Exception Ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            string MassageST = Ex.Message + " On " + Ex.StackTrace;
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
    
    protected void imgBtnClose_Click(object sender, EventArgs e)
    {

    }
    protected void grd_NewCon_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[3].Width = 400;
            e.Row.Cells[3].ColumnSpan = 4;
            e.Row.Cells[3].Text = "IRM";



            e.Row.Cells[4].Width = 200;
            e.Row.Cells[4].ColumnSpan = 2;
            e.Row.Cells[4].Text = "Frequency";

            e.Row.Cells[5].Width = 200;
            e.Row.Cells[5].ColumnSpan = 2;
            e.Row.Cells[5].Text = "CRM";

            e.Row.Cells[6].Width = 200;
            e.Row.Cells[6].ColumnSpan = 2;
            e.Row.Cells[6].Text = "Alert";

            //  e.Row.Cells[5].ColumnSpan = 6;
            //  e.Row.Cells[5].Text = "Alert";

            //e.Row.Cells.RemoveAt(5);

            //e.Row.Cells.RemoveAt(6);

            //e.Row.Cells.RemoveAt(7);
            e.Row.Cells[7].Visible = false;
            e.Row.Cells[8].Visible = false;
            e.Row.Cells[9].Visible = false;
            e.Row.Cells[10].Visible = false;
            e.Row.Cells[11].Visible = false;
            e.Row.Cells[12].Visible = false;

        }

        else if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //e.Row.Cells[1].ColumnSpan = 4;
            //e.Row.Cells[1].Text = e.Row.Cells[1].Text + e.Row.Cells[2].Text + e.Row.Cells[3].Text + e.Row.Cells[4].Text;


            //   e.Row.Cells[5].Visible = false;
            //    e.Row.Cells[6].Visible = false;


            //e.Row.Cells[2].ColumnSpan = 2;
            //e.Row.Cells[2].Text = e.Row.Cells[5].Text + e.Row.Cells[6].Text;

            //e.Row.Cells[3].ColumnSpan = 2;
            //e.Row.Cells[3].Text = e.Row.Cells[7].Text + e.Row.Cells[8].Text;


            //e.Row.Cells[4].ColumnSpan = 2;
            //e.Row.Cells[4].Text = e.Row.Cells[9].Text + e.Row.Cells[10].Text;


            //e.Row.Cells.RemoveAt(5);

            //e.Row.Cells.RemoveAt(6);

            //e.Row.Cells.RemoveAt(7);


            //e.Row.Cells.RemoveAt(5);

            //e.Row.Cells.RemoveAt(6);

            //e.Row.Cells.RemoveAt(7);


        }

    }
  
        string bind_IMPEmailID(string consignID)
        {
            /// <summary>
            /// Purpose                     : This Function is used to bind the Importer Email details for sending the mail after scrutiny.
            /// Created by                  : FICS Development Team
            /// Created on                  : Feb 2011
            /// Modification History        : Comments Added by jitendra on 11/06/2016
            /// </summary>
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
                        if (Emails == "")
                            Emails = row["IMP_EMAIL"].ToString();
                        else if (Emails != "")
                        {
                            Emails += "," + row["IMP_EMAIL"].ToString();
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
        #region ==============Added By Jitendra as on 17.02.2016================================

        protected void Get_HSCode(string ConID)
        {
            /// <summary>
            /// Purpose                     : To get the FIPS Recommendation respect to each HSCode.
            /// Created by                  : FICS Development Team
            /// Created on                  : Mar 2016
            /// Modification History        : Comments Added by jitendra on 06/06/2016
            /// </summary>
            FSSAI_OfficerClient client = new FSSAI_OfficerClient();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            CommonFunctions CF = new CommonFunctions();
            FSSAIProperty myProp = new FSSAIProperty();
            DataSet ds1 = new DataSet();
            try
            {

                if (!string.IsNullOrEmpty(ConID))
                {
                    client.Open();
                    // DataSet dshscode = client.GETHSCode(ConID);

                    ViewState["GetError"] = "N";//*****Added By Jitendra as on 30.04.2016
                    DataTable dtApp = new DataTable("App");
                    dtApp.Columns.Add("ConID");
                    dtApp.Columns.Add("HSCODE");
                    dtApp.Columns.Add("IECODE");
                    dtApp.Columns.Add("MNF");
                    dtApp.Columns.Add("CoO");
                    dtApp.Columns.Add("FIPS_RCMDN");
                    dtApp.Columns.Add("SlotNo");
                    dtApp.Columns.Add("RepetitionNo");
                    dtApp.Columns.Add("SeqNo");
                    dtApp.Columns.Add("Type");
                    dtApp.Columns.Add("AlertMsg");

                    DataRow drApp;

                    // for (int i = 0; i < dshscode.Tables[0].Rows.Count; i++)
                    //{

                    DataSet ds = client.Get_FIPS_ReCommendation(ConID, "");
                    if (ds.Tables.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            string myval = ds.Tables[0].Rows[i]["Result"].ToString();
                            string Rtype = ds.Tables[0].Rows[i]["RType"].ToString();
                            string[] paramval = myval.Split(',');
                            int count = 0;
                            string FIPS_RCMDN = "", SlotNo = "", RepetitionNo = "", SeqNo = "", RType = "", AlertMsg = "";
                            if (Rtype == "R")
                            {
                                foreach (string v in paramval)
                                {

                                    if (count == 0)
                                        FIPS_RCMDN = v.ToString();
                                    else if (count == 1)
                                        SlotNo = v.ToString();

                                    else if (count == 2)
                                        RepetitionNo = v.ToString();

                                    else if (count == 3)
                                        SeqNo = v.ToString();
                                    count += 1;

                                }
                                drApp = dtApp.NewRow();
                                drApp["ConID"] = ds.Tables[0].Rows[i]["ConsignmentID"].ToString();
                                drApp["HSCODE"] = ds.Tables[0].Rows[i]["HSCODE"].ToString();
                                drApp["IECODE"] = ds.Tables[0].Rows[i]["IECODE"].ToString();
                                drApp["MNF"] = ds.Tables[0].Rows[i]["Manf_Name"].ToString();
                                drApp["CoO"] = ds.Tables[0].Rows[i]["COO"].ToString();
                                drApp["FIPS_RCMDN"] = FIPS_RCMDN;
                                drApp["SlotNo"] = SlotNo;
                                drApp["RepetitionNo"] = RepetitionNo;
                                drApp["SeqNo"] = SeqNo;
                                drApp["Type"] = Rtype;
                                drApp["AlertMsg"] =null;
                                dtApp.Rows.Add(drApp);
                            }
                            else if (Rtype == "A")
                            {
                                foreach (string v in paramval)
                                {

                                    if (count == 0)
                                        FIPS_RCMDN = v.ToString();
                                    else if (count == 1)
                                        SeqNo = v.ToString();
                                    else if (count == 2)
                                        AlertMsg = v.ToString();
                                    count += 1;

                                }
                                drApp = dtApp.NewRow();
                                drApp["ConID"] = ds.Tables[0].Rows[i]["ConsignmentID"].ToString();
                                drApp["HSCODE"] = ds.Tables[0].Rows[i]["HSCODE"].ToString();
                                drApp["IECODE"] = ds.Tables[0].Rows[i]["IECODE"].ToString();
                                drApp["MNF"] = ds.Tables[0].Rows[i]["Manf_Name"].ToString();
                                drApp["CoO"] = ds.Tables[0].Rows[i]["COO"].ToString();
                                drApp["FIPS_RCMDN"] = FIPS_RCMDN;
                                drApp["SlotNo"] = SlotNo;
                                drApp["SeqNo"] = SeqNo;
                                drApp["Type"] = Rtype;
                                drApp["AlertMsg"] = AlertMsg;
                                dtApp.Rows.Add(drApp);

                            }
                        }
                    }
                    //}
                    if (dtApp.Rows.Count > 0)
                    {
                        for (int i = 0; i < dtApp.Rows.Count; i++)
                        {
                            if (dtApp.Rows[i]["FIPS_RCMDN"].ToString() == "")
                            {
                                ER.Visible = true;
                                lbl_ER.Text = "There is some issue in getting FIPS Recommendation.Please contact the fics@fssai.gov.in";
                                ViewState["GetError"] = "Y"; //*****Added By Jitendra as on 30.04.2016
                                return;
                            }
                          
                        }
                        DataSet dsxml = new DataSet();
                        dsxml.Tables.Add(dtApp);
                        myProp.ApplicationID = ConID;
                        myProp.XmlAppInsert = dsxml.GetXml();
                        DataSet dsmain = client.GetFIPS_ReCommendation(myProp);
                        DataTable dtm = dsmain.Tables[0];
                        Session["FIPS_ReComm"] = dtm;
                    }
                    else
                        Session["FIPS_ReComm"] = dtApp;
                }
                client.Close();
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
                ds1.Dispose();
                ds1 = null;
                CF.WCFProxyHandlingContracts(ref client);
                CF.WCFProxyHandlingContracts(ref LGN);
            }

        }

        #endregion
    #region ==============Added By Jitendra as on 02.05.2016================================//

        void InsertFIPS_Recomm(string ConID)
        {
            /// <summary>
            /// Purpose                     : To insert the FIPS Recommendation respect to each HSCode.
            /// Created by                  : FICS Development Team
            /// Created on                  : May 2016
            /// Modification History        : Comments Added by jitendra on 06/06/2016
            /// </summary>
            FSSAI_OfficerClient client = new FSSAI_OfficerClient();
            FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
            CommonFunctions CF = new CommonFunctions();
            try
            {
                client.Open();
                a = client.Insert_FIPS_ReCommendation(ConID);
                client.Close();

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
    #endregion

    protected void lnkSendMessage_Click(object sender, EventArgs e)
    {
        /// <summary>
        /// Purpose                     : function is used for recall the application by AO which is auto assigned to TO.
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
            if (drpdwn_SendTo.SelectedValue == "0")
            {
                SendMessage.Text = "Kindly Select Send To";
            }
            else if (txtRemarks.Text == "" || txtRemarks.Text == null)
            {
                SendMessage.Text = "Kindly Enter Message";
            }
            else
            {
                client.Open();
                int i = client.AssignEchatTO("19", Session["CID_A"].ToString(), "", txtRemarks.Text, Session["IECODE"].ToString(), drpdwn_SendTo.SelectedValue.Replace("'", "''"));
                client.Close();
                bind_Documents();
                string Message = "Message Has Been Sent By Successfully";
                txtRemarks.Text = "";
                SendMessage.Text = "";
                drpdwn_SendTo.SelectedValue = "0";
                ScriptManager.RegisterStartupScript(lnkSendMessage, this.GetType(), "Popup", "alert('" + Message + "');", true);
                GetListOfApplicationForScrutiny();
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

    void BindechatSendTo()
    {
        /// <summary>
        /// Purpose                     : This Function is used to bind the Port of Entry.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 09/06/2016
        /// </summary>
        CHAClient client = new CHAClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.Bind_echatSendTo(Session["CID_A"].ToString(), Session["AppliedBy"].ToString(), Session["InspectorID"].ToString());
            drpdwn_SendTo.DataSource = ds.Tables[0];
            drpdwn_SendTo.DataTextField = "ImporterName";
            drpdwn_SendTo.DataValueField = "ImporterID";
            drpdwn_SendTo.DataBind();
            drpdwn_SendTo.Items.Insert(0, new ListItem("Please Select", "0"));
            client.Close();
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

    protected void btnBackLogin_Click(object sender, EventArgs e)
    {
        Response.Redirect("EChatList.aspx");
    }

    protected void btnAttach1_Click(object sender, EventArgs e)
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
            if ((inpFile.PostedFile.FileName == ""))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Please Select File to Upload.')", true);

            }
            else
            {
                int fileSize = inpFile.PostedFile.ContentLength;
                if (fileSize > 3145728)
                {
                    ER.Visible = true;
                    lblAppMsg.Text = "File size exceeds  3 MB";
                    return;

                }

                client.Open();
                //string doc_ID = client.Get_DocumentID();
                client.Close();
                //string path = Server.MapPath("../writereaddata");
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext = Path.GetExtension(Path.GetFileName(inpFile.PostedFile.FileName));
                //string fileName = "AppDocs/" + DocName.Value.Replace(" ", "").ToUpper().Substring(0, 5) + "_" + doc_ID + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

                //**************By jitendra as  on 19-01-2015************************//

                string fileName = inpFile.Value.Replace(" ", "").ToUpper().Substring(0, 5) + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }
                //*********************End*****************************************//

                //by vaseem on 23-12-2013
                clsFileUpload.CHA_Html_Doc_Save(inpFile, fileName);
                //inpFile.PostedFile.SaveAs(path + "\\" + fileName);
                //End

                //************ADDED BY JITENDRA AS ON 17.06.2015***********************//
                //string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath2 = path + "\\" + fileName;
                Session["Path1"] = FilePath2.ToString();
                if (!FUVal.IsValidMimeType(Session["Path1"].ToString()))
                {
                    string PathF1 = Session["Path1"].ToString();

                    if (File.Exists(PathF1))
                    {
                        File.Delete(PathF1);
                        lblErrBOEAttGA.Visible = true;
                        lblErrBOEAttGA.Text = "File you are trying to upload is either corrupted or not supported file, hence can not be uploaded";
                    }

                }
                else
                {
                    client = new FSSAI_OfficerClient();
                    client.Open();
                    client.Insert_echatDocuments(Session["CID_A"].ToString(), "", fileName, Session["IECODE"].ToString());
                    client.Close();

                    string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + fileName;

                    lblAppMsg.Visible = false;
                    ER.Visible = false;
                    bind_Documents();
                }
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
            //CF.WCFProxyHandlingContracts(ref client);
            //CF.WCFProxyHandlingContracts(ref LGN);
        }

    }

    void bind_Documents()
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_OfficerClient LGN = new FSSAI_OfficerClient();
        client.Open();
        DataSet ds = client.GetEchatDocumentDetails(Session["CID_A"].ToString(), "");
        client.Close();
        if (ds.Tables[0].Rows.Count > 0)
        {
            GV_Document.DataSource = ds;
            GV_Document.DataBind();
        }
        else
        {
            GV_Document.DataSource = string.Empty;
            GV_Document.DataBind();

        }
    }

    protected void lnk_removeFile_Click(object sender, EventArgs e)
    {
        LinkButton lnk_removeFile = (LinkButton)sender;
        GridViewRow itm = (GridViewRow)lnk_removeFile.NamingContainer;
        HiddenField DocID = (HiddenField)itm.FindControl("lblDocID");
        HiddenField DocFile = (HiddenField)itm.FindControl("hdnDocFile");
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        try
        {
            string filePath = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString() + DocFile.Value;
            client.Open();
            int returnVal = client.Delete_echatDocuments(DocID.Value, Session["CID_A"].ToString(), "");
            client.Close();
            bind_Documents();
            if (returnVal == 1)
            {
                lblAppMsg.Visible = false;
                ER.Visible = false;
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);

                }

            }
        }

        catch (Exception ex)
        {
            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            LGN.Open();
            int a = LGN.ErrorLog(PageName, Method_name, ex.Message, ssn);
            LGN.Close();


        }

        finally
        {

            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);

        }
    }

    protected void GV_Document_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[0].Visible = false;
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdnDocFile");
            HyperLink hypDoc = (HyperLink)e.Row.FindControl("hypDoc");
            HtmlInputFile inpFile = (HtmlInputFile)e.Row.FindControl("inpFile");
            LinkButton lnk_removeFile = (LinkButton)e.Row.FindControl("lnk_removeFile");
            if (hypDoc.ToString() != "")
            {
                hypDoc.Visible = true;
                hypDoc.Text = "View Document";
                hypDoc.ToolTip = "Clicke here to view the uploaded file";
                hypDoc.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
                lnk_removeFile.Visible = true;
            }
        }
    }


    void GetListOfApplicationForScrutiny()
    {
        /// <summary>
        /// Purpose                     : BIND APPLICATIONS TO BE SCRUTINIZED.
        /// Created by                  : MUKESH KUMAR
        /// Created on                  : OCT 2012
        /// Modification History        : Exception Handling, Disposed objects, add Stacktrace and Massage in exception's object Added By MUKESH on 25-09-2012.
        /// Modification History        : Comments Added by MUKESH on OCT 2012
        /// </summary>
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        CommonFunctions CF = new CommonFunctions();
        try
        {
            client.Open();
            DataSet ds = client.GetEchatDetails(Session["CID_A"].ToString(), "");
            client.Close();
            if (ds.Tables.Count > 0)
            {
                grd_Scrutiny.DataSource = ds;
                grd_Scrutiny.DataBind();
            }
            else
            {
                grd_Scrutiny.DataSource = string.Empty;
                grd_Scrutiny.DataBind();

            }
        }
        catch (Exception Ex)
        {

        }
    }

   
    protected void grd_Products_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnDocFile = (HiddenField)e.Row.FindControl("hdnDoc");

            HyperLink hypDoc = (HyperLink)e.Row.FindControl("lnkDoc");
            if (hdnDocFile.Value != "" || hdnDocFile.Value != null)
            {
                hypDoc.Visible = true;
                hypDoc.NavigateUrl = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hdnDocFile.Value;
            }
            else
            {
                // hypDoc.Visible = false;
                // hypDoc.Text = "NA";

            }
        }

    }


    protected void lnkAttachmentDoc_Click(object sender, EventArgs e)
    {
        LinkButton lnkAttachmentDoc = (LinkButton)sender;
        HiddenField ChatId = (HiddenField)lnkAttachmentDoc.FindControl("hdnChatId");
        Session["ChatId"] = ChatId.Value;
        BindDataForPreview();
        MPE1.Show();
    }


    void BindDataForPreview()
    {
        FSSAI_OfficerClient client = new FSSAI_OfficerClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        client.Open();
        DataSet ds = client.GetAttachedDocuments(Session["CID_A"].ToString(), "", Session["ChatId"].ToString());
        client.Close();
        if (ds.Tables.Count > 0)
        {
            grd_Products.DataSource = ds;
            grd_Products.DataBind();
        }
        else
        {
            grd_Products.DataSource = string.Empty;
            grd_Products.DataBind();

        }
    }
    protected void btn_FinalCancel_Click(object sender, EventArgs e)
    {
        MPE1.Hide();
        Response.Redirect("e_Chatbox.aspx");
    }
    protected void gvApplication_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_Scrutiny.PageIndex = e.NewPageIndex;
        // if (Sflag == true)
        // {
        GetListOfApplicationForScrutiny();
        //}
    }
}
