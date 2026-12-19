<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="IssueReport.aspx.cs" Inherits="StationaryApp.IssueReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%--datatables--%>
    <script src="scripts/DataTables/jquery.dataTables.min.js"></script>
    <script src="scripts/DataTables/dataTables.bootstrap.min.js"></script>
    <script src="Scripts/DataTables/dataTables.fixedHeader.js"></script>

    <script src="Scripts/DataTables/dataTables.buttons.min.js"></script>
    <script src="Scripts/DataTables/jszip.min.js"></script>
        <script src="Scripts/DataTables/pdfmake.min.js"></script>
        <script src="Scripts/DataTables/jszip.min.js"></script>
        <script src="Scripts/DataTables/vfs_fonts.js"></script>
        <script src="Scripts/DataTables/buttons.html5.min.js"></script>
      <script src="Scripts/DataTables/buttons.print.min.js"></script>

    <%--datatables--%>
    <link href="Content/DataTables/css/dataTables.bootstrap.min.css" rel="stylesheet" />
    <link href="Content/DataTables/css/responsive.bootstrap.min.css" rel="stylesheet" />
        <link href="Content/DataTables/css/buttons.dataTables.min.css" rel="stylesheet" />
    <link href="Content/DataTables/css/fixedHeader.dataTables.css" rel="stylesheet" />

    <div class="container">
        <div class="row form-group">

            <div class="col-md-12">
                <div class="panel panel-primary">
                    <div class="panelheading"><strong>ISSUE REPORT</strong></div>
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
                                <div class="col-md-12" style="overflow-x:auto;">
                                    <asp:Repeater ID="rptIssueReport" runat="server">
                                        <HeaderTemplate>
                                            <table id="myTable" class="table table-striped table-bordered table-hover">
                                                <thead>
                                                    <tr>
                                                        <th class="panelheading">Process ID</th>
                                                        <th class="panelheading">Employee ID</th>
                                                        <th class="panelheading">First Name</th>
                                                        <th class="panelheading">Company</th>
                                                        <th class="panelheading">Cost center</th>
                                                        <th class="panelheading">Indent No</th>
                                                        <th class="panelheading">Particular</th>
                                                        <th class="panelheading">Item Code</th>
                                                        <th class="panelheading">Item Description</th>
                                                        <th class="panelheading">Req Date</th>
                                                        <th class="panelheading">Quantity</th>
                                                        <th class="panelheading">Issuing Authority</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <tr>
                                                <td><%# Eval("ProcessID") %></td>
                                                <td><%# Eval("EmployeeId") %></td>
                                                <td><%# Eval("FirstName") %></td>
                                                <td><%# Eval("Company") %></td>
                                                <td><%# Eval("CostCenter") %></td>
                                                <td><%# Eval("IndentNo") %></td>
                                                <td><%# Eval("Particular") %></td>
                                                <td><%# Eval("ItemCode") %></td>
                                                <td><%# Eval("ItemDescription") %></td>
                                                <td  class="text-right">
                                                    <%# DataBinder.Eval(Container.DataItem,"ReqDate", "{0:dd.MM.yyyy}") %>
                                                </td>
                                                <td  class="text-right"><%# Eval("Quantity") %></td>
                                                <td><%# Eval("IssuingAuthority") %></td>                                                                                              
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
                "dom": 'lBfrtip',
                buttons: [
                    'excelHtml5'
                ],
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
