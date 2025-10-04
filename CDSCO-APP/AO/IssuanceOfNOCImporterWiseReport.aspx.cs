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
using System.IO;
using RKLib.ExportData;

public partial class AO_IssuanceOfNOCImporterWiseReport : System.Web.UI.Page
{
    
    
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        BindYears();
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
            if (!IsPostBack)
            {
              
                Grid_Bind();

            }
        }
    }
    // start Code for bind dropdown year By vikas (05-06-2024)
    void BindYears()
    {

        for (int i = System.DateTime.Today.Year; i >= 2015; i--)
        {

            ddldrpYear.Items.Add(new ListItem(i.ToString(), i.ToString()));
        }

    }
    // End Code for bind dropdown year By vikas (05-06-2024)

   
    
    
    protected void gvApplication_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_Result.PageIndex = e.NewPageIndex;
        Grid_Bind();
    }


    //start Bind search filters(07-06-24)

    private void Grid_Bind()
    {
        AdminReport.AdminReportClient objcon = new AdminReport.AdminReportClient();

        string consignmentID = txtSrchAppID.Text.Trim();
        string chaLic = txtICNo.Text.Trim();
        string appliedBy = txtICNo.Text.Trim();
        string inspectedBy = txtInspectedBy.Text.Trim();
        string BillofEntry = TxtBOE.Text.Trim();
        string fromDT = txtSrchFDate.Text.Trim();
        string toDT = txtSrchTDate.Text.Trim();
        string Country_Name = ddldrpSrchSourceCountry.SelectedValue == "0" ? "" : ddldrpSrchSourceCountry.SelectedValue;
        string year = Session["AOID"].ToString();//ddldrpYear.SelectedValue == "0" ? "" : ddldrpYear.SelectedValue;

        DataSet ds = objcon.IssuanceNOCReport(consignmentID, chaLic, appliedBy, inspectedBy, BillofEntry, fromDT, toDT, Country_Name, year);
        if (ds != null && ds.Tables.Count > 0)
        {
            grd_Result.DataSource = ds.Tables[0];
            grd_Result.DataBind();
        }
    }

    //End Bind search filters(07-06-24)


    protected void grd_Result_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grd_Result.PageIndex = e.NewPageIndex;
        Grid_Bind();
    }

    protected void grd_Result_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //GridView gvDocument = (GridView)sender;
    }


    


    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }
    void Search()
    {

        Grid_Bind();
    }
    protected void btnViewAll_Click(object sender, EventArgs e)
    {
        Grid_Bind();
    }
    void ResetSearch()
    {
        txtApplicantName.Text = "";
        txtInspectedBy.Text = "";
        txtSrchAppID.Text = "";
        txtSrchFDate.Text = "";
        txtSrchTDate.Text = "";
        ddldrpSrchSourceCountry.SelectedValue = "0";
        TxtBOE.Text = "";
        ddldrpYear.Text = "";

    }

}




