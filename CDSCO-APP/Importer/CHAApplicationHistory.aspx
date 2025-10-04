<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="CHAApplicationHistory.aspx.cs" Inherits="CHA_Module_CHAApplicationHistory"
    Title="CDSCO IMPORT CLEARANCE SYSTEM" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table width="100%" cellpadding="0" cellspacing="0">
        <tr>
            <td>
                <asp:ScriptManager runat="server" ID="scr">
                </asp:ScriptManager>
 <fieldset runat="server" id="Fieldset1" class="login" style="margin: 0px;">
  <legend>List of Application(s) - For Approved NOC </legend>
   <div style="width: 100%;">
    <asp:Panel runat="server" ID="panel1">
        <div style="font-weight: bold;">
            <table width="100%" cellpadding="0" cellspacing="0">
                <tr>
                    <td style="color: #E5E5E5; background-color: #3B5998;" align="left">
                        Click Here For Search Options
                        <asp:Label ID="Label3" runat="server"></asp:Label>
                    </td>
                    <td style="color: #E5E5E5; background-color: #3B5998;" align="right">
                        <asp:Image ID="Image1" runat="server" Height="20px" Width="21px" AlternateText="(Show Details...)" />
                    </td>
                </tr>
            </table>
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="panel2" Width="100%" HorizontalAlign="center">
        <div>
            <table width="100%">
                <tr>
                    <td align="left">
                        <table id="TB_Search" runat="server" width="100%" cellpadding="0" cellspacing="0"
                            style="font-family: Tahoma; font-size: larger; font-weight: bold; margin-top: 15px;">
                            <tr style="font-weight: bold; text-align: left; border-style: none solid solid solid;
                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                <td style="color: #000000; width: 25%; text-align: left; border: 1px solid #C0C0C0;
                                    padding-left: 5px; font-family: Tahoma; font-size: small; font-weight: bold;">
                                    Consignment ID
                                </td>
                                <td style="text-align: left; width: 25%; border-style: solid solid solid none; border-width: 1px;
                                    border-color: #C0C0C0; padding-left: 5px">
                                    <asp:TextBox ID="txtConsignmentID" CssClass="textEntry1" runat="server" Width="170px"></asp:TextBox>
                                    <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender1"
                                        runat="server" TargetControlID="txtConsignmentID" WatermarkText="ICA20110600XXXXXX">
                                    </cc1:TextBoxWatermarkExtender>
                                </td>
                                 <td style="color: #000000; width: 25%; text-align: left; border: 1px solid #C0C0C0;
                                    padding-left: 5px; font-family: Tahoma; font-size: small; font-weight: bold;">Year
                                 </td>
                                     <td style="text-align: left; width: 25%; border-style: solid solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; padding-left: 5px">
                                      <asp:DropDownList ID="ddlYear" runat="server" Width="170px">
                                      </asp:DropDownList>
                                  </td>
                            </tr>
                             
                            <tr>
                                <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid;
                                    border-width: 1px; border-color: #C0C0C0">
                                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" Width="70px"
                                    OnClick="btnSearch_Click" />
                                    <asp:Button ID="btnViewAll" runat="server" Text="Show All" CssClass="button" Width="70px"
                                    OnClick="btnViewAll_Click" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
    </asp:Panel>
    <cc1:CollapsiblePanelExtender ID="cpe" runat="Server" TargetControlID="panel2" CollapsedSize="0"
        ExpandedSize="120" Collapsed="True" ExpandControlID="panel1" CollapseControlID="panel1"
        AutoCollapse="False" AutoExpand="False" TextLabelID="Label3" CollapsedText="(Show Details...)"
        ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
        CollapsedImage="~/Images/Expndmage2.png">
    </cc1:CollapsiblePanelExtender>
</div>
                    <asp:GridView ID="gvProducts" runat="server" CssClass="mGrid1" PagerStyle-CssClass="pgr"
                        AutoGenerateColumns="false" OnDataBound="gvProducts_DataBound" PageSize="10"
                        OnRowDataBound="gvProducts_RowDataBound" Width="100%" OnPageIndexChanging="gvProducts_PageIndexChanging"
                        EmptyDataText="No NOC history available for this Custom House Agent" EmptyDataRowStyle-HorizontalAlign="Center">
                        <Columns>
                            <%--<asp:TemplateField HeaderText="Sr No" ItemStyle-Width="5%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_sr" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="5%"></ItemStyle>
                            </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="Consignment ID" ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_ConID" runat="server" Text='<%#Bind("App_ID")%>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="10%"></ItemStyle>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Importer" ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblImporter" runat="server" Text='<%#Bind("Importer")%>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="10%"></ItemStyle>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Product" ItemStyle-Width="15%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblProduct" runat="server" Text='<%#Bind("Prd")%>'></asp:Label>
                                    <asp:HiddenField ID="hdnHS" runat="server" Value='<%#Bind("HS")%>' />
                                    <asp:HiddenField ID="hdnItem" runat="server" Value='<%#Bind("Item")%>' />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="15%"></ItemStyle>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Scrutiny Status" ItemStyle-Width="6%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                   <asp:Label ID="lblScrutiny" runat="server" Text='<%#Bind("Status")%>' Visible="false"></asp:Label>
                                
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="6%"></ItemStyle>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Payment" ItemStyle-Width="7%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblPayment" runat="server" Text="Completed"></asp:Label>
                                    <asp:HiddenField ID="hdnPayment" runat="server" Value='<%#Bind("St")%>' />
                                    <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("App_ID")%>' />
                                    <asp:HiddenField ID="Status" runat="server" Value='<%#Bind("STATUS1")%>' />
                                    <asp:HiddenField ID="SampleRequired" runat="server" Value='<%#Bind("ISR")%>' />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="7%"></ItemStyle>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Appointment" ItemStyle-Width="12%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblAppoint" runat="server" Text='<%#Bind("InspOff")%>' Visible="false"></asp:Label>
                                    <asp:HiddenField ID="hdnAppoint" runat="server" Value='<%#Bind("InspOff")%>' />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="12%"></ItemStyle>
                            </asp:TemplateField>
                           <%-- <asp:TemplateField HeaderText="Sampling Details" ItemStyle-Width="40%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblSampleDes" runat="server" Text="N/A" Visible="false"></asp:Label>
                                    <asp:GridView ID="gvSample" runat="server" CssClass="mGrid2" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sample ID" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSamID" runat="server" Text='<%#Bind("SamID")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Forwarded to Lab" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="hdnSubToLab" runat="server" Value='<%#Bind("S_ID")%>' />
                                                    <asp:Label ID="lblSubmitToLab" runat="server" Text='<%#Bind("Lab")%>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Lab Clearance" ItemStyle-HorizontalAlign="Center" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRes" runat="server" Text='<%#Bind("Res")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                    <asp:Label ID="lblSample" runat="server" Text='<%#Bind("SampleNotReq")%>' Visible="false"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="40%"></ItemStyle>
                            </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="NOC" ItemStyle-Width="5%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblNOC" runat="server" Text='<%#Bind("NOC")%>' Visible="false"></asp:Label>
                                    <asp:HiddenField ID="hdnNOC" runat="server" Value='<%#Bind("NOC")%>' />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="5%"></ItemStyle>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="5%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                     <asp:LinkButton ID="lnkViewDetails" runat="server" Text=" View Details" OnClick="lnkViewDetails_Click"
                                       Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Width="100px" /><br />
                                    <asp:LinkButton ID="lnk_CID" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                        ForeColor="#3B5998" Font-Bold="True" OnClick="lnk_CID_Click" Text="View Application"></asp:LinkButton>
                                    <asp:HiddenField ID="hdnAppID1" runat="server" Value='<%#Bind("App_ID")%>' />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="5%"></ItemStyle>
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle HorizontalAlign="Right" />
                    </asp:GridView>
                    <asp:LinkButton ID="lnk_show_all" Font-Bold="true" CssClass="redlink_mini" Font-Size="X-Small"
                        Font-Names="tahoma" ForeColor="#3B5998" runat="server" OnClick="lnk_show_all_Click"></asp:LinkButton>
                </fieldset>
            </td>
        </tr>
    </table>
        <table width="100%">
    <tr>
        <td>
            <asp:UpdatePanel ID="updtPnlModal" runat="server">
                    <ContentTemplate>
                        <asp:Panel ID="PanelModal" Height="500px" Width="1000px" runat="server" Style="cursor: move; background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto; text-align: center;">
                            <div style="text-align: right; width: 1000px;">
                                <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                                <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                                    ToolTip="Click here to close" OnClick="imgBtnClose_Click" CausesValidation="false" />
                           
                            <table width="100%" cellpadding="0" cellspacing="0" id="trApp" runat="server">
                                <tr>
                                    <td>&nbsp;</td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:GridView CssClass="mGrid2" runat="server" ID="grd_Products" OnRowDataBound="gvSample_RowDataBound" Width="100%" AutoGenerateColumns="false">
                                             <Columns>
                                                 <asp:TemplateField HeaderText="Sample ID">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblSamID" runat="server" Text='<%#Bind("SamID")%>'></asp:Label>
                                                     </ItemTemplate>
                                                     <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                                     <ItemStyle HorizontalAlign="Center" Width="25%" />
                                                 </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="Forwarded to Lab" ItemStyle-HorizontalAlign="Center">
                                                     <ItemTemplate>
                                                         <asp:HiddenField ID="hdnSubToLab" runat="server" Value='<%#Bind("S_ID")%>' />
                                                         <asp:Label ID="lblSubmitToLab" runat="server" Text='<%#Bind("Lab")%>' Visible="false"></asp:Label>
                                                     </ItemTemplate>
                                                     <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                                     <ItemStyle HorizontalAlign="Center" Width="25%" />
                                                 </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="Lab Clearance" ItemStyle-HorizontalAlign="Center" Visible="false">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblRes" runat="server" Text='<%#Bind("Res")%>'></asp:Label>
                                                     </ItemTemplate>
                                                      <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                                      <ItemStyle HorizontalAlign="Center" Width="25%" />
                                                 </asp:TemplateField>
                                            </Columns>          
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <cc1:ModalPopupExtender ID="MPE1" runat="server" TargetControlID="hdTargetControl"
                            PopupControlID="PanelModal" DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize"
                            BackgroundCssClass="modalBackground" Drag="false">
                        </cc1:ModalPopupExtender>
                    </ContentTemplate>
                </asp:UpdatePanel>
        </td>
    </tr>
</table>

</asp:Content>
