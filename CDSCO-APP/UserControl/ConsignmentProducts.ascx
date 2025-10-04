<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ConsignmentProducts.ascx.cs"
    Inherits="UserControl_ConsignmentProducts" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />


<table width="100%" cellpadding="0" cellspacing="0">
    <tr>
        <td>
            <asp:GridView Width="100%" runat="server" ID="grd_Products" AutoGenerateColumns="False"
                CssClass="mGrid1" OnRowDataBound="grd_Products_RowDataBound">
                <Columns>
                    <asp:TemplateField HeaderText="Sr No">
                        <ItemTemplate>
                            <asp:Label ID="Label1" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="2%" />
                        <ItemStyle HorizontalAlign="Center" Width="2%" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Products Description" DataField="PRD">
                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                        <ItemStyle HorizontalAlign="Left" Width="12%" />
                    </asp:BoundField>
                       <asp:BoundField HeaderText="HSCODE" DataField="HSCODE">
                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                        <ItemStyle HorizontalAlign="Left" Width="12%" />
                    </asp:BoundField>
                     <asp:BoundField HeaderText="Country of Origin" DataField="COPM">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Manufacturer Name" DataField="MNF">
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:BoundField>
                     <asp:BoundField HeaderText="Manufacturer Address" DataField="ManufacturerAddress">
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Exporter" DataField="ExpDtl">
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:BoundField>

                     <asp:TemplateField HeaderText="Quantity" Visible="false">
                        <ItemTemplate>
                               <asp:Label ID="Lbl_UnitQty" Text='<%#Eval("QT_UNIT") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Container IDs" DataField="CNT">
                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                        <ItemStyle HorizontalAlign="Center" Width="7%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="CFS Location" DataField="CFS">
                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                        <ItemStyle HorizontalAlign="Center" Width="7%" />
                    </asp:BoundField>
                  <asp:BoundField HeaderText="No. of Packages" DataField="PKGN">
                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                        <ItemStyle HorizontalAlign="Center" Width="7%" />
                    </asp:BoundField>
                      <asp:BoundField HeaderText="Type of Package" DataField="PKGT">
                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                        <ItemStyle HorizontalAlign="Center" Width="7%" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Certificate of Analysis" Visible="false">
                        <ItemTemplate>
                            <asp:HiddenField ID="hdnprdDocfile" runat="server" Value='<%# Eval("prdDocFile") %>' />
                            <asp:HyperLink ID="hlnk_prddocview" runat="server" Visible="true" Text="View" Font-Size="X-Small" Font-Names="tahoma"
                                ForeColor="#3B5998" Target="_blank" Font-Bold="True"></asp:HyperLink>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                    </asp:TemplateField>
                     <%--Added Nandan Rai date 16/01/2015--%>
                    <asp:TemplateField HeaderText="Label Specimen" Visible="false">
                        <ItemTemplate>
                            <asp:HiddenField ID="hdnaSpecimen" runat="server" Value='<%# Eval("Specimen_label") %>' />
                            <asp:HyperLink ID="hlnk_Specimen" runat="server" Visible="true" Text="View" Font-Size="X-Small" Font-Names="tahoma"
                                ForeColor="#3B5998" Target="_blank" Font-Bold="True"></asp:HyperLink>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Ingredient List" Visible="false">
                        <ItemTemplate>
                            <asp:HiddenField ID="hdnaIngredientList" runat="server" Value='<%# Eval("Ingredients_list") %>' />
                            <asp:HyperLink ID="hlnk_IngredientList" runat="server" Visible="true" Text="View" Font-Size="X-Small" Font-Names="tahoma"
                                ForeColor="#3B5998" Target="_blank" Font-Bold="True"></asp:HyperLink>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                    </asp:TemplateField>
                    <%--end nandan rai --%>
                    <asp:BoundField HeaderText="Expiry Date" DataField="BBDate">
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Storage Condition" DataField="SC">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                </Columns>
            </asp:GridView>
        </td>
    </tr>
</table>
