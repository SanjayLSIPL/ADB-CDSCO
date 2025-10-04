<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="INSPHome.aspx.cs" Inherits="INS_INSPHome" MaintainScrollPositionOnPostback="true"
    Title="CDSCO IMPORT CLEARANCE SYSTEM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script language="JavaScript" type="text/javascript">

        function SearchValidate() {
            var txtSearch = document.getElementById('ctl00_ContentMainINSIDE_txt_Search');
            if (txtSearch.value == "") {

                alert("Please enter relevant field for the search.");
                return false;
            }
            else {
                return true;
            }
        }

    </script>
    <table align="left" cellpadding="0" cellspacing="0" width="100%" style="margin-top: 25px">

        <tr>
            <td style="width: 50%" align="left">&nbsp;&nbsp; &nbsp;<asp:HyperLink ID="HylChangePass" Text="Change Password" Font-Names="tahoma"
                ForeColor="#3B5998" Font-Size="Small" Font-Underline="true" ToolTip="Click here to change the password." Font-Bold="true"
                NavigateUrl="~/INS/ChangePassword.aspx" runat="server"></asp:HyperLink>
            </td>
            <td align="right" style="border: 1px solid #C0C0C0; width: 50%">
                <table>
                    <tr>
                        <td style="font-family: 'Trebuchet MS'; font-size: small; font-weight: bold">Search By :&nbsp;
                        </td>
                        <td style="vertical-align: middle;">
                            <asp:DropDownList BackColor="#EBEBEB" runat="server" ID="drp_Search" Font-Bold="True"
                                Font-Names="Trebuchet MS" Font-Size="Smaller">
                                <asp:ListItem Text="Bill Of Entry" Value="BOE"></asp:ListItem>
                                <asp:ListItem Selected="True" Text="Consignment ID" Value="CID"></asp:ListItem>
                                  <asp:ListItem Text="Custom House Agent" Value="CHA"></asp:ListItem>
                                 <asp:ListItem Text="Importer IE Code" Value="IEC"></asp:ListItem>
                                <asp:ListItem Text="Importer Name" Value="IMP"></asp:ListItem>
                                 <asp:ListItem Text="NOC Number" Value="NOC"></asp:ListItem>
                                <asp:ListItem Text="Product Name" Value="PRD"></asp:ListItem>
                                <asp:ListItem Text="Product HS Code" Value="HSC"></asp:ListItem>
                                 <asp:ListItem Text="Sample ID" Value="SMP"></asp:ListItem>
                                <asp:ListItem Text="Source Country" Value="SRC"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:TextBox runat="server" ID="txt_Search" CssClass="textEntry1"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Button runat="server" ID="btn_Search" Width="60px" Text="Find" CssClass="button"
                                OnClick="btn_Search_Click" OnClientClick="return SearchValidate();" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
          <%--Added by nandan Rai for refresh page--%>
       
                    <tr>
                        <td style="color: #C52727;  border: 1px solid #C0C0C0; padding-left: 2px; 
                                                                font-family: Tahoma; font-size: smaller; font-weight: bold;" class="auto-style1" colspan="2">
                         &nbsp;&nbsp;&nbsp;   Note: If you are not able to see the desired data, please click on&nbsp;<asp:LinkButton ID="LnkRefresh" runat="server" Text="Refresh Page" OnClick="LnkRefresh_Click" Font-Names="tahoma"
                                ForeColor="#3B5998" Font-Size="Small" Font-Underline="true" ToolTip="Refresh Page" Font-Bold="true"></asp:LinkButton></td>
                      
                    </tr>
                
        <%--End nandan rai--%>
        <tr>
            <td style="vertical-align: top; background-color: #ffffff;" colspan="2">
                <fieldset style="margin: 0; background-color: #ffffff;" runat="server" id="fld" class="login">
                    <legend>CURRENT STATISTICS</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr>
                            <td style="font-family: Tahoma; text-align: left; border: 1px solid #C0C0C0; background-color: #ffffff;">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 50%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC; background-color: #ffffff;">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;New
                                                Inspection Assignments: </span>
                                        </td>
                                        <td align="center" style="width: 50%;border-bottom-style: solid; border-width: 1px; border-color: #CCCCCC; background-color: #ffffff;">
                                            <asp:LinkButton runat="server" ID="lnk_New" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="True"
                                                OnClick="lnk_New_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr id="Tr1" runat="server" visible="false">
                                        <td align="left" style="border-bottom-style: solid; width: 50%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Pending
                                                For Sampling: </span>
                                        </td>
                                        <td align="center" style="border-style: solid solid solid solid; width: 50%; border-width: 1px; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_Pending" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="True"
                                                OnClick="lnk_Pending_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                     <tr id="Tr2" runat="server" visible="false">
                                        <td align="left" style="border-bottom-style: solid; width: 50%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Rejected Sample Pending
                                                For Sampling: </span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 50%; border-top-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnkRejsam" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="True"
                                                OnClick="lnkRejsam_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                      <tr id="Tr3" runat="server" visible="false">
                                        <td align="left" style="border-bottom-style: solid; width: 50%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Rejected Sample Pending
                                                For Clarification: </span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 50%; border-top-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnkRejclr" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="True"
                                                OnClick="lnkRejclr_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr id="Tr4" runat="server" visible="false">
                                        <td align="left" style="border-bottom-style: solid; width: 50%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Samples
                                               to be forwarded to LAB: </span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 50%; border-width: 1px; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_forwordtoLab" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="True"
                                                OnClick="lnk_forwordtoLab_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr id="Tr5" runat="server" visible="false">
                                        <td align="left" style="width: 50%; border-right-style: solid; border-width: 1px; border-bottom-style: solid; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Discrepancy
                                                Verification Appointments: </span>
                                        </td>
                                        <td align="center" style="width: 50%; border-width: 1px; border-bottom-style: solid; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_Descrpncy" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Text="00" Font-Underline="True"
                                                OnClick="lnk_Descrpncy_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                   
                                      <tr id="Tr6" runat="server" >
                                        <td align="left" style="border-top-style: solid;border-bottom-style: solid; width: 50%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Application(s)
                                                for Scrutiny: </span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 50%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnkScrutiny" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="True"
                                                OnClick="lnkScrutiny_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    
                                         <tr id="Tr7" runat="server" visible="false">
                                        <td align="left" style="border-bottom-style: solid; width: 50%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Sample(s) Pending For NOC Approval From AO: </span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 50%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnkNOCApproval" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="True" OnClick="lnkNOCApproval_Click"
                                                ></asp:LinkButton>
                                        </td>
                                    </tr>
                                             <tr id="Tr8" runat="server" visible="false">
                                        <td align="left" style="border-bottom-style: solid; width: 50%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Sample(s) Pending For Issuance of NOC: </span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 50%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnkPendingNOC" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="True" OnClick="lnkPendingNOC_Click"
                                                ></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr id="Tr9" runat="server">
                                        <td align="left" style="border-bottom-style: solid; width: 50%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Application(s)
                                              Assigned for Scrutiny [Log Details] : </span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 50%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnkLog" ToolTip="Click To View" Font-Bold="True" Text="Click To View"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="medium" Font-Underline="True"
                                                OnClick="lnkLog_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 50%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Inspected
                                                Application(s) :</span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 50%; border-width: 1px;border-top-style: solid; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_SampleNotDone" ToolTip="Click To View" Font-Bold="True" Text="Click To View"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="medium" Font-Underline="True"
                                                OnClick="lnk_Inspected_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr id="Tr10" runat="server" visible="false">
                                        <td align="left" style="border-bottom-style: solid; width: 50%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Samples
                                                forwarded to LAB : </span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 50%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_FrwredLaB" ToolTip="Click To View" Font-Bold="True" Text="Click To View"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="medium" Font-Underline="True"
                                                OnClick="lnk_FrwredLaB_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr style="font-family: Tahoma; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px">
                            <td colspan="2" style="width: 100%">
                                <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px; background-color: #ffffff;">
                                    <legend style="margin: 0;">List of Application(s) - Forwarded By Authorized Officer</legend>
                                    <asp:GridView ID="grd_AppAcknoledgedByAO" runat="server" AutoGenerateColumns="false"
                                        AllowPaging="True" EmptyDataText="No application(s) forwarded by authorized officer at this time..!"
                                        CssClass="mGrid1" Width="100%" OnPageIndexChanging="grd_AppAcknoledgedByAO_PageIndexChanging"
                                        EmptyDataRowStyle-HorizontalAlign="Center" OnRowDataBound="grd_AppAcknoledgedByAO_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr No">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="ConsignmentID">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblConsignID" runat="server" Text='<%#Bind("C_ID") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Appointment Date" DataField="appntDt" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-Width="10%" />
                                            <asp:BoundField HeaderText="Appointment Time" DataField="appntTime" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-Width="10%" />
                                            <asp:TemplateField HeaderText="CFS Location">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCFSLoc" runat="server" Text='<%#Bind("CFSLocation") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Product and Sample Details">
                                                <ItemTemplate>
                                                    <asp:GridView ID="gridSampDtls" Width="100%" runat="server" AutoGenerateColumns="false"
                                                        EmptyDataRowStyle-HorizontalAlign="Center" CssClass="mGrid1">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Sr No">
                                                                <ItemTemplate>
                                                                    <asp:Label runat="server" ID="lblsrNo" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                                </ItemTemplate>
                                                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                                                <ItemStyle HorizontalAlign="Center" Width="7%" Font-Size="X-Small" />
                                                            </asp:TemplateField>
                                                            <asp:BoundField HeaderText="Product" DataField="Description" ItemStyle-Font-Size="X-Small" />
                                                            <asp:BoundField HeaderText="Rad Sample" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="X-Small"
                                                                DataField="NoofRadSamples" />
                                                            <asp:BoundField HeaderText="Normal Sample" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="X-Small"
                                                                DataField="NoofSample" />
                                                            <asp:TemplateField HeaderText="Container ID">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblContId" runat="server" Text='<%#Bind("ContainerTobeGrounded") %>'></asp:Label>
                                                                </ItemTemplate>
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <ItemStyle HorizontalAlign="Center" Font-Size="X-Small" />
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="49%" />
                                                <ItemStyle HorizontalAlign="Center" Width="49%" />
                                            </asp:TemplateField>
                                        </Columns>
                                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                    </asp:GridView>
                                </fieldset>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
