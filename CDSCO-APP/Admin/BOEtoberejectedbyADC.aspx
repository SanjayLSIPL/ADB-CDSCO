<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="BOEtoberejectedbyADC.aspx.cs" Inherits="BOEtoberejectedbyADC" Title="Summary of Sample(s) Tested" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <style type="text/css">
        .TextWatermarkCss {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.7.2/jquery.min.js"></script>
    <script type="text/javascript" src="https://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.9/jquery-ui.js"></script>
    <table align="center" width="100%" style="border: 0px solid #808080">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">BOE to be rejected by ADC:</legend>
                    <%--<asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>--%>
                    <div style="width: 100%;">
                        <asp:Panel runat="server" ID="panel1">
                            <div style="font-weight: bold;">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td style="color: #E5E5E5; background-color: #3B5998;" align="left">Click Here For Search Options
                                            <asp:Label ID="Label1" runat="server"></asp:Label>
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
                                                    <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px; font-family: Tahoma; font-size: small; font-weight: bold;">Sample ID
                                                    </td>
                                                    <td style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtSrchSampleID" CssClass="textEntry" runat="server" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender1"
                                                            runat="server" TargetControlID="txtSrchSampleID" WatermarkText="6090220134DVXXX">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold; text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma; font-size: small;">Result
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtResult" runat="server" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender2"
                                                            runat="server" TargetControlID="txtResult" WatermarkText="Pass Or Fail">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="text-align: left; padding-left: 5px; border-style: none solid solid solid; border-width: 1px; color: #000000; border-color: #C0C0C0; font-family: Tahoma; font-size: small;">Result Declared From Date
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtResultDeclaredfrmDate" runat="server" Font-Names="Tahoma" Width="170px"
                                                            onkeypress="return false;" onPaste="return false"></asp:TextBox>
                                                        <cc1:CalendarExtender ID="CalFromDate" runat="server" TargetControlID="txtResultDeclaredfrmDate"
                                                            PopupButtonID="txtResultDeclaredfrmDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender3"
                                                            runat="server" TargetControlID="txtResultDeclaredfrmDate" WatermarkText="DD/MM/YYYY">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px; color: #000000; border-color: #C0C0C0; padding-left: 5px; font-family: Tahoma; font-size: small;">Result Declared To Date
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtResultDeclaredToDate" runat="server" Font-Names="Tahoma" Width="170px"
                                                            onkeypress="return false;" onPaste="return false"></asp:TextBox>
                                                        <%--<asp:Image ID="img_CalTo" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Please Enter To Date." />--%>
                                                        <cc1:CalendarExtender ID="CalToDate" runat="server" TargetControlID="txtResultDeclaredToDate"
                                                            PopupButtonID="txtResultDeclaredToDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender4"
                                                            runat="server" TargetControlID="txtResultDeclaredToDate" WatermarkText="DD/MM/YYYY">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <%--   --%>

                                                <tr>
                                                    <td style="text-align: left; padding-left: 5px; border-style: none solid solid solid; border-width: 1px; color: #000000; border-color: #C0C0C0; font-family: Tahoma; font-size: small;">Port Name
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <%--<asp:TextBox ID="txtPortName" runat="server" Font-Names="Tahoma" Width="170px"></asp:TextBox>--%>
                                                        <asp:DropDownList ID="drpPortName" runat="server" Width="170px"></asp:DropDownList>

                                                        <td style="text-align: left; border-style: none solid solid none; border-width: 1px; color: #000000; border-color: #C0C0C0; padding-left: 5px; font-family: Tahoma; font-size: small;">Lab Code No.
                                                        </td>
                                                        <td style="text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                            <asp:TextBox ID="txtLabCodeNo" runat="server" Font-Names="Tahoma" Width="170px"></asp:TextBox>
                                                            <%--<asp:Image ID="img_CalTo" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Please Enter To Date." />--%>
                                                            <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender6"
                                                                runat="server" TargetControlID="txtLabCodeNo" WatermarkText="Lab Code No.">
                                                            </cc1:TextBoxWatermarkExtender>
                                                        </td>
                                                </tr>
                                                <%--  --%>

                                                <tr>
                                                    <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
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
                            AutoCollapse="False" AutoExpand="False" TextLabelID="Label1" CollapsedText="(Show Details...)"
                            ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                            CollapsedImage="~/Images/Expndmage2.png">
                        </cc1:CollapsiblePanelExtender>
                    </div>
                    <asp:GridView ID="grd_Summary" Width="100%" CssClass="mGrid1" PageSize="20" runat="server"
                        AllowPaging="true" AutoGenerateColumns="false" PagerStyle-CssClass="pgr"
                        OnPageIndexChanging="grd_Summary_PageIndexChanging">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" Height="25px" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" Height="25px" />
                            </asp:TemplateField>

                            <asp:BoundField DataField="SID" HeaderText="Sample ID" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                            <asp:BoundField DataField="BillofEntry" HeaderText="Bill of Entry" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="7%" ItemStyle-Width="7%" />
                            <asp:BoundField DataField="BillofEntryDate" HeaderText="Bill of Entry Date" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                            <asp:BoundField DataField="IMP" HeaderText="Importer" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                            <asp:BoundField DataField="PortName" HeaderText="Port Name" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />

                            <asp:BoundField DataField="LabCodeNo" HeaderText="Lab Code No" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                            <asp:BoundField DataField="SRDT" HeaderText="Received On" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                            <%--     <asp:BoundField DataField="ANSDT" HeaderText="Analysis Started On" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                            <asp:BoundField DataField="ANEDT" HeaderText="Analysis Ended On" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />

                            <asp:BoundField DataField="RDCDT" HeaderText="Result Declared On" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="12%" ItemStyle-Width="12%" />--%>
                            <asp:TemplateField HeaderText="Result">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Result" runat="server" Text='<%# Bind("RESULT") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                <ItemStyle HorizontalAlign="Center" Width="8%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("C_ID")%>' />
                                    <asp:LinkButton ID="lnkViewDetails" runat="server" Text=" View Details" OnClick="lnkViewDetails_Click"
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Width="100px" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                    </asp:GridView>

                </fieldset>
            </td>
        </tr>
    </table>

    <table width="100%">
        <tr>
            <td>
                <div>
                    <asp:UpdatePanel ID="updtPnlModal" runat="server">
                        <ContentTemplate>
                            <asp:Panel ID="PanelModal" Height="500px" Width="90%" runat="server" Style="cursor: move; background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto; text-align: center;">
                                <div style="text-align: right; width: 90%;">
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
                                            <asp:GridView ID="gvProducts" CssClass="mGrid2" runat="server" AutoGenerateColumns="false">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Sample ID" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                                        HeaderStyle-Font-Underline="true" SortExpression="AppWithDt">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblSampleID" Text='<%#Bind("SampleID")%>'></asp:Label>

                                                            <asp:HyperLink ID="HyTO" runat="server" Font-Size="X-Small" Font-Underline="false" Font-Names="tahoma" Style="cursor: pointer;" ForeColor="Red" title='<%# Eval("SampleID") %>' Font-Bold="True" OnClick="showDetailLog(this);"></asp:HyperLink>
                                                            <asp:HyperLink ID="HyAO" runat="server" Font-Size="X-Small" Font-Underline="false" Font-Names="tahoma" Style="cursor: pointer;" ForeColor="Red" title='<%# Eval("SampleID") %>' Font-Bold="True" OnClick="showDetailLog(this);">[Recalled by AO]</asp:HyperLink>
                                                            <asp:HiddenField ID="hdnRejFlag" runat="server" Value='<%#Bind("REJFLAG")%>' />
                                                            <asp:HiddenField ID="hdnRecallFlag" runat="server" Value='<%#Bind("RECALLFLAG")%>' />
                                                            <asp:HiddenField ID="hdnNoSample" runat="server" Value='<%#Bind("NoofSample")%>' />
                                                            <asp:HiddenField ID="hdnTestRSLT" runat="server" Value='<%#Bind("TestResult")%>' />

                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Inspected By" DataField="INSPNAME" ItemStyle-Width="10%" HeaderStyle-Width="10%" />
                                                    <asp:BoundField HeaderText="IMPORTER" DataField="IMP" ItemStyle-Width="17%" />
                                                    <asp:BoundField HeaderText="BOE" DataField="BOE" ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center" />
                                                    <asp:BoundField HeaderText="BOE Date" DataField="BOEDate" ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center" />
                                                    <asp:BoundField HeaderText="HS CODE" DataField="HS" ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center" />
                                                    <asp:BoundField HeaderText="Product(s) as per Packing List" DataField="ITMDES" ItemStyle-Width="20%" />
                                                    <asp:BoundField HeaderText="LABORATORY" DataField="LabName" ItemStyle-Width="10%" />
                                                  <%--  <asp:TemplateField HeaderText="ACTION" ItemStyle-HorizontalAlign="Left">
                                                        <ItemTemplate>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle Width="35%" />
                                                    </asp:TemplateField>--%>
                                                    <asp:TemplateField HeaderText="Select">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkBxSelect" runat="server" />
                                                            <asp:HiddenField ID="hdnAppID" runat="server" Visible="false" Value='<%#Bind("App_ID")%>' />
                                                            <asp:HiddenField ID="hdnBOE" runat="server" Visible="false" Value='<%#Bind("BOE")%>' />
                                                            <asp:HiddenField ID="hdnBillofEntryDate" runat="server" Visible="false" Value='<%#Bind("BillofEntryDate")%>' />
                                                            <asp:HiddenField ID="hdnItem" runat="server" Visible="false" Value='<%#Bind("Item")%>' />
                                                            <asp:HiddenField ID="hdnSr_Num" runat="server" Visible="false" Value='<%#Bind("Sr_Num")%>' />
                                                            <%--<asp:HiddenField ID="hdnSam" runat="server" Visible="false" Value='<%#Bind("Sampling")%>' />--%>
                                                            <asp:HiddenField ID="hdnHS" runat="server" Visible="false" Value='<%#Bind("HS")%>' />
                                                            <asp:HiddenField ID="hdnCFS" runat="server" Visible="false" Value='<%#Bind("CFS")%>' />
                                                            <asp:HiddenField ID="hdnCHA" runat="server" Visible="false" Value='<%#Bind("Createdby")%>' />
                                                            <asp:HiddenField ID="hdnINSP" runat="server" Visible="false" Value='<%#Bind("INSPOFFICERID")%>' />
                                                            <asp:HiddenField ID="hdnINVOICE_SR_NO" runat="server" Visible="false" Value='<%#Bind("INVOICE_SR_NO")%>' />
                                                            <asp:HiddenField ID="hdnITMDES" runat="server" Visible="false" Value='<%#Bind("ITMDES")%>' />
                                                            <asp:HiddenField ID="hdnRptDt" runat="server" Visible="false" Value='<%#Bind("RptDt")%>' />
                                                            <asp:HiddenField ID="hdnIECODE" runat="server" Visible="false" Value='<%#Bind("IECODE")%>' />
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="15%" BorderColor="White" />
                                                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                        <HeaderTemplate>
                                                            Select-All(Max 50)<br />
                                                            <asp:CheckBox ID="chkBxHeader" AutoPostBack="true" OnCheckedChanged="chkAll_CheckedChanged" runat="server" />
                                                            <%-- Select All--%>
                                                        </HeaderTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>&nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td style="width: 100%; color: white;">
                                            <fieldset>
                                                <legend style="float: left;">Generate NOC</legend>
                                                <asp:RadioButtonList ID="Rdlist" runat="server" RepeatDirection="Horizontal" Width="900px">
                                                    <asp:ListItem Value="NOC" Text="NOC" Selected="True"></asp:ListItem>
                                                    <asp:ListItem Value="NOC(Prov)" Text="NOC(Prov)"></asp:ListItem>
                                                    <asp:ListItem Value="Reject" Text="Reject"></asp:ListItem>
                                                    <asp:ListItem Value="OutofScope" Text="Out of Scope"></asp:ListItem>

                                                </asp:RadioButtonList>
                                            </fieldset>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 50%; color: white;">
                                            <fieldset>
                                                <legend style="float: left;">Remarks    &nbsp; &nbsp;<font size="4" color="red">*</font></legend>

                                                <asp:TextBox CssClass="textEntry" runat="server" ID="txt_RemarksOfficer" Width="50%" Height="30px"
                                                    TextMode="MultiLine"></asp:TextBox>

                                            </fieldset>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>&nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Button runat="server" CssClass="button" Width="150px" ID="btn_Submit" Text="Submit" OnClick="btn_Submit_Click" />
                                            &nbsp; &nbsp;
     <asp:Button ID="btnCancel1" CssClass="button" Width="80px" runat="server" OnClick="btnCancel1_Click"
         Text="Cancel" />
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
</asp:Content>
