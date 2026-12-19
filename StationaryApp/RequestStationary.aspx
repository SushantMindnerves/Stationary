<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RequestStationary.aspx.cs" Inherits="StationaryApp.RequestStationary" EnableEventValidation="false"
    MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <div class="row form-group">
            <div class="col-md-12">
                <div class="panel panel-primary">
                    <div class="panelheading"><strong>STATIONERY REQUISITION FORM</strong></div>
                    
                    <div class="panel-body" style="background-color: #FFFFFF; padding-top:40px;">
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
                            
                            <hr />
                            <div class="row form-group" id="NewRequest" runat="server">
                                <div class="col-md-2"></div>
                                <div class="col-md-8">

                                    <table id="myTable" class="table table-striped table-bordered table-hover">
                                        <thead>
                                            <tr>
                                                <th class="panelheading" style="width: 80%">Search Particulars</th>
                                                <th class="panelheading text-center">Qty</th>
                                                <th class="panelheading text-center">Action</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td>
                                                    <asp:TextBox ID="txtParticular" runat="server" ToolTip="Type to search Particulars"  class="form-control inputs" Style="width: 99%!important; max-width: none!important;" />
                                                    <asp:HiddenField ID="hdfItemID" runat="server" />
                                                </td>
                                                <td class="text-right">
                                                    <asp:TextBox ID="txtQty" runat="server" class="Qty form-control text-right" />
                                                    <input type="hidden" id="hdfQty" name="hdfQty" />
                                                </td>
                                                <td class="text-center">
                                                    <asp:Button ID="btnSave" runat="server" Text="+" OnClick="btnSave_Click" class="btn btn-success" />
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>

                                    <asp:GridView ID="gvStationary2" runat="server" Width="100%" ShowFooter="false" AutoGenerateColumns="false"
                                        CssClass="table table-striped table-bordered table-bordered table-hover">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr. No" ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSrNo" runat="server" Text='<%# Eval("SRNO") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Item" HeaderStyle-HorizontalAlign="center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblItemName" runat="server" Text='<%# Bind("ItemName")  %>' />
                                                    <asp:HiddenField ID="hdItemId" runat="server" Value='<%# Bind("ItemId")  %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Qty" HeaderStyle-HorizontalAlign="center" ItemStyle-HorizontalAlign="right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblQty" runat="server" Text='<%# Bind("Quantity") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="center">
                                                <ItemTemplate>
                                                    <asp:Button ID="btnDelete" runat="server" Text="-" CommandArgument='<%# Bind("ItemId") %>' OnClick="btnDelete_Click" class="btn btn-success" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                                <div class="row form-group">
                                    <div class="col-md-12 text-right">
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col-md-12 text-center">
                                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" class="btn btn-success" />
                                    </div>
                                </div>

                            </div>
                            <div class="row form-group" id="ViewRequestStatus" runat="server" visible="false" >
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
                                                <td class="text-right"><asp:Label ID="txtApprovedQty" runat="server" Text='<%# Eval("ApprovedQty") %>' /></td>
                                                <td><asp:Label ID="txtRemarks" runat="server" Text='<%# Eval("Remarks") %>' /> </td>
                                            </tr>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            </tbody>
                                            </table>
                                        </FooterTemplate>
                                    </asp:Repeater>
                                </div>
                                <div class="row form-group">
                                    <div class="col-md-12 text-center">
                                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" class="btn btn-success" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        
    </div>

    <script src="Scripts/jquery-1.12.4.min.js" type="text/javascript"></script>
    <script src="Scripts/jquery-ui-1.12.1.min.js" type="text/javascript"></script>
    <link href="Content/themes/base/jquery-ui.min.css" rel="Stylesheet" type="text/css" />

    <script type="text/javascript">
        $(document).ready(function () {
            $(".btn").on('click', function () {
                var reqData = [];
                reqData.push({                   
                    itemid: $("#hdfItemID").val(),
                    quantity: $("#txtQty").val()
                });
                $.ajax({
                    url: '<%=ResolveUrl("~/RequestStationary.aspx/SaveItems") %>',
                    dataType: "json",
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    data: JSON.stringify(reqData),
                    async: true,
                    success: function (response) {
                        //alert(response);
                        toastr.success(response, 'Stationery');
                    }
                });
            });

            $(".Qty").keyup(function () {
                if ($(this).val() > 1)
                    toastr.info("Manager's approval is required for more than one item.", "Info-Warning");
            });

            $(".inputs").change(function () {
                if ($(this).val().toLowerCase().includes("cartridge"))
                    toastr.info("Manager's approval is required for Cartridge.", "Info-Warning");
            });
        });

        

        function BindAutoComplete() {
                $(".inputs").autocomplete({
                    source: function (request, response) {
                        $.ajax({
                            url: '<%=ResolveUrl("~/RequestStationary.aspx/GetItems") %>',
                        data: "{ 'prefix': '" + request.term + "'}",
                        dataType: "json",
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        success: function (data) {
                            response($.map(data.d, function (item) {
                                return {
                                    label: item.split('$')[0],
                                    val: item.split('$')[1]
                                }
                            }))
                        },
                        error: function (response) {
                            toastr.error(response.responseText, 'Stationery');
                            //alert(response.responseText);
                        },
                        failure: function (response) {
                            toastr.error(response.responseText, 'Stationery');
                            //alert(response.responseText);
                        }
                    });
                },
                select: function (e, i) {
                    //$("[id$=hdfItemID]").val(i.item.val);
                    document.getElementById('<%= hdfItemID.ClientID %>').value = i.item.val;
                },
                minLength: 1
            });

                $("#txtQty").blur(function () {
                    var row = $(this).closest('tr');
                    $("#hdfItemQty").val($("#txtQty").val());
                });
            }

            BindAutoComplete();

            $("#<%= txtQty.ClientID %>").keyup(function () {
        this.value = this.value.replace(/[^0-9\.]/g, '');
    });
    </script>
</asp:Content>
