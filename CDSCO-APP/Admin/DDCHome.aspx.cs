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
using Laboratory;
using System.Data.SqlClient;
using FSSAI_ImportLogin;
using System.Globalization;

public partial class DDCHome : System.Web.UI.Page
{
    string DDCID;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERID"] == null || Session["USERTYPE"] == null || Session["USERTYPE"].ToString() != "DDC")
        {
            Response.Redirect("~/error.htm");
        }

        if (Session["DDCID"] == null)
        {

        }
        else
        {
            DDCID = Session["DDCID"].ToString();
            if (!IsPostBack)
            {
                BindData();
               
            }
        }



    }

  
    void BindData()
    {
        /// <summary>
        /// Purpose                     : To get List of Application(s) Sent For Payment.
        /// Created by                  : FICS Development Team
        /// Created on                  : Feb 2011
        /// Modification History        : Comments Added by jitendra on 07/06/2016
        /// </summary>
        LaboratoryClient Client = new LaboratoryClient();
        CommonFunctions CF = new CommonFunctions();
        FSSAI_ImportLoginClient LGN = new FSSAI_ImportLoginClient();
        DataSet ds = new DataSet();
 	try
        {

        Client.Open();
        ds = Client.BindDeshBoard(DDCID);
        Client.Close();



            lnk_rejectedADC.Text = ds.Tables[0].Rows[0][0].ToString();
            lnk_Issuance_NOC.Text = ds.Tables[1].Rows[0][0].ToString();

            LinkButton[] LNK = { lnk_rejectedADC, lnk_Issuance_NOC };
            foreach (LinkButton L in LNK)
            {
                if (L.Text.Length < 2)
                {
                    L.Text = "0" + L.Text;
                }
            }

            foreach (LinkButton L in LNK)
            {
                if (int.Parse(L.Text) > 0)
                {
                    L.Enabled = true;
                }
                else
                {
                    L.Enabled = false;
                }
            }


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
   
     


    protected void lnk_rejectedADC_Click(object sender, EventArgs e)
    {
        Response.Redirect("../Admin/BOEtoberejectedbyADC.aspx", false);
    }

    protected void lnk_Issuance_NOC_Click(object sender, EventArgs e)
    {
        Response.Redirect("../Admin/Issuenoc.aspx", false);
    }
}
