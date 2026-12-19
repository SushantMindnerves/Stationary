<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyTask.aspx.cs" Inherits="StationaryApp.MyTask" %>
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
                    <div class="panelheading"><strong>PENDING REQUISITION LIST</strong></div>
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
                                                    <input type="button" ID="btnView" class="btn btn-success" value="View" onclick="GetRequestInfo(<%# Eval("ID") %>)" />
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
    <!-- Bootstrap modal popup -->
    <div class="modal fade" id="RequestActionModal" tabindex="-1" role="dialog" aria-labelledby="RequestActionModalLabel">
        <div class="modal-dialog modal-md" role="document">
            <div class="modal-content">
                <div class="modal-header alert alert-info">
                    <h4 class="modal-title" id="RequestActionModalLabel">View Pending Requisition</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body" style="height:250px;overflow-y: auto;">
                    <table class="table table-bordered table-striped table-hover table-sm" style="font-size:12px;font-family: arial;" id="tblItemDetail">
                        <thead>
                            <tr>
                                <th style="width: 10%" class="text-center">Sr No</th>
                                <th>Particulars</th>
                                <th style="width: 10%" class="text-center">Qty</th>
                            </tr>
                        </thead>
                        <tbody></tbody>
                    </table>
                    <input type="hidden" name="RequestId" id="RequestId" />
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-success btn-Action" data-dismiss="modal">Approve</button>  |
                    <button type="button" class="btn btn-danger btn-Action" data-dismiss="modal">Reject</button> |
                    <button type="button" class="btn btn-info" data-dismiss="modal">Cancel</button>
                </div>
            </div>
        </div>
    </div>
    <!-- End of the boostrap modal popup -->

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

            $('.btn-Action').click(function(){
                var data;
                var action = $(this).text();
                if($(this).text()=="Approve")
                    data = "{'RequestId':"+ $("#RequestId").val() +" , 'IsApprove':"+ true +"}";
                else
                    data = "{'RequestId':"+ $("#RequestId").val() +" , 'IsApprove':"+ false +"}";
                if(data != null) {
                    $.ajax({
                        url: '<%=ResolveUrl("~/MyTask.aspx/ChangeStatus") %>',
                        data: data,
                        dataType: "json",
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        success: function (data) {
                            var res="Your request id "+ $("#RequestId").val() +" is successfully ";
                            if(data.d == "Success"){
                                if(action=="Approve")
                                    res += "approved.";
                                else
                                    res += "rejected.";
                                toastr.success(res, 'Stationery');
                            }
                        },
                        error: function (response) {
                            toastr.error(response.d, 'Stationery');
                        },
                        failure: function (response) {
                            toastr.error(response.d, 'Stationery');
                        }
                    });
                }
            });
        });

        function GetRequestInfo(RequestId) {
            $("#RequestId").val(RequestId);
            $('#tblItemDetail tbody > tr').remove();
            $.ajax({
                url: '<%=ResolveUrl("~/MyTask.aspx/GetRequestInfo") %>',
                data: "{ 'RequestId': '" + RequestId + "'}",
                dataType: "json",
                type: "POST",
                contentType: "application/json; charset=utf-8",
                success: function (data) {
                    $.each(data.d, function (index, value) {
                        var html = '<tr>' +
                            '<td align="center">'+ value.SrNo +'</td>' +
                            '<td>' + value.ItemDescription +'</td>' +
                            '<td align="center">' + value.ItemQty + '</td>' +
                        '</tr>'
                        $(html).appendTo($("#tblItemDetail"));
                    });
                },
                error: function (response) {
                    toastr.error(response.d, 'Stationery');
                },
                failure: function (response) {
                    toastr.error(response.d, 'Stationery');
                }
            });
            $("#RequestActionModal").modal('show');
        }
    </script>
</asp:Content>
