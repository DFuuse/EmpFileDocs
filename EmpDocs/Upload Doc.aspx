<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Upload Doc.aspx.cs" Inherits="EmpDocs.Upload_Doc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <p>
    Upload Docs</p>
Hello
<asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
<p>
    &nbsp;</p>
Select user :
<asp:DropDownList ID="DropDownList1" runat="server">
</asp:DropDownList>
<br />
Document Name:<asp:DropDownList ID="DropDownList2" runat="server">
</asp:DropDownList>
<br />
Attachment:<asp:FileUpload ID="FileUpload1" runat="server" />
<br />
<asp:Button ID="Button1" runat="server" Text="Upload" OnClick="Button1_Click" />
</asp:Content>
