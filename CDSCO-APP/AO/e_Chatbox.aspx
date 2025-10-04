<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="e_Chatbox.aspx.cs" Inherits="AO_e_Chatbox" Title="CDSCO IMPORT CLEARANCE SYSTEM" %>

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




    <script type="text/javascript" language="javascript">

        $(function () {
            blinkeffect('#ctl00_ContentMainINSIDE_warning');
        })
        function blinkeffect(selector) {
            $(selector).fadeOut('fast', function () {
                $(this).fadeIn('fast', function () {
                    blinkeffect(this);
                });
            });
        }

        function checkSample(txtbox) {
            if (txtbox.value == "0") {
                alert('Number of Samples Can not be 0');
                txtbox.value = "1";
            }
        }

        var timer;
        function blinklink() {

            if (!document.getElementById('ctl00_ContentMainINSIDE_HyperLink1').style.color) {
                document.getElementById('ctl00_ContentMainINSIDE_HyperLink1').style.color = "red";
            }
            if (document.getElementById('ctl00_ContentMainINSIDE_HyperLink1').style.color == "red") {
                document.getElementById('ctl00_ContentMainINSIDE_HyperLink1').style.color = "black";
            }
            else {
                document.getElementById('ctl00_ContentMainINSIDE_HyperLink1').style.color = "red";
            }
            timer = setTimeout("blinklink()", 100);
        }

        function stoptimer() {
            clearTimeout(timer);
        }


        function AlertClearification(thisValue) {
            if (thisValue.value == "3") {
                if (confirm('If one product send to clarification, Whole application will send for clarification automatically.Do you want to process?') == true) {
                    setTimeout('__doPostBack(\'drp_ScrStatus\',\'\')', 0)
                }
                else {

                    thisValue.value = "0";
                    return false;
                }
            }
            else {
                setTimeout('__doPostBack(\'drp_ScrStatus\',\'\')', 0)
            }
        }

        var TotalChkBx;
        var Counter;

        window.onload = function () {
            //Get total no. of CheckBoxes in side the GridView.
            TotalChkBx = parseInt('<%= this.grd_Scrutiny.Rows.Count %>');

            //Get total no. of checked CheckBoxes in side the GridView.
            Counter = 0;
        }

        function HeaderClick(CheckBox) {

            //Get target base & child control.
            var TargetBaseControl = document.getElementById('<%= this.grd_Scrutiny.ClientID %>');
                var TargetChildControl = "chkBxSelect";

                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControl.getElementsByTagName("input");
                var textArea = TargetBaseControl.getElementsByTagName("textarea");
                var drpDisc = TargetBaseControl.getElementsByTagName("select");
                var Table = TargetBaseControl.getElementsByTagName("table");
                //Checked/Unchecked all the checkBoxes in side the GridView.
                var gridrow = 0;
                var gridrow1 = 1;
                var NoofSample1 = 9;
                var txtAra = 0;
                for (var n = 0; n < Inputs.length; ++n) {
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf(TargetChildControl, 0) >= 0) {
                        Inputs[n].checked = CheckBox.checked;

                        if (Inputs[n].checked == true) {

                            drpDisc[gridrow][1].selected = true
                            gridrow += 2;
                            //drpDisc[gridrow][1].selected = true

                            if (n != 0 && Inputs(n + 1).type == "radio") {
                                Inputs[n + 1].checked = true;
                                Inputs[n + 1].disabled = false;
                                Inputs[n + 2].disabled = false;
                                //Table[0].disabled = false;
                            }

                            drpDisc[gridrow1][0].selected = true
                            drpDisc[gridrow1].disabled = false;
                            gridrow1 += 2;


                            Inputs[NoofSample1].disabled = false;

                            Inputs[NoofSample1].value = "1";
                            NoofSample1 += 9;

                            textArea[txtAra].disabled = false;
                            txtAra += 1;


                        }
                        else {

                            drpDisc[gridrow][0].selected = true;
                            gridrow += 2;


                            if (n != 0 && Inputs(n + 1).type == "radio") {

                                Inputs[n + 2].checked = true;
                                Inputs[n + 1].disabled = true;
                                Inputs[n + 2].disabled = true;

                            }

                            drpDisc[gridrow1][0].selected = true;
                            drpDisc[gridrow1].disabled = true;
                            gridrow1 += 2;


                            //Inputs[NoofSample1].disabled = true;

                            Inputs[NoofSample1].value = "";
                            NoofSample1 += 9;


                            textArea[txtAra].disabled = true;
                            textArea[txtAra].value = "";
                            txtAra += 1;

                        }
                    }

                }

                Counter = CheckBox.checked ? TotalChkBx : 0;
            }
            function SelectheaderCheckboxes(headerchk) {
                debugger
                var GridVwHeaderChckbox = document.getElementById("<%=grd_Scrutiny.ClientID %>");
                if (headerchk.checked) {
                   <%-- document.getElementById("<%=hdnChkSelectAll.ClientID %>").value = '1';--%>
                    for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {
                        GridVwHeaderChckbox.rows[i].cells[1].getElementsByTagName("INPUT")[0].checked = headerchk.checked;
                        //GridVwHeaderChckbox.rows[i].cells[1].getElementsByTagName("INPUT")[0].disabled = true;
                        GridVwHeaderChckbox.rows[i].cells[4].getElementsByTagName("Select")[0][1].selected = true;
                        GridVwHeaderChckbox.rows[i].cells[5].getElementsByTagName("INPUT")[0].checked = true;
                        //GridVwHeaderChckbox.rows[i].cells[5].getElementsByTagName("INPUT")[1].checked = false;

                        //GridVwHeaderChckbox.rows[i].cells[5].getElementsByTagName("INPUT")[0].disabled = false;
                        //GridVwHeaderChckbox.rows[i].cells[5].getElementsByTagName("INPUT")[1].disabled = false;
                        GridVwHeaderChckbox.rows[i].cells[6].getElementsByTagName("Select")[0].disabled = false;
                        GridVwHeaderChckbox.rows[i].cells[7].getElementsByTagName("INPUT")[0].value = '1';
                        GridVwHeaderChckbox.rows[i].cells[7].getElementsByTagName("INPUT")[0].disabled = false;
                        GridVwHeaderChckbox.rows[i].cells[8].getElementsByTagName("textarea")[0].disabled = false;
                        //***********Added By jitendra as on 16.02.2016***************************************************//
                        // if (GridVwHeaderChckbox.rows[i].cells[9].getElementsByTagName("INPUT")[0].value == "N") {
                        //  GridVwHeaderChckbox.rows[i].cells[7].getElementsByTagName("INPUT")[0].value = '0';
                        // GridVwHeaderChckbox.rows[i].cells[5].getElementsByTagName("INPUT")[1].checked = true;
                        // GridVwHeaderChckbox.rows[i].cells[7].getElementsByTagName("INPUT")[0].disabled = true;
                        //GridVwHeaderChckbox.rows[i].cells[5].getElementsByTagName("INPUT")[1].disabled = true;
                        // }
                        //**************************End*********************************************************************//

                    }
                }
                else {
                   <%-- document.getElementById("<%=hdnChkSelectAll.ClientID %>").value = '0';--%>
                    for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {
                        GridVwHeaderChckbox.rows[i].cells[1].getElementsByTagName("INPUT")[0].checked = headerchk.checked;
                        // GridVwHeaderChckbox.rows[i].cells[1].getElementsByTagName("INPUT")[0].disabled = true;
                        GridVwHeaderChckbox.rows[i].cells[4].getElementsByTagName("Select")[0][0].selected = true;
                        GridVwHeaderChckbox.rows[i].cells[5].getElementsByTagName("INPUT")[0].checked = false;
                        //GridVwHeaderChckbox.rows[i].cells[5].getElementsByTagName("INPUT")[1].checked = true;

                        //GridVwHeaderChckbox.rows[i].cells[5].getElementsByTagName("INPUT")[0].disabled = false;
                        //GridVwHeaderChckbox.rows[i].cells[5].getElementsByTagName("INPUT")[1].disabled = false;

                        GridVwHeaderChckbox.rows[i].cells[6].getElementsByTagName("Select")[0].disabled = true;
                        GridVwHeaderChckbox.rows[i].cells[7].getElementsByTagName("INPUT")[0].value = '';
                        //GridVwHeaderChckbox.rows[i].cells[7].getElementsByTagName("INPUT")[0].disabled = true;
                        GridVwHeaderChckbox.rows[i].cells[8].getElementsByTagName("textarea")[0].disabled = true;
                    }
                }
            }
            function ChildClick(CheckBox, HCheckBox, textArea, drpDisc) {
                debugger
                //get target control.
                var HeaderCheckBox = document.getElementById(HCheckBox);
                //Modifiy Counter;
                if (CheckBox.checked && Counter < TotalChkBx) {
                    Counter++;
                    textArea.disabled = true;
                    //drpDisc.disabled = true;
                    textArea.value = "";
                    textArea.style.backgroundColor = "#FFFFFF";
                    //CheckElement(drpDisc);
                }
                else if (Counter > 0) {
                    Counter--;
                    textArea.disabled = false;
                    //UnCheckElement(drpDisc);
                }
                //Change state of the header CheckBox.
                if (Counter < TotalChkBx)
                    HeaderCheckBox.checked = false;
                else if (Counter == TotalChkBx)
                    HeaderCheckBox.checked = true;
            }

            function DisableRadioList() {
                var TargetBaseControl = document.getElementById('<%= this.grd_Scrutiny.ClientID %>');
            var Table = TargetBaseControl.getElementsByTagName("table");
            for (var n = 0; n < Table.length; ++n) {
                //Table[n].disabled = true;
            }
        }

        //function ChildCheckandUncheck(chkBxSelect, drp_ScrStatus, rbtn_SampleReq, drp_SampleType, txt_NoOfSamples, txt_Clarification, hdnFIPS_Reco) {
        function ChildCheckandUncheck(chkBxSelect, drp_ScrStatus, rbtn_SampleReq, drp_SampleType, txt_NoOfSamples, txt_Clarification) {
            debugger
            //var chkBxSelect1 = document.getElementById(chkBxSelect);
            var radio = rbtn_SampleReq.getElementsByTagName("input");
            if (chkBxSelect.checked == false) {

                drp_ScrStatus.options[0].selected = true;
                //drp_ScrStatus.disabled = true;

                // rbtn_SampleReq.checked = false;
                //rbtn_SampleReq.cells[0].firstChild.checked = false;

                radio[0].checked = false;
                radio[1].checked = true;
                //for (var i = 0; i < radio.length; i++) {
                //    if (radio[i].checked) {
                //        radio[i].checked=false;

                //    }
                //    else
                //        radio[i].checked = true;
                //}
                //rbtn_SampleReq.options[2].checked = true;
                rbtn_SampleReq.disabled = true;

                drp_SampleType.options[0].selected = true;
                drp_SampleType.disabled = true;

                txt_NoOfSamples.value = "";
                txt_NoOfSamples.disabled = true;

                txt_Clarification.value = "";
                txt_Clarification.disabled = true;

            }
            else if (chkBxSelect.checked) {


                drp_ScrStatus.options[1].selected = true;
                //drp_ScrStatus.disabled = false;

                //rbtn_SampleReq.firstChild.checked = true;
                // var radio = rbtn_SampleReq.getElementsByTagName("input");

                radio[0].checked = true;
                radio[1].checked = false;
                rbtn_SampleReq.disabled = false;

                drp_SampleType.options[0].selected = true;
                drp_SampleType.disabled = false;

                txt_NoOfSamples.value = "1";
                txt_NoOfSamples.disabled = false;

                txt_Clarification.value = "";
                txt_Clarification.disabled = false;
                //***********Added By jitendra as on 16.02.2016**************//

                //if (hdnFIPS_Reco.value == "N")
                // {
                //     txt_NoOfSamples.value = "0";
                //     radio[0].checked = false;
                //     radio[1].checked = true;
                //     txt_NoOfSamples.disabled = true;

                // }
                //***********************End**********************************//

            }
        }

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
    
    <table width="100%" cellpadding="2" cellspacing="2" style="margin: 0;">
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
        <tr runat="server" style="border-radius:initial;" >
            <td>
                <fieldset runat="server" id="Fieldset7" style="padding-top: 1px; padding-bottom: 1px; padding-left: 1px; padding-right: 1px;">
                    <legend style="margin: 0;">eChat Box Details</legend>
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
                        <RowStyle CssClass="Row" />
                       <AlternatingRowStyle CssClass="AltRow" BackColor="LightGreen" />
                    </asp:GridView>
                </fieldset>
            </td>
        </tr>
        <tr style="margin:10px; border-radius:110px;">
            <td>
                <span style="font-size:15px; font-weight:bold; text-decoration:underline;">eChat Box</span>
                <table width="70%" cellpadding="2" cellspacing="2" style="margin: 0; padding:15px;">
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
                                <td style="font-size:14px; width:10%"><b>Message</b><font
                    size="1" color="red">*</font></td>
                                <td style="width:70%;">
                                    <asp:TextBox ID="txtRemarks" runat="server" Height="85px" Width="100%" TextMode="MultiLine" ></asp:TextBox>
                                  
                                </td>
                            </tr>
                            <tr style="width:50% !important">
                                <td style="width:10%;font-size:14px;">
                                        <b>Upload Documents</b>
                                    </td>
                                    <td style="width:70%;">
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
                            <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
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
