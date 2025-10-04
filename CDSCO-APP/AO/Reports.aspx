<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
   CodeFile="Reports.aspx.cs" Inherits="AO_Reports" Title="CSDCO IMPORT CLEARANCE SYSTEM" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script type="text/javascript">
        function printDetails() {
            var DocumentContainer = document.getElementById("DivPrintDetails");
            var WindowObject = window.open('', "PrintWindow", "width=1000,height=1000,top=200,left=200,toolbars=no,scrollbars=no,status=no,resizable=no");
            WindowObject.document.writeln(DocumentContainer.innerHTML);
            WindowObject.document.close(); WindowObject.focus();
            WindowObject.print(); WindowObject.close();
        }

    </script>


    <style type="text/css">
        .tdRight
        {
            text-align: center;
            width: 25%;
            font-weight: bold;
        }
        .tdLeft
        {
            text-align: left;
            width: 25%;
        }
        .tabBorder
        {
            width: 100%;
            border: solid 1px black;
        }
    </style>
    <asp:ScriptManager ID="ScriptSample" runat="server">
    </asp:ScriptManager>
            <table width="100%">
                <tr>
                    <td>
                        <div id="DivPrintDetails">
                            <table id="tabSearchDetails" width="100%">
                                <tr>
                                    <td align="left">
                                         <div style="width: 100%;">
                                         <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                                <legend style="margin: 0;">Fill Search Option for Search Report</legend>
                                <div style="width: 100%;">
                                    <asp:Panel runat="server" ID="panel1">
                                        <div style="font-weight: bold;">
                                            <table width="100%" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td style="color: #E5E5E5; background-color: #3B5998;" align="left">Click Here For Search Options
                                                        <asp:Label ID="Label1" runat="server" Text=""></asp:Label>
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
                                    <%--<tr valign="top">--%>
                                    <tr>
                                        <td align="left">
                                             <table id="TB_Search" runat="server" width="100%" cellpadding="0" cellspacing="0"
                                                style="font-family: Tahoma; font-size: larger; font-weight: bold; margin-top: 15px;">
                                                <tr>
                                                    <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px;
                                                        font-family: Tahoma; font-size: small; font-weight: bold;">
                                                        Consignment ID
                                                    </td>
                                                    <td style="text-align: left; border-style: solid solid solid none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtSrchAppID" CssClass="textEntry" runat="server" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender1"
                                                            runat="server" TargetControlID="txtSrchAppID" WatermarkText="ICA2012110000XXXX">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold;
                                                        text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma;
                                                        font-size: small;">
                                                        Exporting Country
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:DropDownList ID="drpSrchSourceCountry" runat="server" Width="170px">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                        padding-left: 5px; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                                        BOE No.
                                                    </td>
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        <asp:TextBox ID="txtBOES" runat="server" MaxLength="7" onkeypress="return isNumberKey(event);"
                                                            Font-Names="Tahoma" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender4"
                                                            runat="server" TargetControlID="txtBOES" WatermarkText="6788XXX">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        IE CODE
                                                    </td>
                                                    <td style="font-size: small; text-align: left; border-style: none solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtIECODS" runat="server" MaxLength="10" onkeypress="return isNumberKey(event);"
                                                            Font-Names="Tahoma" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender5"
                                                            runat="server" TargetControlID="txtIECODS" WatermarkText="0306001XXX">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                        border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        HS Code
                                                    </td>
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        <asp:TextBox ID="txtHSCode" runat="server" Font-Names="Tahoma" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender6"
                                                            runat="server" TargetControlID="txtHSCode" WatermarkText="12345678">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        Manufacturer
                                                    </td>
                                                    <td style="font-size: small; text-align: left; font-weight: bold; color: #000000;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        <asp:TextBox ID="txtManufacturer" runat="server" Font-Names="Tahoma" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender7"
                                                            runat="server" TargetControlID="txtManufacturer" WatermarkText="Manufacturer Name">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="text-align: left; padding-left: 5px; border-style: none solid solid solid;
                                                        border-width: 1px; color: #000000; border-color: #C0C0C0; font-family: Tahoma;
                                                        font-size: small;">
                                                        From Date<span style="color:red;">*</span>
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtSrchFDate" runat="server" Font-Names="Tahoma" Width="170px" onkeypress="return false;"
                                                            onPaste="return false"></asp:TextBox>
                                                        <%-- <asp:Image ID="img_CalFrom" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Please Enter From Date." />--%>
                                                        <cc1:CalendarExtender ID="CalFromDate" runat="server" TargetControlID="txtSrchFDate"
                                                            PopupButtonID="txtSrchFDate" PopupPosition="BottomLeft" Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender2"
                                                            runat="server" TargetControlID="txtSrchFDate" WatermarkText="DD/MM/YYYY">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                        color: #000000; border-color: #C0C0C0; padding-left: 5px; font-family: Tahoma;
                                                        font-size: small;">
                                                        To Date<span style="color:red;">*</span>
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtSrchTDate" runat="server" Font-Names="Tahoma" Width="170px" onkeypress="return false;"
                                                            onPaste="return false"></asp:TextBox>
                                                        <%--<asp:Image ID="img_CalTo" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Please Enter To Date." />--%>
                                                        <cc1:CalendarExtender ID="CalToDate" runat="server" TargetControlID="txtSrchTDate"
                                                            PopupButtonID="txtSrchTDate" PopupPosition="BottomLeft" Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender3"
                                                            runat="server" TargetControlID="txtSrchTDate" WatermarkText="DD/MM/YYYY">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                   <%--Added by nandan rai date 19/01/2016 for search PADR or NON PADR--%> 
                                                  <tr>
                                                    <td style="text-align: left; padding-left: 5px; border-style: none solid solid solid;
                                                        border-width: 1px; color: #000000; border-color: #C0C0C0; font-family: Tahoma;
                                                        font-size: small;">
                                                        Drug Name
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtDrugName" runat="server" Font-Names="Tahoma" Width="170px"></asp:TextBox>
                                                        
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender8"
                                                            runat="server" TargetControlID="txtDrugName" WatermarkText="Drug Name">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                        color: #000000; border-color: #C0C0C0; padding-left: 5px; font-family: Tahoma;
                                                        font-size: small;">
                                                        Port Name
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                         <asp:DropDownList ID="txtPortName" runat="server" Width="170px">
                                                        </asp:DropDownList>
                                                        
                                                    </td>
                                                </tr>
                                                
                                                <tr>
                                                     <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold;
                                                        text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma;
                                                        font-size: small;">
                                                         Country of Origin
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:DropDownList ID="ddlCountryOrgin" runat="server" Width="170px">
                                                        </asp:DropDownList>
                                                    </td>
                                                     
                                                </tr>


                                                   

                                                <%--End Nandan Rai--%>
                                                <tr>
                                                    <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid;
                                                        border-width: 1px; border-color: #C0C0C0">
                                                        <asp:Button ID="Button1" runat="server" Text="Search" CssClass="button" Width="70px"
                                                            OnClick="btnSearch_Click" OnClientClick="return Velidate();" />
                                                        
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>

                                  
                                </table>
                            </div>
                        </asp:Panel>
                        <cc1:CollapsiblePanelExtender ID="cpe" runat="Server" TargetControlID="panel2" CollapsedSize="0"
                            ExpandedSize="200" Collapsed="True" ExpandControlID="panel1" CollapseControlID="panel1"
                            AutoCollapse="False" AutoExpand="False" TextLabelID="Label1" CollapsedText="(Show Details...)"
                            ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                            CollapsedImage="~/Images/Expndmage2.png">
                        </cc1:CollapsiblePanelExtender>
                    </div>
                                   </fieldset>
                                </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <table width="100%">
                                            <tr>
                                                <td style="width: 60%; text-align: right;">
                                                    <asp:LinkButton ID="linkExportExcel" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998"
                                                        Font-Bold="True" runat="server" Text="Export To Excel" OnClick="linkExportExcel_Click"></asp:LinkButton>
                                                    ||
                                                    <asp:LinkButton runat="server" ID="LinkPrint" Font-Size="X-Small" Font-Names="tahoma"
                                                        ForeColor="#3B5998" Font-Bold="True" OnClientClick="printDetails()">PRINT</asp:LinkButton>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                            <table width="100%" id="tabDisplay">
                                <tr>
                                    <td>
                                        <asp:GridView CssClass="mGrid1" runat="server" EmptyDataText="No New NOC Application(s) Are Available At This Time."
                        PageSize="10" AllowPaging="True" ID="grd_AllNew" Width="100%"
                        AutoGenerateColumns="False" OnPageIndexChanging="grd_AllNew_PageIndexChanging"
                         AllowSorting="True">
                        <EmptyDataRowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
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
                             <asp:TemplateField HeaderText="Port Name">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblPortName" Text='<%#Bind("port_name") %>'/>
                                   
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Type" Visible="false">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="Labl_PADR" Text='<%#Bind("PADR") %>' Style="display:none;"/>
                                    <asp:Label runat="server" ID="Labl_PADS" Text='<%#Bind("PADS") %>'/>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>

                              
                            <%--End Nandan Rai --%>
                          <%--  <asp:TemplateField HeaderText="Product Details">
                                <ItemTemplate>
                                    <asp:GridView CssClass="mGrid2" runat="server" ID="grd_Products" Width="100%" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:TemplateField HeaderText="IMPORTER">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl" runat="server" Text='<%# Bind("IMP") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="IE Code">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl9" runat="server" Text='<%# Bind("IECODE") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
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
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="HS CODE">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl2" runat="server" Text='<%# Bind("HS") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Country Origin">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCountryOPM" runat="server" Text='<%# Bind("CountryOPM") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Manufacturer Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblManufacturerDetails" runat="server" Text='<%# Bind("ManufacturerDetails") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Drug Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDrugMedicalCosmetics" runat="server" Text='<%# Bind("DrugMedicalCosmetics") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Description & Remarks">
                                                <ItemTemplate>
                                                    &nbsp;
                                                    <asp:Label ID="lbl3" runat="server" Text='<%# Bind("PRD") %>'></asp:Label></ItemTemplate>
                                               <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                <ItemStyle HorizontalAlign="Center" Width="20%" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="79%" />
                                <ItemStyle HorizontalAlign="Center" Width="79%" />
                            </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="Actions" >
                                <ItemTemplate>
                                     <asp:LinkButton ID="lnkViewDetails" runat="server" Text=" View Details" OnClick="lnkViewDetails_Click"
                                     Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Width="100px" /><br />
                                    <asp:HiddenField ID="hdnAppIDL" runat="server" Value='<%#Bind("App_ID")%>' />
                                     <!--Created by nandan rai(17/07/2015-->
                                      <asp:HiddenField ID="Hdncutomeflag" runat="server" Value='<%#Bind("CustomFlag")%>' />
                                     <asp:HiddenField ID="HdnPortID" runat="server" Value='<%#Bind("PortID")%>' />
                                     <asp:HiddenField ID="HdnCFSLocation" runat="server" Value='<%#Bind("CFSLocation")%>' />
                                  
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                        <EditRowStyle HorizontalAlign="Center" />
                    </asp:GridView>
                        <div align="center" style="width: 100%;">
                        <div align="center" runat="server" id="Div1" visible="false" style="border: 1px solid #FF3399;
                            height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                            font-weight: bold; color: #CC0066;">
                            <asp:Label runat="server" ID="lbl_Div1"></asp:Label>
                        </div>
                    </div>
                     </td>
                    </tr>
                     </table>
                                    <table width="100%">
    <tr>
        <td>
            <div>
                <asp:UpdatePanel ID="updtPnlModal" runat="server">
                    <ContentTemplate>
                        <asp:Panel ID="PanelModal" Height="500px" Width="1000px" runat="server" Style="cursor: move; background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto; text-align: center;">
                            <div style="text-align: right; width: 1000px;">
                                <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                                <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                                    ToolTip="Click here to close" OnClick="imgBtnClose_Click" CausesValidation="false" />
                            </div>
                            <table width="100%" cellpadding="0" cellspacing="0" id="trApp" runat="server">
                                <tr>
                                    <td>&nbsp;</td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:GridView CssClass="mGrid2" runat="server" ID="grd_Products" Width="100%" AutoGenerateColumns="false">
                                                                                     <Columns>
     <asp:TemplateField HeaderText="IMPORTER">
         <ItemTemplate>
             <asp:Label ID="lbl" runat="server" Text='<%# Bind("IMP") %>'></asp:Label></ItemTemplate>
         <HeaderStyle HorizontalAlign="Center" Width="15%" />
         <ItemStyle HorizontalAlign="Center" Width="15%" />
     </asp:TemplateField>
    <%-- <asp:TemplateField HeaderText="IE Code">
         <ItemTemplate>
             <asp:Label ID="lbl9" runat="server" Text='<%# Bind("IECODE") %>'></asp:Label></ItemTemplate>
         <HeaderStyle HorizontalAlign="Center" Width="10%" />
         <ItemStyle HorizontalAlign="Center" Width="10%" />
     </asp:TemplateField>--%>
     <asp:TemplateField HeaderText="BOE">
         <ItemTemplate>
             <asp:Label ID="lbl9" runat="server" Text='<%# Bind("BOE") %>'></asp:Label></ItemTemplate>
         <HeaderStyle HorizontalAlign="Center" Width="10%" />
         <ItemStyle HorizontalAlign="Center" Width="10%" />
     </asp:TemplateField>
     <asp:TemplateField HeaderText="BOE DATE">
         <ItemTemplate>
             <asp:Label ID="lbl1" runat="server" Text='<%# Bind("BOED") %>'></asp:Label></ItemTemplate>
         <HeaderStyle HorizontalAlign="Center" Width="10%" />
         <ItemStyle HorizontalAlign="Center" Width="10%" />
     </asp:TemplateField>
     <asp:TemplateField HeaderText="HS CODE">
         <ItemTemplate>
             <asp:Label ID="lbl2" runat="server" Text='<%# Bind("HS") %>'></asp:Label></ItemTemplate>
         <HeaderStyle HorizontalAlign="Center" Width="10%" />
         <ItemStyle HorizontalAlign="Center" Width="10%" />
     </asp:TemplateField>
      <asp:TemplateField HeaderText="Country Origin">
         <ItemTemplate>
             <asp:Label ID="lblCountryOPM" runat="server" Text='<%# Bind("CountryOPM") %>'></asp:Label></ItemTemplate>
         <HeaderStyle HorizontalAlign="Center" Width="10%" />
         <ItemStyle HorizontalAlign="Center" Width="10%" />
     </asp:TemplateField>

     <asp:TemplateField HeaderText="Manufacturer Name">
         <ItemTemplate>
             <asp:Label ID="lblManufacturerDetails" runat="server" Text='<%# Bind("ManufacturerDetails") %>'></asp:Label></ItemTemplate>
         <HeaderStyle HorizontalAlign="Center" Width="10%" />
         <ItemStyle HorizontalAlign="Center" Width="10%" />
     </asp:TemplateField>
     <asp:TemplateField HeaderText="Drug Name">
         <ItemTemplate>
             <asp:Label ID="lblDrugMedicalCosmetics" runat="server" Text='<%# Bind("DrugMedicalCosmetics") %>'></asp:Label></ItemTemplate>
         <HeaderStyle HorizontalAlign="Center" Width="10%" />
         <ItemStyle HorizontalAlign="Center" Width="10%" />
     </asp:TemplateField>

     <asp:TemplateField HeaderText="Description & Remarks">
         <ItemTemplate>
             &nbsp;
             <asp:Label ID="lbl3" runat="server" Text='<%# Bind("PRD") %>'></asp:Label></ItemTemplate>
        <HeaderStyle HorizontalAlign="Center" Width="20%" />
         <ItemStyle HorizontalAlign="Center" Width="20%" />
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
            </div>

        </td>
    </tr>
</table>
                        </div>
                    </td>
                </tr>
            </table>
            <asp:UpdateProgress ID="PageProgressIndicator" runat="server">
                <ProgressTemplate>
                    <div style="height: 400px; width: 400px; position: fixed; left: 450px; top: 400px;">
                        <img src="../Images/ajax-loader.gif" alt="Loading" height="200px" width="200px" />
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>
       
        <Triggers>
            <asp:PostBackTrigger ControlID="linkExportExcel" />
        </Triggers>
</asp:Content>
