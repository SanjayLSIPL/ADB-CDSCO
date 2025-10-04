<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="MyHomeDashboard.aspx.cs" Inherits="AO_MyHomeDashboard" Title="" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <asp:ScriptManager ID="SM" runat="server">
    </asp:ScriptManager>
  <%-- <div runat="server" style="text-align:center; padding-top:150px;">--%>
    <table style="text-align:center;width:100%;">
        <tr>
            <td>
                 <asp:button runat="server" ID="lnkViewdashboard" Text="View dashboard"
          
           OnClick="lnkViewdashboard_Click" Font-Bold="true" Font-Size="Large" 
          ForeColor="white" CssClass="btn btn-primary"></asp:button>
            </td>
        </tr>

    </table>
     
  <%-- </div>--%>
</asp:Content>