<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="EChatList.aspx.cs" Inherits="AO_EChatList" Title="CDSCO IMPORT CLEARANCE SYSTEM" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <asp:ScriptManager ID="script1" runat="server"></asp:ScriptManager>
    <table width="100%" cellpadding="1" cellspacing="1">
        <tr>
            <td style="height: 25px;">
                <fieldset runat="server" id="Fieldset1" class="login">
                    <legend>List of Application(s) - For eChat Box</legend>
                      <!---Created by nandan rai(29/07/2015)-->
                      <asp:Panel runat="server" ID="panel1">
                            <div style="font-weight: bold;">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td style="color: #E5E5E5; background-color: #3B5998;" align="left">Click Here For Search Options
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
                                                <tr>
                                                    <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px; font-family: Tahoma; font-size: small; font-weight: bold;">Consignment ID:
                                                    </td>
                                                    <td style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                      
                                                        <asp:TextBox ID="txtBoe" CssClass="TextWatermarkCss" runat="server" Width="170px" Placeholder="ICA2012110000XXXX" Font-Italic="true"></asp:TextBox>
                                                             
                                                    </td>
                                                    </tr>
                                                <tr>
                                                    
                                                    <td colspan="4" style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px; font-family: Tahoma; font-size: small; font-weight: bold;">
                                                       <center>
                                                         <asp:Button ID="BtnSearch" runat="server" Text="Search" CssClass="button" ToolTip="Search" style="width:70px;" OnClick="BtnSearch_Click" />
                                                         <asp:Button ID="BtnShowAll" runat="server" Text="Show All" CssClass="button" ToolTip="Show All" style="width:70px;" OnClick="BtnShowAll_Click"/>
                                                           </center>
                                                    </td>
                                                </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                          </asp:Panel>
                       <cc1:collapsiblepanelextender id="cpe" runat="Server" targetcontrolid="panel2" collapsedsize="0"
                            expandedsize="85" collapsed="True" expandcontrolid="panel1" collapsecontrolid="panel1"
                            autocollapse="False" autoexpand="False" textlabelid="Label3" collapsedtext="(Show Details...)"
                            expandedtext="(Hide Details...)" imagecontrolid="Image1" expandedimage="~/Images/Expndmage1.png"
                            collapsedimage="~/Images/Expndmage2.png">
                        </cc1:collapsiblepanelextender>
                      <!---end nandan rai(29/07/2015)-->
                    <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td>
                               <asp:GridView ID="gvApplications" runat="server" AutoGenerateColumns="false" AllowPaging="True"
                                EmptyDataText="No Application Found" CssClass="mGrid1"
                                Width="100%" PageSize="12" PagerSettings-Mode="Numeric" OnRowDataBound="gvApplications_RowDataBound" OnPageIndexChanging="gvApplications_PageIndexChanging"  >
                                <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <%-- <asp:TemplateField HeaderText="Select">
                                        <ItemTemplate>
                                            <asp:CheckBox runat="server" ID="chk_Select" />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>--%>
                            <asp:TemplateField HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true"
                                HeaderText="Consignment ID" SortExpression="AppWithDate">
                                <ItemTemplate>
                                    <asp:HiddenField ID="hdnToAssigned" runat="server" Value='<%#Bind("AssignedFlag")%>' />
                                    <asp:Label ID="lbl_CID" runat="server" Text='<%# Bind("AppWithDate") %>'></asp:Label><asp:HiddenField
                                        ID="hdnAppID1" runat="server" Value='<%#Bind("App_ID")%>' /><br />
                                    <asp:Label ID="lblDeniedbyTO" runat="server" Text='' ForeColor="Red" OnClick="LogDetails(this);" Font-Size="10px" title='<%# Eval("App_ID") %>'  style="cursor:pointer;"></asp:Label>

                                    

                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Applied By" DataField="CHA" SortExpression="CHA" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true">
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Exporting Country">
                                <ItemTemplate>
                                    <asp:Label runat="server" id="lblCountryName" Text='<%#Bind("CNT") %>' ></asp:Label>
                                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' Visible="false" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                              <%--Added By Nandan Rai date 16/01/2016 for show PADR or NON PADR--%>
                             <asp:TemplateField HeaderText="Type">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="Labl_PADR" Text='<%#Bind("PADR") %>' Style="display:none;"/>
                                    <asp:Label runat="server" ID="Labl_PADS" Text='<%#Bind("PADS") %>'/>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>

                              
                            <%--End Nandan Rai --%>
                            <asp:TemplateField HeaderText="Product Details">
                                <ItemTemplate>
                                    <asp:GridView CssClass="mGrid2" runat="server" ID="grd_Products" Width="100%" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:TemplateField HeaderText="IMPORTER">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl" runat="server" Text='<%# Bind("IMP") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                                <ItemStyle HorizontalAlign="Center" Width="25%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="BOE">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl9" runat="server" Text='<%# Bind("BOE") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="BOE DATE">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl1" runat="server" Text='<%# Bind("BOED") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="DESCRIPTION">
                                                <ItemTemplate>
                                                    &nbsp;
                                                    <asp:Label ID="lbl3" runat="server" Text='<%# Bind("PRD") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="40%" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="59%" />
                                <ItemStyle HorizontalAlign="Center" Width="59%" />
                            </asp:TemplateField> 
                                      <asp:TemplateField HeaderText="Action" ItemStyle-Width="20%">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkProcess" runat="server" OnClick="lnkeChat_Click" Text="eChat Box"
                                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>
                                                <br />
                                                <asp:HiddenField ID="hdnCID" runat="server" Value='<%#Bind("App_ID") %>' />
                                                <asp:HiddenField ID="hdnInsp" runat="server" Value='<%#Bind("InspOfficerID") %>' />
                                                <asp:HiddenField ID="hdnCreatedby" runat="server" Value='<%#Bind("Createdby") %>' />
                                                <asp:LinkButton ID="lnk_AppView" runat="server" Visible ="false" OnClick="lnk_AppView_Click" Text="View Application"
                                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                      </Columns>
                                    </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
