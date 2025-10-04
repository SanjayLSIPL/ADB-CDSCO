<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="DDCHome.aspx.cs" Inherits="DDCHome" Title="CDSCO IMPORT CLEARENCE SYSTEM" %>
  <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <asp:ScriptManager runat="server" ID="scr"></asp:ScriptManager>
    <table align="left" cellpadding="0" cellspacing="0" width="100%" style="margin-top: 25px; background-color:#ffffff;">
       <%-- <tr style="width: 950px;">
                <td >
 		<table id="Table1" runat="server" cellpadding="0" cellspacing="0" style="border-style: none;
                    border-color: inherit; border-width: 0px; float: right;" width="100%">
                    <tr>
                       <td class="style5" align="center" marque>
                           <marquee behavior="alternate" scrolldelay="200"><span style="color: Red;font-size:10pt;" align="center"> 
			   Please note that the Lab analysis report format in FICS shall stand changed from 06/02/2015 to align with the <br />format of Form B of FSS(Laboratory and Sampling Analysis) Regulations, 2011 as per the decision of the FSSAI.</span> 
			   </marquee> 
                        </td>
                    </tr>
                </table>
		</td>
	    </tr>--%>
        <tr>
            <td style="vertical-align: top;">
                <fieldset style="margin: 0;" runat="server" id="fld" class="login">
                    <legend>CURRENT STATISTICS</legend>
                    <table width="100%" cellpadding="0" cellspacing="0" style="margin: 0;">
                        <tr>
                            <td align="left" style="border: 1px solid #C0C0C0; width: 100%; font-family: Tahoma;
                                font-size: small; font-weight: bold; text-align: center;" style="border-style: solid solid solid solid;
                                width: 100%; border-width: 1px; border-color: #C0C0C0; padding-left: 5px;">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 50%; border-right-style: solid;
                                            border-width: 1px; border-color: #C0C0C0">
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <span style="color: #404040; font-weight: bold; font-size: small;">
                                                BOE to be rejected by ADC  : </span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 50%; border-width: 1px;
                                            border-color: #C0C0C0">
                                            <asp:LinkButton runat="server" ID="lnk_rejectedADC" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="True" OnClick="lnk_rejectedADC_Click"
                                               ></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr >
                                        <td align="left" style="border-bottom-style: solid; width: 50%; border-right-style: solid;
                                            border-width: 1px; border-color: #C0C0C0">
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <span style="color: #404040; font-weight: bold; font-size: small;">
                                                Application(s) for Issued of NOC :</span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 50%; border-width: 1px;
                                            border-color: #C0C0C0">
                                            <asp:LinkButton runat="server" ID="lnk_Issuance_NOC" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="True" OnClick="lnk_Issuance_NOC_Click"
                                                ></asp:LinkButton>
                                        </td>
                                    </tr>
                                     
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 100%; height: 20px">
                            </td>
                        </tr>
                         
                         
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
    
   
 
   
</asp:Content>
