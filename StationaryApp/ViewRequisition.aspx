<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ViewRequisition.aspx.cs" Inherits="StationaryApp.ViewRequisition" EnableEventValidation="false" %>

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
                                <label for="txtStartDate" class="col-md-2 control-label">Start Date</label>
                                <div class="col-md-2">
                                    <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control" Placeholder="dd/mm/yyyy" />
                                </div>

                                <label for="txtEndDate" class="col-md-2 control-label">End Date</label>
                                <div class="col-md-2">
                                    <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control" Placeholder="dd/mm/yyyy" />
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
                                    <asp:Repeater ID="rptRequisitions" runat="server">
                                        <HeaderTemplate>
                                            <table id="myTable" class="table table-bordered table-bordered table-hover">
                                                <thead>
                                                    <tr>
                                                        <th class="panelheading">Sr#</th>
                                                        <th class="panelheading">Request ID</th>
                                                        <th class="panelheading">Name</th>
                                                        <th class="panelheading">Employee Code</th>
                                                        <th class="panelheading">Department</th>
                                                        <th class="panelheading">Requested Date</th>
                                                        <th class="panelheading text-center">Action</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <tr>
                                                <td><%# Eval("SrNo") %></td>
                                                <td><%# Eval("ID") %></td>
                                                <td><%# Eval("ApplicantName") %></td>
                                                <td><%# Eval("EmployeeCode") %></td>
                                                <td><%# Eval("Department") %></td>
                                                <td class="text-right"><%# Eval("RequestedDate") %></td>
                                                <td class="text-center">
                                                    <asp:Button ID="btnView" runat="server" class="btn btn-success" Text="View" OnClick="btnView_Click" CommandArgument='<%# Eval("ID") %>' />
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

    <script src="Scripts/bootstrap-datepicker.min.js"></script>
    <link href="Content/bootstrap-datepicker3.min.css" rel="stylesheet" />

    <script lang="javascript" type="text/javascript">
        $(document).ready(function () {
            $('#myTable').DataTable({
                sPaginationType: 'full_numbers',
                fixedHeader: true,
                "bFilter": false,
                iDisplayLength: 10
            });

            $("#<%= txtStartDate.ClientID %>").datepicker({
                autoclose: true,
                format: 'dd/mm/yyyy'
            });

            $("#<%= txtEndDate.ClientID %>").datepicker({
                autoclose: true,
                format: 'dd/mm/yyyy'
            });
        });
        
    </script>
</asp:Content>