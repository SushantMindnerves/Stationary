<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="StationaryApp.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="x-ua-compatible" content="IE=11" />
    <title>STATIONERY REQUISITION MANAGEMENT</title>    

    <link href="Content/login.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <div class="container">
        <form id="form1" runat="server">
          
                    <h1>STATIONERY REQUISITION MANAGEMENT</h1>
            <div class="signin">
                <div class="div_error">
                    <asp:Label ID="lblMessage" runat="server" CssClass="error_message" Visible="true"></asp:Label>
                </div>
                <div class="div_login">
                    <asp:TextBox ID="txtUsername" placeholder="User ID" runat="server" class="user"></asp:TextBox>
                    <asp:RequiredFieldValidator runat="server" CssClass="loginValidation" ControlToValidate="txtUsername" ForeColor="Red"
                        ErrorMessage="The User ID field is required" />
                </div>
                <div class="div_login">
                    <asp:TextBox ID="txtPassword" placeholder="Password" TextMode="Password" runat="server" class="pass"></asp:TextBox>
                    <asp:RequiredFieldValidator runat="server" CssClass="loginValidation" ControlToValidate="txtPassword" ForeColor="Red"
                        ErrorMessage="The Password is required" />
                </div>
                <asp:Button ID="btnlogin" runat="server" Text="LOGIN" OnClick="btnlogin_Click" />
            </div>
                
            
        </form>
    </div>
</body>
</html>

