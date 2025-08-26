<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="WebApplication1.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>View state Examples</h1>
            <div>
                <asp:Button ID="btncount" runat="server" Text="Button" OnClick="btncount_Click" />
                <br />


                <asp:Label ID="lblcount" runat="server" Text="Label"></asp:Label>
            </div>

            <div>
                username:<asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                <br />
                Password:<asp:TextBox ID="TextBox2" runat="server" ></asp:TextBox>

                <br />
               
                <br />
                <asp:Button ID="btnsubmit" runat="server" Text="submit" OnClick="btnsubmit_Click" />
                <asp:Button ID="btnrestore" runat="server" Text="Restore" OnClick="btnrestore_Click" />


            </div>





        </div>
    </form>
</body>
</html>
