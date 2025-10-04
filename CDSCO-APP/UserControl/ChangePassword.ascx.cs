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
using InspectionOfficer;
using FSSAI_ImportLogin;

public partial class UserControl_ChangePassword : System.Web.UI.UserControl
{
    string ID, UserType, EncrptPass = "";
    bool chkValid = true;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERTYPE"] == null)
        {
            Response.Redirect("AOLogin.aspx", false);
        }
        else
        {
            ID = Session["USERID"].ToString();
            UserType = Session["USERTYPE"].ToString();
            EncrptPass = Session["PASSWORD"].ToString();
            lbl_LggdIn.Text = Session["FULLNAME"].ToString();
            string type = Session["USERTYPE"].ToString();
            if (type == "FAO")
            { lbl_AccType.Text = "CDSCO ADC/DI Account"; }
            else if (type == "CHA")
            { lbl_AccType.Text = "Custom House Agent's Account"; }
            else if (type == "IMP")
            { lbl_AccType.Text = "Importer's Account"; }
            else if (type == "INS")
            { lbl_AccType.Text = "WCCB Inspector's Account"; }
            else if (type == "LAB")
            { lbl_AccType.Text = "Laboratory's Account"; }
            else if (type == "CST")
            { lbl_AccType.Text = "Custom Commissioner's Account"; }
            else if (type == "SUP")
            { lbl_AccType.Text = "CDSCO Support Specialyst's Account"; }
             else if (type == "HQ")
            { lbl_AccType.Text = "CDSCO Head Office Account"; }
            else if (type == "FIPSADMIN")
            { lbl_AccType.Text = "CDSCO Head Office Account"; }
        }

    }
    protected void btnChgPass_Click(object sender, EventArgs e)
    {
        try
        {
            InspectionOfficerClient client = new InspectionOfficerClient();
            CompositeDataTypes1 MyInputData = new CompositeDataTypes1();

            string oldPassword = fssai1.Value.Substring(8, 32);
            string newPassword = fssai2.Value.Substring(8, 32);

            FSSAI_ImportLoginClient clientC = new FSSAI_ImportLoginClient();
            clientC.Open();
            DataSet DS = clientC.GetUserDetailsforchangePassword(ID);
            clientC.Close();

            if (oldPassword != DS.Tables[0].Rows[0]["Password"].ToString())
            {
                TR_Error.Visible = true;
                ER_DIV.Visible = true;
                lbl_Error.Text = "Old Password is Incorrect.";
                chkValid = false;
            }
            else if (txtNewPwd.Text.Trim() != txtConPwd.Text.Trim())
            {
                chkValid = false;
                TR_Error.Visible = true;
                ER_DIV.Visible = true;
                lbl_Error.Text = "New Password and Confirm Password does not Match";
                chkValid = false;
            }

            else if (chkValid == true)
            {
                MyInputData.EncptPassword = newPassword;
                MyInputData.Password = txtConPwd.Text.Replace("'", "");
                MyInputData.ID = ID;
                MyInputData.UserType = UserType;
                client.Open();
                int i = client.UpdatePassword(MyInputData);
                client.Close();
                chkValid = true;
            }

            if (chkValid == true)
            {
                TR_Error.Visible = true;
                SC_DIV.Visible = true;
                ER_DIV.Visible = false;
                lbl_Success.Text = "Password Has been changed Succesfully.";
                btnChgPass.Enabled = false;
                btnCencel.Visible = false;
                btnReset.Text = "Go to Login";
                
            }

        }

        catch (Exception Ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "clientScript", "alert('Error Occurred " + Ex.Message.ToString() + "')", true);
        }
    }

    //bool flag()
    //{
    //    if (txtOldPwd.Text.Trim() != oldPassword)
    //    {
    //        TR_Error.Visible = true;
    //        ER_DIV.Visible = true;
    //        lbl_Error.Text = "Old Password is Incorrect.";
    //        chkValid = false;
    //    }
    //    if (txtNewPwd.Text.Trim() != txtConPwd.Text.Trim())
    //    {
    //        chkValid = false;
    //        TR_Error.Visible = true;
    //        ER_DIV.Visible = true;
    //        lbl_Error.Text = "New Password and Confirm Password does not Match";
    //        chkValid = false;
    //    }

    //    return chkValid;
    //}

    void ChangePassword()
    {
        InspectionOfficerClient client = new InspectionOfficerClient();
        CompositeDataTypes1 MyInputData = new CompositeDataTypes1();

        string oldPassword = fssai1.Value.Substring(8, 32);
        string newPassword = fssai2.Value.Substring(8, 32);

        MyInputData.EncptPassword = newPassword;
        MyInputData.Password = txtConPwd.Text.Replace("'", "");
        MyInputData.ID = ID;
        MyInputData.UserType = UserType;
        client.Open();
        int i = client.UpdatePassword(MyInputData);
        client.Close();
    }

    protected void btnCencel_Click(object sender, EventArgs e)
    {

    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        if (btnReset.Text == "Reset")
        {
            txtOldPwd.Text = "";
            txtNewPwd.Text = "";
            txtConPwd.Text = "";
        }
        else
        {
            Session["USERTYPE"] = null;
            Response.Redirect("~/Logout.aspx", false);
            
        }
    }

}
