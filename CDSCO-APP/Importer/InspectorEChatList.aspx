<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="InspectorEChatList.aspx.cs" Inherits="Importer_InspectorEChatList" Title="CDSCO IMPORT CLEARANCE SYSTEM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table width="100%" cellpadding="1" cellspacing="1">
        <tr>
            <td style="height: 25px;">
                <fieldset runat="server" id="Fieldset1" class="login">
                    <legend>List of Application(s) - For eChat Box</legend>
                    <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td>
                                <asp:GridView ID="gvApplications" PageSize="10" AllowPaging="True" runat="server"
                                    PagerStyle-CssClass="pgr" AutoGenerateColumns="false" CssClass="mGrid1" EmptyDataText="No Application(s) Found..."
                                     OnRowDataBound="gvApplications_RowDataBound" OnPageIndexChanging="gvApplications_PageIndexChanging">
                                    <RowStyle />
                                    <AlternatingRowStyle />
                                     <Columns>
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Consignment ID" ItemStyle-Width="10%">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_CID" runat="server" Text='<%#Bind("C_ID")%>'></asp:Label>
                                                <asp:HiddenField ID="hdn_CID" runat="server" Value='<%#Bind("C_ID") %>' />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Exporting Country">
                                            <ItemTemplate>
                                                 <asp:Label runat="server" id="lblCountryName" Text='<%#Bind("CNT") %>' ></asp:Label>
                                                <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' Visible="false"/>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                            <ItemStyle HorizontalAlign="Center" Width="7%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Application Type" ItemStyle-Width="12%" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_AOName" runat="server" Text='<%#Bind("ApplicationType")%>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Applied By" ItemStyle-Width="12%">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAppliedBy" runat="server" Text='<%#Bind("CHACOMP")%>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        
                                        <asp:TemplateField HeaderText="Product Details" ItemStyle-Width="50%">
                                            <ItemTemplate>
                                                <asp:GridView ID="gvAppDetails" runat="server" AutoGenerateColumns="false" CssClass="mGrid2">
                                                    <Columns>
                                                        <asp:BoundField DataField="Importer" HeaderText="IMPORTER" HeaderStyle-Width="30%"
                                                            HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField DataField="BOEDate" HeaderText="BOE DATE" HeaderStyle-Width="20%" HeaderStyle-HorizontalAlign="Center"
                                                            ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField DataField="HS" HeaderText="HSCODE" HeaderStyle-Width="20%" HeaderStyle-HorizontalAlign="Center"
                                                            ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField DataField="PRDCTS" HeaderText="PRODUCT" HeaderStyle-Width="30%" HeaderStyle-HorizontalAlign="Center"
                                                            ItemStyle-HorizontalAlign="Center" />
                                                       
                                                    </Columns>
                                                </asp:GridView>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action" ItemStyle-Width="20%">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkProcess" runat="server" OnClick="lnkProcess_Click" Text="Process"
                                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>
                                                <br />
                                                <asp:HiddenField ID="hdnInsp" runat="server" Value='<%#Bind("InspectionOfficer") %>' />
                                                <asp:HiddenField ID="hdnHSCODE" runat="server" Value='<%#Bind("HSCode") %>' />
                                                <asp:HiddenField ID="hdnCreatedby" runat="server" Value='<%#Bind("Createdby") %>' />
                                                <asp:LinkButton ID="lnk_AppView" runat="server" Visible ="false" OnClick="lnk_AppView_Click" Text="View Application"
                                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                    </Columns>
                                    <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
