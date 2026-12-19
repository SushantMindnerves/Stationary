<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ReturnableItemsInfo.aspx.cs" Inherits="StationaryApp.ReturnableItemsInfo" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <div class="container">
        <div class="row form-group">
            <div class="col-md-12">
                <div class="panel panel-primary">
                    <div class="panelheading"><strong>STATIONERY RETURNABLE ITEM LIST</strong></div>
                    
                    <div class="panel-body" style="background-color: #FFFFFF; padding-top:40px;">
                        <div class="form-horizontal">
                            <div class="row form-group">
                                <div class="col-md-12">
                                <asp:Repeater ID="rptReturnable" runat="server">
                                    <HeaderTemplate>
                                        <table id="myTable" class="table table-striped table-bordered table-bordered table-hover" style="width: 100%">
                                            <thead>
                                                <tr>
                                                    <th style="width: 5%" class="text-center">Sr#</th>
                                                    <th style="width: 15%">Request Id</th>
                                                    <th>Item Description </th>
                                                    <th style="width: 5%" class="text-center">Issued Qty</th>
                                                    <th style="width: 10%" class="text-center">Issued Date</th>
                                                    <% if (IsAdmin){ %>
                                                    <th style="width: 10%" class="text-center">IsReturn</th>
                                                    <th style="width: 10%" class="text-center">Return Qty</th>
                                                    <% } %>
                                                </tr>
                                            </thead>
                                            <tbody>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                           <tr>
                                               <td class="text-right"><asp:Label ID="lblSrNo" runat="server" Text='<%# Eval("SrNo") %>' /> </td>
                                               <td><asp:Label ID="lblRequestId" runat="server" Text='<%# Eval("RequestId") %>' /> </td>
                                               <td><asp:Label ID="lblItemDesc" runat="server" Text='<%# Eval("ItemDescription") %>' /> </td>
                                               <td class="text-right"><asp:Label ID="lblQty" runat="server" CssClass="Qty" Text='<%# Eval("Qty") %>' /> </td>
                                               <td><asp:Label ID="lblRequestDate" runat="server" Text='<%# Eval("ApprovedDate") %>' /> </td>
                                               <% if (IsAdmin) { %>
                                               <td class="text-center">
                                                   <asp:HiddenField ID="hdfRequestItemId" runat="server" Value='<%# Eval("RequestItemId") %>'  />
                                                   <asp:CheckBox ID="chkIsReturn" runat="server" CssClass="IsReturn"/>
                                               </td>
                                               <td>
                                                   <asp:TextBox ID="txtReturnQty" runat="server" CssClass="ReturnQty"/>
                                               </td>
                                               <% } %>
                                           </tr>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <% if (rptReturnable.Items.Count == 0){ %>
                                        <tr> <td colspan="<%= (IsAdmin)? "7":"6" %>">No Record Found!!</td> </tr>
                                        <%} %>
                                        </tbody>
                                        </table>
                                    </FooterTemplate>
                                </asp:Repeater>
                                </div>
                            </div>
                            <% if (IsAdmin && rptReturnable.Items.Count > 0)
                                { %>
                            <div class="row form-group">
                                <div class="col-md-12 text-right">
                                    <asp:HyperLink ID="lnkBack" runat="server" class="btn btn-info" Text="Back" NavigateUrl="~/ItemReturnableUser.aspx">Back</asp:HyperLink>
                                    &nbsp;&nbsp;
                                    <asp:Button ID="btnSave" runat="server" class="btn btn-success" Text="Saved" OnClick="btnSave_Click" />
                                </div>
                            </div>
                            <% } if (!IsAdmin) { %>
                            <hr />
                            <span><b> Note:</b> Please return this stationery item before leaving the company. </span>
                            <%} %>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript">
        $(document).ready(function () {
            //$(document).on('change', '.IsReturn', function (e) {
            //    console.log($(this).is(':checked'));
            //    var tr = $(this).closest('tr');
            //    console.log(tr.find('.Qty').text());
            //    tr.find('.ReturnQty').val(tr.find('.Qty').text());
            //});

            $('.ReturnQty').keyup(function () {
                this.value = this.value.replace(/[^1-9\.]/g, '');
            });
        });
    </script>
</asp:Content>
