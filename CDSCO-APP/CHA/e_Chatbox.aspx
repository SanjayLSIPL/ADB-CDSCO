<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="e_Chatbox.aspx.cs" Inherits="CHA_e_Chatbox" Title="CDSCO IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="obout_Flyout2_NET" Namespace="OboutInc.Flyout2" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagName="ConsignmentDetails"
    TagPrefix="CD" %>
<%@ Register Src="~/UserControl/ConsignmentProducts.ascx" TagName="ConsignmentPRD"
    TagPrefix="PRD" %>
<%@ Register Src="~/UserControl/Scrutiny.ascx" TagName="SCRPRD" TagPrefix="SCR" %>
<%@ Register Src="~/UserControl/CHADetails.ascx" TagName="chadetails" TagPrefix="cha" %>
<%@ Register Src="~/UserControl/ChaRepDetails.ascx" TagName="CHAREP" TagPrefix="REP" %>
<%@ Register Src="~/UserControl/ConsignmentDocs.ascx" TagName="ConsignmentDocs" TagPrefix="CDocs" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <script src="../JS/jquery-1.6.min.js"></script>
    <style type="text/css">
        .blinkytext {
            font-family: Arial, Helvetica, sans-serif;
            font-size: 1.2em;
            color: red;
            font-style: normal;
            font-weight: bold;
        }

        .QuickLinksFlyoutPopup {
            background-color: white;
            border: solid 1px silver;
            padding: 0px;
        }

        .list {
            font-family: Verdana;
            font-size: 8pt;
            color: Black;
            font-weight: bold;
            text-decoration: none;
            padding: 0px;
        }

        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.7;
        }

        .style1 {
            height: 18px;
        }
    </style>

    <script type="text/javascript">
        function GetAlert() {

            var val = confirm('Are you sure you want to Delete the file');
            if (val == true) {
                return;
            }

            else {

                return false;
            }
        }
    </script>


   
    <%--//**********  Added By nandan Rai date (29/01/2016)*************--%>
    <script type="text/javascript">
        $(document).ready(function () {
            var PADR = '<%=Session["NPADR"]%>';
            $('[Id$=LblPADRMSG]').hide();
            if (PADR == 'PADR') {
                $('[Id$=LblPADRMSG]').show();
                $('[Id$=LblPADRMSG]').text('Application for PADS');
                $('[Id$=Fieldset5]').hide();
                $('[Id$=TdFRD]').hide();

            }

            $('[Id$=txt_NoOfSamples]').keyup(function (evt) {
                debugger;
                var tr = $(this).closest('tr');
                var noof = tr.find($('[Id$=txt_NoOfSamples]')).val();
                var isvalid;
                isvalid = isNum(evt)
                if (isvalid == false) {
                    tr.find($('[Id$=txt_NoOfSamples]')).val("");
                }
                //alert(noof);
            });
            function isNum(evt) {

                var charCode = (evt.which) ? evt.which : event.keyCode
                if ((charCode >= 48 && charCode <= 57) || (charCode >= 96 && charCode <= 105))
                    return true;

                return false;
            }
             

            
            //End Nandan rai
        });

    </script>
    <%--//**********  End nandan Rai*************--%>
    <%-- <asp:ScriptManager ID="scrtmgt" runat="server"></asp:ScriptManager>--%>
    <%-- <asp:UpdatePanel ID="updmain" runat="server">
        <ContentTemplate>--%>

    <table width="100%" cellpadding="2" cellspacing="2" style="margin: 0;">
        <!--Created by nandan rai(17/07/2015)-->

        <tr>
            <td class="auto-style1">
                <center>
                    <br />
                    <!--Created by nandan rai(29/01/2016) for PADR MASG-->
                    <asp:Label ID="LblPADRMSG" runat="server" Font-Bold="true" ForeColor="#ff5050"></asp:Label>
                    <br />
                    <asp:Label ID="lblcustomflag" runat="server" Font-Bold="true" ForeColor="#ff5050"></asp:Label>
                    
                   
                </center>
            </td>
        </tr>
        <!--end Created by nandan rai-->
        <tr runat="server" visible="false">
            <td style="width: 100%;">
                <fieldset runat="server" id="fldset_CHADetails" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Custom House Agent's Details</legend>
                    <cha:chadetails runat="server" ID="CHA" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager runat="server" ID="scr">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset2" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Consignment's Basic Details</legend>
                    <CD:ConsignmentDetails ID="ConD" runat="server" />
                    <asp:HiddenField ID="hdnConsignID" runat="server" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset4" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Consignment's Product(s) Details </legend>
                    <PRD:ConsignmentPRD runat="server" ID="prd" />
                </fieldset>
            </td>
        </tr>
       
        <tr id="TRBOE_Warning" runat="server" visible="false">
            <td style="width: 100%;" align="center">
                <asp:Label ID="warning" runat="server" Text="WARNING :" ForeColor="Red" Font-Bold="true"></asp:Label>
                <asp:HyperLink ID="HyperLink1" runat="server" ForeColor="Red" Font-Size="12px"
                    Text=" BILL OF ENTRY NUMBER ASSOCIATED WITH THIS CONSIGNMENT MATCHES WITH AN EXISTING CONSIGNMENT'S BOE NUMBER CLICK TO VIEW "
                    NavigateUrl="~/AO/DuplicateBOE.aspx" Target="_blank">  
                </asp:HyperLink>
            </td>
        </tr>

       
        <tr>
            <td style="width: 100%;" runat="server" visible="false">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Consignment's Document Details </legend>
                    <CDocs:ConsignmentDocs runat="server" ID="Cdocs" />
                </fieldset>
            </td>
        </tr>

        <tr runat="server" visible="false">
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset5" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">CHA's Representative For Sampling Details </legend>
                    <REP:CHAREP runat="server" ID="CHAREP" />
                </fieldset>
            </td>
        </tr>


        <tr>
            <%--Add nandan id date 16/01/2016 id name TdFRD--%>
            <td id="TdFRD" runat="server" visible="false" style="width: 100%;">
                <table width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                        <td align="left" width="25%" style="font-weight: bold; border-style: solid solid solid solid; border-width: 1px; border-color: #C0C0C0; padding-left: 5px;">Preferred Sampling Date
                        </td>
                        <td align="center" width="25%" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px;">
                            <asp:Label ID="lblpfDate" runat="server"></asp:Label>
                        </td>
                        <td align="left" width="25%" style="font-weight: bold; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px;">Preferred Sampling Time
                        </td>
                        <td align="center" width="25%" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px;">
                            <asp:Label ID="lblpfTime" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr runat="server" >
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset7" style="padding-top: 1px; padding-bottom: 1px; padding-left: 1px; padding-right: 1px;">
                    <legend style="margin: 0;">eChat Box Details</legend>
                    <%--<asp:UpdatePanel runat="server" ID="uppnl" UpdateMode="Always">
                        <ContentTemplate>--%>
                    <asp:GridView Width="100%" CssClass="mGrid1" PagerStyle-CssClass="pgr" ForeColor="Black"
                        Font-Bold="false" AllowPaging="True" PageSize="5" EmptyDataText="No Data..."
                        AutoGenerateColumns="False" runat="server" ID="grd_NewCon" OnRowDataBound="grd_NewCon_RowDataBound">
                        <PagerSettings FirstPageText="First" LastPageText="Last" Position="Bottom" />
                        <Columns>
                            <asp:TemplateField HeaderText="SR NO" HeaderStyle-ForeColor="White" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="HScode" HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderText="HSCode">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="Description" HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderText="Description">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Risk Food Item" HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblriskfood" runat="server" Text='<%#Eval("RiskFoodItem")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Temperature Controled" HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbltempcontrol" runat="server" Text='<%#Eval("TemperatureControled")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Biologocal Hazard" HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblbiologicalhzrd" runat="server" Text='<%#Eval("BiologicalHazard")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Comsumption Frequency" HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblconsumptionfrequnc" runat="server" Text='<%#Eval("ComsumptionFrequency")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Current Food/Importer/Port(India)" HeaderStyle-ForeColor="White"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblPortIndia" runat="server" Text='<%#Eval("SamePort_InIndia")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Current Food item (Other Imprter)" HeaderStyle-ForeColor="White"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblSameOtherimporter" runat="server" Text='<%#Eval("CurrentFoodItemsame/OtherImporter")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Current Importer for current food(Test Result)" HeaderStyle-ForeColor="White"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblsamerestresult" runat="server" Text='<%#Eval("Fail_Test_Currentimp_food")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Other importer for current food(source Country)" HeaderStyle-ForeColor="White"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblsamerestresult" runat="server" Text='<%#Eval("Fail_Test_Otherimp_food")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Prohibited Alert" HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblProhibited" runat="server" Text='<%#Eval("PhohibitedAlert")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="13px" ItemStyle-Width="13px" Visible="true"
                                HeaderText="Inspection Alert" HeaderStyle-ForeColor="White" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblInspection" runat="server" Text='<%#Eval("InspectionAlert")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    <asp:GridView runat="server" ID="grd_Scrutiny"  EmptyDataText="No Records Found." Width="100%" CssClass="mGrid1" AutoGenerateColumns="False"
                        OnPageIndexChanging="gvApplication_PageIndexChanging" AllowPaging="true" PagerStyle-CssClass="pgr" 
                        PagerSettings-Mode="Numeric" PageSize="10">
                         <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="2%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                           
                           <asp:TemplateField HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                HeaderText="Message Send By" SortExpression="AppWithDate">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_ComapnyName" runat="server" Text='<%# Bind("MessageSender") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>


                             <asp:TemplateField HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                HeaderText="Message Received By" SortExpression="AppWithDate">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_AOName" runat="server" Text='<%# Bind("MessageReceiver") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Message">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblRemark" Text='<%#Bind("Message")%>'></asp:Label>
                                     <asp:HiddenField ID="hdnCID" runat="server" Value='<%#Bind("ConsignmentId") %>' />
                                     <asp:HiddenField ID="hdnChatId" runat="server" Value='<%#Bind("ChatId") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Delivered Date Time">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblTO" Text='<%#Bind("CreatedOn")%>'></asp:Label>
                                    
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="Attached Documents">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" ID="lnkAttachmentDoc" Text="View" OnClick="lnkAttachmentDoc_Click" Font-Bold="true"></asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    </fieldset>
                </td>
            </tr>
    
        <tr>
            <td>
                <asp:GridView runat="server" ID="GVtestresult" CssClass="mGrid1" AutoGenerateColumns="False" EmptyDataText="No Application(s) Found...">
                    <Columns>
                        <asp:TemplateField HeaderText="Sr No">
                            <ItemTemplate>
                                <asp:Label ID="SRNO" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="4%" />
                            <ItemStyle HorizontalAlign="Center" Width="4%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ConsignmentID">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblconid" Text='<%#Bind("ConsignmentID")%>' Width="200px"
                                    MaxLength="2"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="7%" />
                            <ItemStyle HorizontalAlign="Center" Width="7%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="FIPS Recommendation *">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblRiskid" Text='<%#Bind("FR")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="105px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Test Result">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblTestresult" Text='<%#Bind("TestResult")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="105px" />
                        </asp:TemplateField>
                    </Columns>
                      <RowStyle CssClass="Row" />
                       <AlternatingRowStyle CssClass="AltRow" BackColor="LightGreen" />
                </asp:GridView>
            </td>
        </tr>
    
        <tr style="margin:10px; border-radius:110px;">
            <td>
                <span style="font-size:15px; font-weight:bold; text-decoration:underline;">eChat Box</span>
                <table width="70%" cellpadding="2" cellspacing="2" style="margin: 0;">
                        <tr style="width:50% !important">
                                <td style="font-size:14px; width:10%"><b>Send To</b>&nbsp;<font
                    size="1" color="red">*</font></td>
                                <td style="width:70%;">
                                   <asp:DropDownList ID="drpdwn_SendTo" Mode="ComboBox" EnableViewState="true"
                                    AutoPostBack="true" Width="100%" runat="server"
                                    Font-Bold="true" Font-Size="8pt">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="reqField10" runat="server" ControlToValidate="drpdwn_SendTo"
                                    ErrorMessage="Select send to." InitialValue="0" ValidationGroup="Common"
                                    Display="Dynamic" Width="99%" CssClass="Error"></asp:RequiredFieldValidator>
                                  
                                </td>
                            </tr>
                            <tr style="width:50% !important">
                                <td style="font-size:14px; width:10%"><b>Message</b>&nbsp;<font
                    size="1" color="red">*</font></td>
                                <td style="width:70%;">
                                    <asp:TextBox ID="txtRemarks" runat="server" Height="85px" Width="100%" TextMode="MultiLine" ></asp:TextBox>
                                  
                                </td>
                            </tr>
                            <tr style="width:50% !important">
                                <td style="width:10%; font-size:14px">
                                        <b>Upload Documents</b>
                                    </td>
                                    <td style="width:70%;font-size:14px">
                                       <input id="inpFile" title="File size should not Exceed than 3 MB" runat="server"
                                       type="file" size="45" onkeypress="return false;" onpaste="return false;" />&nbsp;
                                       <asp:Button CssClass="button" ID="btnAttach" runat="server" Text="Attach" Width="70px"
                                        OnClick="btnAttach1_Click" ToolTip=" File size should not Exceed than 3 MB" /><br />
                                       
                                                            <asp:RegularExpressionValidator Display="Dynamic" ID="revd0" runat="server" ControlToValidate="inpFile"
                                                                ErrorMessage="File type not supported, Only doc, docx, xls, xlsx, pdf and txt files can be uploaded."
                                                                ValidationExpression="[a-zA-Z\\].*(.doc|.DOC|.docx|.DOCX|.pdf|.PDF|.xls|.xlsx|.XLS|.XLSX|.txt|.TXT)$"
                                                                ValidationGroup="gp2" CssClass="Error"></asp:RegularExpressionValidator>
                                                            <asp:RequiredFieldValidator ID="rfvinpFileBOE" runat="server" ControlToValidate="inpFile"
                                                                CssClass="Error" Display="Dynamic" ErrorMessage="Please select file."
                                                                ValidationGroup="gp2"></asp:RequiredFieldValidator>
                                                            <asp:Label ID="lblErrBOEAttGA" runat="server" ForeColor="Red" CssClass="Error" Visible="false"></asp:Label>
                                                           
                                                            <div align="center" runat="server" id="ER1" visible="false" style="border: 1px solid #FF3399; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                                            <asp:Label ID="lblAppMsg" runat="server" Width="100%"></asp:Label>
                                            
                                                    </div>
                                        <span style="font-weight: bold; color: black; font-size: 10pt;">** More than one document can be attached in all supporting document.</span>
                                        </td>
                                        <asp:GridView ID="GV_Document" runat="server" Width="100%" CssClass="mGrid1" AutoGenerateColumns="False"
                                           OnRowDataBound="GV_Document_RowDataBound">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="View" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:HiddenField runat="server" ID="lblDocID" value='<%# Bind("DocID") %>'></asp:HiddenField>
                                                                   <asp:HiddenField runat="server" ID="hdnDocFile" value='<%# Bind("DocFile") %>'></asp:HiddenField>
                                                            <asp:HyperLink ID="hypDoc" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                                ForeColor="#3B5998" Font-Bold="True" Target="_blank">View Document</asp:HyperLink>&nbsp||&nbsp
                                                            <asp:LinkButton ID="lnk_removeFile" runat="server" Text="Remove File"
                                                                Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                                OnClick="lnk_removeFile_Click" OnClientClick="javascript:return GetAlert()"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>

                                        </tr>
                    
                            <tr>
                                <td align="center" colspan="2">
                                    <asp:label id="SendMessage" style="color: red; font-size:13px; font-weight:bold;" runat="server"></asp:label><br />
                                    <asp:button runat="server" ID="lnkSendMessage" Text="Send Message" CssClass="button" OnClick="lnkSendMessage_Click"></asp:button>
                                     <asp:button runat="server" ID="btnBackLogin" Text="Cancel" CssClass="button" OnClick="btnBackLogin_Click"></asp:button>
                                    <asp:HiddenField ID="hdnConsignmentId" runat="server" />
                                </td>

                            </tr>
                        </table>
            </td>
        </tr>
        <tr runat="server">
            <td>
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399; background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                        <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="SC" visible="false" style="border: 1px solid #006600; background-color: #66FF66; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #003300;">
                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
            </td>
        </tr>

    </table>
     <table width="100%">
        <tr>
            <td>
                <div>
                    <asp:Panel ID="PanelModal" Height="200px" Width="700px" runat="server" Style="cursor: move;
                        background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto;
                        text-align: center;">
                        <div id="lablingRag" style="background-color: #3B5998; color: White;">
                            <fieldset runat="server" id="Fieldset3" style="padding-top: 2px; padding-bottom: 2px;
                                padding-left: 2px; padding-right: 2px;">
        <legend style="margin: 0; color :White;">Upload Documents</legend>
    
                <table width="100%" cellpadding="0" cellspacing="0" class="imagetable" id="Table1"
                    runat="server">
                   <tr>
                         <td colspan="4" style="border-style: solid none none none; border-width: 1px; border-color: #838B8B">
                          <asp:HiddenField id="hdnpopup" runat ="server" ></asp:HiddenField>
                             <asp:GridView CssClass="mGrid2" runat="server" ID="grd_Products" Width="100%" AutoGenerateColumns="false" OnRowDataBound="grd_Products_RowDataBound" EmptyDataText="No Document Found.">
                                        <Columns>
                                            <asp:TemplateField HeaderText="View Attached Document(s)">
                                                <ItemTemplate>

                                                      <asp:HiddenField ID="hdnCID" runat="server" Value='<%#Bind("ConsignmentId") %>' />
                                                   <asp:HiddenField ID="hdnDoc" runat="server" Value='<%#Bind("DocFile")%>' />
                                                   <asp:HyperLink ID="lnkDoc" runat="server" Text="View Document" Font-Size="X-Small"
                                                    Font-Names="tahoma" ForeColor="#3B5998" Target="_blank" Font-Bold="True"></asp:HyperLink>
                                               </ItemTemplate> 
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                        </td>
                    </tr>
                    </table>
                                <asp:Button runat="server" ID="btn_FinalCancel" Text="Cancel" CssClass="button"
                                OnClick="btn_FinalCancel_Click" Width="80px" />
                       
    </fieldset>
                        </div>
                    </asp:Panel>
                    <cc1:ModalPopupExtender ID="MPE1" runat="server" TargetControlID="hdnpopup" PopupControlID="PanelModal"
                        DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize" BackgroundCssClass="modalBackground"
                        Drag="false">
                    </cc1:ModalPopupExtender>
                </div>
            </td>
        </tr>
    </table>
   
</asp:Content>
