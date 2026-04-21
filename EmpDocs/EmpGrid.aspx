<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="EmpGrid.aspx.cs" Inherits="EmpDocs.EmpGrid" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    Hello
<asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
<br />
<asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" OnRowCommand="GridView1_RowCommand">
       <Columns>

 
    <asp:TemplateField HeaderText="Document Name">
        <ItemTemplate>
            <%# Eval("DocumentName") %>
        </ItemTemplate>
    </asp:TemplateField>

    
    <asp:TemplateField HeaderText="Action">
        <ItemTemplate>

          
            <asp:LinkButton 
    ID="btnView" 
    runat="server" 
    Text="View"
    CommandName="ViewFile"
    CommandArgument='<%# Eval("DocumentId") %>' />

<asp:LinkButton 
    ID="btnDownload" 
    runat="server" 
    Text="Download"
    CommandName="DownloadFile"
    CommandArgument='<%# Eval("DocumentId") %>' />

        </ItemTemplate>
    </asp:TemplateField>

</Columns>
    </asp:GridView>
</asp:Content>
