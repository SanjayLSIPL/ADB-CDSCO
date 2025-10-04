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
using IMPORTER;
using FSSAI_ImportLogin;
using System.IO;

public partial class Importer_DocumentDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "IMP")
        {
            Response.Redirect("~/error.htm");
        }
        if (Session["IECODE"] == null)
        {
            Response.Redirect("../logout.aspx");
        }
        if (Session["docId"] == null)
        {

            Response.Redirect("../logout.aspx");

        }
        if (!IsPostBack)
        {

            BindDetais();

        }

        BindLable();

    }

    ///  /// <summary>
    /// Function Name  : BindDetais
    /// Parameters     : no parameters
    /// Purpose        : This function is used to bind the Document details to the gridview
    /// /// Created by : FICS Development Team
    /// Created on     : November 2012
    /// Change History : ----
    /// 06/11/2012     : Comments Added By Saroj
    /// </summary>
    /// <returns>void</returns>
    private void BindDetais()
    {

        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions cf = new CommonFunctions();
        FSSAI_ImportLoginClient lgn = new FSSAI_ImportLoginClient();
        try
        {
            //int documentId = Convert.ToInt32(Session["docId"]);
            ImporterDataTypes myProp = new ImporterDataTypes();
            myProp.DocId = Convert.ToInt32(Session["docId"]);
            myProp.UserID = Session["USERID"].ToString();
            myProp.QType = "4";
            client.Open();
            DataSet ds = client.GetDocumentDetailsbyDocId(myProp);
            client.Close();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)//Count row in dt added by manjur on 25/11/2014)
            {
                gridDocDetails.DataSource = ds;
                gridDocDetails.DataBind();
                lblFileMsg.Text = ds.Tables[0].Rows[0]["DocName"].ToString();
            }


        }

        catch (Exception ex)
        {

            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            lgn.Open();
            int a = lgn.ErrorLog(PageName, Method_name, ex.Message, ssn);
            lgn.Close();

        }

        finally
        {
            cf.WCFProxyHandlingContracts(ref client);
            cf.WCFProxyHandlingContracts(ref lgn);
        }

    }
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        IMPORTERClient client = new IMPORTERClient();
        CommonFunctions cf = new CommonFunctions();
        FSSAI_ImportLoginClient lgn = new FSSAI_ImportLoginClient();
        FileUploadValidation FUVal = new FileUploadValidation();
        try
        {
           // lblFileMsgUpload.Visible = false;//Added by jitendra as on 08.09.2014
            if (inpFileDoc.FileName == "")
            {

                // lblErrMsg.Text = "Select File Name";
                return;
            }

            else
            {


                string docAbbr = "";
                int docId = Convert.ToInt32(Session["docId"]);
                switch (docId)
                {
                    case 12:
                        docAbbr = "NRC";
                        break;
                    case 2:
                        docAbbr = "ILD";
                        break;
                    case 4:
                        docAbbr = "MAP";
                        break;
                    case 5:
                        docAbbr = "MAHP";
                        break;
                    case 6:
                        docAbbr = "ADCP";
                        break;
                    case 28:
                        docAbbr = "IMLC";
                        break;


                }

                // string path = Server.MapPath("../writereaddata");
                string datetime = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Minute.ToString() + System.DateTime.Now.Second.ToString() + System.DateTime.Now.Millisecond.ToString();
                string ext = Path.GetExtension(Path.GetFileName(inpFileDoc.PostedFile.FileName));
                // string fileName = "AppDocs/" + docAbbr + "_" + Session["USERID"].ToString() + "_" + datetime + ext;

                //**************By jitendra as  on 14-01-2015************************//

                string fileName = docAbbr + "_" + Session["USERID"].ToString() + "_" + datetime + ext;
                string FilePath = "AppDocs" + "/" + DateTime.Now.ToString("yyyy") + "/" + DateTime.Now.ToString("MMM");
                string path = ConfigurationManager.AppSettings["FSSAIDoc_Save_Path"].ToString();
                string FilePath1 = path + FilePath;
                fileName = FilePath + "/" + fileName;
                if (!Directory.Exists(FilePath1))
                {
                    Directory.CreateDirectory(FilePath1);
                }
                //*********************End*****************************************//

                //by vaseem on 24-12-2013
                clsFileUpload.CHA_Doc_Save(inpFileDoc, fileName);
                //inpFileDoc.PostedFile.SaveAs(path + "\\" + fileName);
                //End


                    ImporterDataTypes impObj = new ImporterDataTypes();
                    impObj.DocId = Convert.ToInt32(Session["docId"]);
                    impObj.UserID = Session["USERID"].ToString();
                    impObj.ValidFrom = txtValidFrom.Text.Trim();
                    impObj.ValidTill = txtValidTill.Text.Trim();
                    impObj.FileName = fileName;
                    impObj.IECODE = Session["USERID"].ToString();
                    client.Open();
                    int outVal = client.InsertDocDetails(impObj);
                    client.Close();
                    if (outVal != 0)
                    {
                        BindDetais();
                        txtValidFrom.Text = "";
                        txtValidTill.Text = "";
                        revd.Visible = false;
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('File Uploaded Successfully');", true);
                    }
                

            }


        }

        catch (Exception ex)
        {

            string PageName = System.IO.Path.GetFileName(Request.Path);
            string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            string ssn = Session["USERTYPE"].ToString();
            lgn.Open();
            int a = lgn.ErrorLog(PageName, Method_name, ex.Message, ssn);
            lgn.Close();

        }

        finally
        {
            cf.WCFProxyHandlingContracts(ref client);
            cf.WCFProxyHandlingContracts(ref lgn);


        }


    }
    protected void gridDocDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //hypDoc
            HyperLink hypDocView = (HyperLink)e.Row.FindControl("hypDoc");
            HiddenField hidFldDoc = (HiddenField)e.Row.FindControl("hidFldDoc");

            //by vaseem on 24-12-2013
            string myDocURL = ConfigurationManager.AppSettings["FSSAI_Doc_View_Path"].ToString() + hidFldDoc.Value;
            //string myDocURL = "../writereaddata/" + hidFldDoc.Value;
            //End
            
            hypDocView.NavigateUrl = myDocURL;

        }

    }

    private void BindLable()
    {
        /// <summary>
        /// Purpose                     : This function is used to bind the label for different stages.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 10/06/2016
        /// </summary>
        int docId = Convert.ToInt32(Session["docId"]);
        switch (docId)
        {
            case 12:
                lblFileMsg.Text = "Narcotics certificate";
                break;
            case 2:
                lblFileMsg.Text = "Import License (DGFT)";
                break;
            case 4:
                lblFileMsg.Text = "Ministry of Agriculture Permit";
                break;
            case 5:
                lblFileMsg.Text = "Ministry of Animal Husbandry Permit";
                break;
            case 6:
                lblFileMsg.Text = "Assistant Drug Controller permit";
                break;
            case 29:
                lblFileMsg.Text = "Product Approval";
                break;

        }


    }
    protected void gridDocDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gridDocDetails.PageIndex = e.NewPageIndex;
        BindDetais();   
    }
}
