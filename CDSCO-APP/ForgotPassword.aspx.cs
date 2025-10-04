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
using FSSAI_ImportLogin;

public partial class ForgotPassword : System.Web.UI.Page
{
   
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindSecurityQuestion();
        }
    }

    void BindSecurityQuestion()
    {
        FSSAI_ImportLoginClient client = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {
            client.Open();
            DataSet ds = client.BindQuestion();
            client.Close();
            drpQuestion.DataTextField = "Question";
            drpQuestion.DataValueField = "Question";
            drpQuestion.DataSource = ds;
            drpQuestion.DataBind();
            drpQuestion.Items.Insert(0, new ListItem("-Select your security question-", "0"));
        }
        catch (Exception Ex)
        {
            //string PageName = System.IO.Path.GetFileName(Request.Path);
            //string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            //string ssn = Session["USERTYPE"].ToString();
            //LGN.Open();
            //int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            //LGN.Close();

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }
    }

    protected void btnValidate_Click(object sender, EventArgs e)
    {
        if (ValidateQuestion() == true)
        {
            lblUserID.Text = txtUserName.Text;
            tblSecDetails.Visible = false;
            tblNewPass.Visible = true;
        }
        else
        {
            lblMsg.Text = "Invalid Account Information.";
        }
    }
    protected void btn_Cancel_Click(object sender, EventArgs e)
    {

        Response.Redirect("HOME.aspx");
    }
    protected void btn_Cancel1_Click(object sender, EventArgs e)
    {

        Response.Redirect("HOME.aspx");
    }




    bool ValidateQuestion()
    {
        FSSAI_ImportLoginClient client = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        bool IsUserInfoValid = false;
        try
        {

            client.Open();
            IsUserInfoValid = client.ValidateSecurityQuestion(txtUserName.Text, drpQuestion.SelectedValue, txtAnswer.Text);
            client.Close();
        }
        catch (Exception Ex)
        {
            //string PageName = System.IO.Path.GetFileName(Request.Path);
            //string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            //string ssn = Session["USERTYPE"].ToString();
            //LGN.Open();
            //int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            //LGN.Close();

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }


        return IsUserInfoValid;
    }
    protected void btnChagePassword_Click(object sender, EventArgs e)
    {
        FSSAI_ImportLoginClient client = new FSSAI_ImportLoginClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();

        try
        {

            if (txtNewPass.Text.Length < 6)
            {
                lblMsg1.Text = "Paasword should have atleast six character ";
            }
            else
            {

                client.Open();
                string password = fssai.Value.Substring(8, 32);
                client.UpdateUserPassword(txtUserName.Text, password, txtNewPass.Text);
                //client.UpdateUserPassword(txtUserName.Text, txtNewPass.Text);
                client.Close();
                tblNewPass.Visible = false;
                tblMsg.Visible = true;
            }
        }
        catch (Exception Ex)
        {
            //string PageName = System.IO.Path.GetFileName(Request.Path);
            //string Method_name = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
            //string ssn = Session["USERTYPE"].ToString();
            //LGN.Open();
            //int a = LGN.ErrorLog(PageName, Method_name, Ex.Message, ssn);
            //LGN.Close();

        }

        finally
        {
            CF.WCFProxyHandlingContracts(ref client);
            CF.WCFProxyHandlingContracts(ref LGN);
        }

    }
}
