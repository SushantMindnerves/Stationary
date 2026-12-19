<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ItemMaster.aspx.cs" Inherits="StationaryApp.ItemMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <%--datatables--%>
    <script src="scripts/DataTables/jquery.dataTables.min.js"></script>
    <script src="scripts/DataTables/dataTables.bootstrap.min.js"></script>
    <script src="Scripts/DataTables/dataTables.fixedHeader.js"></script>

    <%--datatables--%>
    <link href="Content/DataTables/css/dataTables.bootstrap.min.css" rel="stylesheet" />
    <link href="Content/DataTables/css/responsive.bootstrap.min.css" rel="stylesheet" />
    <link href="Content/DataTables/css/fixedHeader.dataTables.css" rel="stylesheet" />

    <div class="container">
        <div class="row form-group">
            <div class="col-md-12">
                <div class="panel panel-primary">
                    <div class="panelheading"><strong>STATIONERY REQUISITION LIST</strong></div>
                    <div class="panel-body" style="background-color: #FFFFFF">
                        <div class="form-horizontal">
                        <div class="alert alert-success fade in" id="divMsg" runat="server" visible="false">
                            <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                            <strong>
                               <asp:Label ID="lblMessage" runat="server"></asp:Label>
                            </strong>
                         </div>
                            
                            <div class="row form-group">
                                <div class="col-md-2">Item Code </div>
                                <div class="col-md-4">
                                    <asp:TextBox runat="server" CssClass="form-control" ID="txtItemCode" />
                                </div>
                                <div class="col-md-2">Item Description </div>
                                <div class="col-md-4">
                                    <asp:TextBox runat="server" CssClass="form-control" ID="txtItemDescription" />
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-md-2">Business Unit </div>
                                <div class="col-md-4">
                                    <asp:DropDownList ID="ddlBusinessUnit" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="EA" Value="EA"></asp:ListItem>
                                        <asp:ListItem Text="PAC" Value="PAC"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-2">
                                    Active
                                </div>
                                <div class="col-md-2">
                                    <asp:RadioButton ID="rbYes" runat="server" Text="Yes" Checked="true" GroupName="Active" />
                                    <asp:RadioButton ID="rbNo" runat="server" Text="No" GroupName="Active" />
                                </div>
                                <div class="col-md-2">
                                    <asp:CheckBox ID="chkIsReturnable" runat="server" Text="&nbsp;Is Returnable" />
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-md-12 text-center" style="border-bottom-style: solid; border-bottom-width: 1px; border-bottom-color: #337ab7;padding-bottom:10px">
                                    <asp:Button runat="server" ID="btnSave" Text="Save" class="btn btn-success" OnClick="btnSave_OnClick" />
                                    <asp:Button runat="server" ID="btnCancel" Text="Cancel" class="btn btn-default" />
                                </div>
                            </div>
                            

                            <div class="row form-group">
                                <div class="col-md-12">
                                    <asp:Repeater ID="rptItemMaster" runat="server">
                                        <HeaderTemplate>
                                            <table id="myTable" class="table table-striped table-bordered table-bordered table-hover">
                                                <thead>
                                                    <tr>
                                                        <th class="panelheading text-center">Item Code</th>
                                                        <th class="panelheading">Particular</th>
                                                        <th class="panelheading text-center">Business Unit</th>
                                                        <th class="panelheading text-center">Active</th>
                                                        <th class="panelheading text-center">IsReturnble</th>
                                                        <th class="panelheading text-center">Action</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <tr>
                                                <td class="text-center">
                                                    <asp:Label ID="lblItemCode" runat="server" Text='<%# Eval("ItemCode") %>' />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblItemDescription" runat="server" Text='<%# Eval("ItemDescription") %>' />
                                                </td>
                                                <td class="text-center">
                                                    <asp:Label ID="lblBusinessUnit" runat="server" Text='<%# Eval("BusinessUnit") %>' />
                                                </td>
                                                <td class="text-center">
                                                    <asp:Label ID="lblIsActive" runat="server" Text='<%# Eval("IsActive").ToString().ToLower().Equals("true") ? "Yes" : "No"  %>' />
                                                </td>
                                                <td class="text-center">
                                                    <asp:Label ID="lblIsReturnable" runat="server" Text='<%# Eval("IsRecoverable").ToString().ToLower().Equals("true") ? "Yes" : "No"  %>' />
                                                </td>
                                                <td class="text-center">
                                                    <asp:LinkButton ID="btnEdit" runat="server" CssClass="btn btn-primary panelheading" OnClick="btnEdit_OnClick" CommandArgument='<%# Eval("ID") %>'>
                                                        <span aria-hidden="true" class="glyphicon glyphicon-edit"></span>
                                                    </asp:LinkButton>
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            </tbody>
                                        </table>
                                        </FooterTemplate>
                                    </asp:Repeater>
                                    <asp:HiddenField ID="hdfID" runat="server" value="0" />
                                </div>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script lang="javascript" type="text/javascript">
        $(document).ready(function () {
            $('#myTable').DataTable({
                sPaginationType: 'full_numbers',
                fixedHeader: true,
                //"bFilter": false,
                iDisplayLength: 10
            });
        });

    </script>
</asp:Content>
