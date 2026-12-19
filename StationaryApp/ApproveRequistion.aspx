<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ApproveRequistion.aspx.cs" Inherits="StationaryApp.ApproveRequistion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .chkApprove label {
            font-weight:100;
            margin-left:0.8%;
            margin-top:-5px;
        }
        .chkApprove {
            margin-left:5px;
        }
    </style>
    <div class="container">
        <div class="row form-group">
            <div class="col-md-12">
                <div class="panel panel-primary">
                    <div class="panel-heading"><strong>STATIONERY REQUISITION FORM</strong></div>
                    <div class="panel-body" style="background-color: #FFFFFF">
                        <div class="form-horizontal">

                           
                           <div class="row form-group">
                                <div class="col-md-2">
                                    <strong>Applicant Name</strong>
                                </div>
                                <div class="col-md-4">
                                    <asp:Label ID="txtApplicantName" runat="server"></asp:Label>                                    
                                </div>
                                <div class="col-md-2">
                                    <strong>Employee Code</strong>
                                </div>
                                <div class="col-md-4">
                                    <asp:Label ID="txtEmployeeCode" runat="server"></asp:Label>                                    
                                </div>
                            </div>

                           <div class="row form-group">
                                <div class="col-md-2">
                                    <strong>Designation</strong>
                                </div>
                                <div class="col-md-4">
                                    <asp:Label ID="txtDesignation" runat="server"></asp:Label>
                                    
                                </div>
                                <div class="col-md-2">
                                    <strong>Grade</strong>
                                </div>
                                <div class="col-md-4">
                                    <asp:Label ID="txtGrade" runat="server"></asp:Label>                                    
                                </div>
                            </div>

                           <div class="row form-group">
                                <div class="col-md-2">
                                    <strong>Department</strong>
                                </div>
                                <div class="col-md-4">
                                    <asp:Label ID="txtDepartment" runat="server"></asp:Label>                                    
                                </div>
                                <div class="col-md-2">
                                    <strong>Company</strong>
                                </div>
                                <div class="col-md-4">
                                    <asp:Label ID="txtCompany" runat="server"></asp:Label>                                    
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-md-2">
                                    <strong>Location</strong>
                                </div>
                                <div class="col-md-4">
                                    <asp:Label ID="txtLocation" runat="server"></asp:Label>                                    
                                </div>
                                <div class="col-md-2">
                                    <strong>E-Mail</strong>
                                </div>
                                <div class="col-md-4">
                                    <asp:Label ID="txtEMail" runat="server"></asp:Label>                                    
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-md-2">
                                    <strong>Mobile No.</strong>
                                </div>
                                <div class="col-md-4">
                                    <asp:Label ID="txtMobileNo" runat="server"></asp:Label>                                    
                                </div>
                                <div class="col-md-2">
                                    <strong>Extension No.</strong>
                                </div>
                                <div class="col-md-4">
                                    <asp:Label ID="txtExtensionNo" runat="server"></asp:Label>                                    
                                </div>
                            </div>

                           <div class="row form-group">
                                <div class="col-md-2">
                                    <strong>Cost Center</strong>
                                </div>
                                <div class="col-md-4">
                                    <asp:Label ID="txtCostCenter" runat="server"></asp:Label>                                    
                                </div>
                              
                                <div class="col-md-2">
                                </div>
                                <div class="col-md-4">
                                </div>
                                <div class="col-md-2">
                                    <strong>Requisition Date</strong>
                                </div>
                                <div class="col-md-4">
                                    <asp:Label ID="txtDate" runat="server"></asp:Label>                                    
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-md-12">
                                    <asp:Repeater ID="rptRequisitions" runat="server">
                                        <HeaderTemplate>
                                            <table id="myTable" class="table table-striped table-bordered table-bordered table-hover" style="width: 100%">
                                                <thead>
                                                    <tr>
                                                        <th style="width: 5%" class="text-center">Sr#</th>
                                                        <th>Particulars</th>
                                                        <th style="width: 5%" class="text-center">Qty</th>
                                                        <th style="width: 10%" class="text-center">Issued Qty</th>
                                                        <th style="width: 20%" class="text-center">Remarks</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <tr>
                                                <td class="text-right"><asp:Label ID="lblSrNo" runat="server" Text='<%# Eval("SrNo") %>' /> </td>
                                                <td><asp:Label ID="lblItemDesc" runat="server" Text=' <%# Eval("ItemDescription") %>' /></td>
                                                <td class="text-right"><asp:Label ID="lblRequestedQty" runat="server" Text='<%# Eval("RequestedQty") %>' /></td>
                                                <td>
                                                    <asp:TextBox ID="txtApprovedQty" runat="server" Text='<%# Eval("ApprovedQty") %>' CssClass="ApprovedQty form-control text-right" />
                                                    <asp:HiddenField ID="hdfID" runat="server" Value='<%# Eval("ID") %>'  />
                                                    <asp:HiddenField ID="hdfRequestId" runat="server" Value='<%# Eval("RequestID") %>'  />
                                                </td>
                                                <td><asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine" Columns="25" Rows="2" Text='<%# Eval("Remarks") %>' /> </td>
                                            </tr>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            </tbody>
                                            </table>
                                        </FooterTemplate>
                                    </asp:Repeater>
                                </div>
                            </div>

                            <div class="row form-group">
                                <%--<div class="col-md-12">
                                    <asp:CheckBox ID="IsHighGrade" runat="server" CssClass="chkApprove" Text="Response to GM & above" />
                                </div>--%>
                                <div class="col-md-12 text-right">
                                    <asp:HyperLink ID="lnkBack" runat="server" class="btn btn-info" Text="Back" NavigateUrl="~/ViewRequisition.aspx">Back</asp:HyperLink>
                                    &nbsp;&nbsp;
                                    <asp:Button ID="btnApprove" runat="server" class="btn btn-success" Text="Issued" OnClick="btnApprove_Click" />
                                </div>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        $('.ApprovedQty').keyup(function () {
        this.value = this.value.replace(/[^0-9\.]/g, '');
    });
    </script>
</asp:Content>