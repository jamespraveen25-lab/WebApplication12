<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login2.aspx.cs" Inherits="WebApplication12.login2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            
                      name  <asp:Textbox Id="txtusername" runat="server"></asp:Textbox><br />
                      password  <asp:TextBox ID="txtpassword" runat="server"></asp:TextBox><br />
                       <asp:Button ID="brbsub" runat="server" Text="submit" OnClick="brbsub_Click" />

        </div>
    </form>
</body>
</html>
