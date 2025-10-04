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
using System.Data.SqlClient;
using FSSAI_Officer;
using FSSAI_ImportLogin;
using System.Collections.Generic;

public partial class AO_MyHomeDashboard : System.Web.UI.Page
{
    string AOID;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["AOID"] == null || Session["AOID"].ToString() == "")
        {
            Response.Redirect("../Home.aspx");
        }
        else
        {
            AOID = Session["AOID"].ToString();
            if (!IsPostBack)
            {
                BlockCSRF obj = new BlockCSRF();
                bool ValidFlag = obj.CheckInputPage(Request.QueryString["ReqID"].ToString(), Session["AdminRandomNumber"].ToString());

                if (!ValidFlag)
                {
                    Session.Abandon();
                    Response.Redirect("../csrfattack.htm");
                }
                URLRandomNumber randomnumber = new URLRandomNumber();
                Session["AdminRandomNumber"] = randomnumber.GenerateRandomCode();
            }
        }
    }
    
    protected void lnkViewdashboard_Click(object sender, EventArgs e)
    {
        Response.Redirect("MyHome.aspx", false);

    }
}
