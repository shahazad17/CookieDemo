<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CookieCounter.aspx.cs" Inherits="Cookie_Demo.CookieCounter" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
              <!-- Label to show visit count -->
            <asp:Label ID="lblCounter" runat="server" Font-Size="X-Large"></asp:Label>
            <br /><br />
            <!-- Button to increment counter -->
            
            <asp:Button ID="btnIncrement" runat="server" Font-Size="Large" Text="Increment" OnClick="btnIncrement_Click" />
        </div>
    </form>
</body>
</html>
