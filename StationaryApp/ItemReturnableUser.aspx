<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ItemReturnableUser.aspx.cs" Inherits="StationaryApp.ItemReturnableUser" %>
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
                            <div class="row">
                                <label for="txtStartDate" class="col-md-2 control-label">Domain Id</label>
                                <div class="col-md-2">
                                    <asp:TextBox ID="txtApplicantDomain" runat="server" CssClass="form-control" Placeholder="Domain Id" />
                                </div>

                                <label for="txtEndDate" class="col-md-2 control-label">User Name</label>
                                <div class="col-md-2">
                                    <asp:TextBox ID="txtApplicantName" runat="server" CssClass="form-control" Placeholder="user Name" />
                                </div>

                                 <div class="col-md-4">
                                     <asp:Button ID="btnSearch" runat="server" class="btn btn-default" Text="Search" OnClick="btnSearch_Click" />
                                 </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-md-12">
                                    <hr />
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-md-12">
                                    <asp:Repeater ID="rptReturnableUser" runat="server">
                                        <HeaderTemplate>
                                            <table id="myTable" class="table table-bordered table-bordered table-hover">
                                                <thead>
                                                    <tr>
                                                        <th class="panelheading">Sr#</th>
                                                        <th class="panelheading">Domain Id</th>
                                                        <th class="panelheading">User Name</th>
                                                        <th class="panelheading">Email Address</th>
                                                        <th class="panelheading">Designation</th>
                                                        <th class="panelheading">Department</th>
                                                        <th class="panelheading text-center">Action</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <tr>
                                                <td><%# Eval("SrNo") %></td>
                                                <td><%# Eval("InitiatedBy") %></td>
                                                <td><%# Eval("ApplicantName") %></td>
                                                <td><%# Eval("InitiatedEmailid") %></td>
                                                <td><%# Eval("Designation") %></td>
                                                <td class="text-right"><%# Eval("Department") %></td>
                                                <td class="text-center">
                                                    <asp:Button ID="btnView" runat="server" class="btn btn-success" Text="View" OnClick="btnView_Click" CommandArgument='<%# Eval("InitiatedBy") %>' />
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            </tbody>
                                        </table>
                                        </FooterTemplate>
                                    </asp:Repeater>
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
                "bFilter": false,
                iDisplayLength: 10
            });
        });
    </script>
</asp:Content>

