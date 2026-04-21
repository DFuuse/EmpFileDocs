<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="MasterEvent.aspx.cs" Inherits="EmpDocs.WebForm1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <p>
        &nbsp;</p>
Hello
<asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
<p>
        Document Name:
        <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
    </p>
    <p>
        <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Submit" />
    </p>
    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="GridView1_RowCommand">
        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
        <Columns>
            <asp:TemplateField HeaderText="Document Name">
            <ItemTemplate>
                <%# Eval("DocumentName") %>
            </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Action">
    <ItemTemplate>
        

        <asp:LinkButton 
            ID="btnEdit" 
            runat="server" 
            Text="Edit" 
            CommandName="EditRow"
            CommandArgument='<%# Eval("DocumentNameId") %>' 
            CssClass="btn btn-sm btn-primary" />

  

        <asp:LinkButton 
            ID="btnDelete" 
            runat="server" 
            Text="Delete" 
            CommandName="DeleteRow"
            CommandArgument='<%# Eval("DocumentNameId") %>' 
            CssClass="btn btn-sm btn-danger"
            OnClientClick="return confirm('Are you sure you want to delete this record?');" />

    </ItemTemplate>
</asp:TemplateField>
        </Columns>
        <EditRowStyle BackColor="#999999" />
        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
        <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
        <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
        <SortedAscendingCellStyle BackColor="#E9E7E2" />
        <SortedAscendingHeaderStyle BackColor="#506C8C" />
        <SortedDescendingCellStyle BackColor="#FFFDF8" />
        <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
    </asp:GridView>


    <div class="modal fade" id="editModal" tabindex="-1">
  <div class="modal-dialog">
    <div class="modal-content">

      <div class="modal-header">
        <h5>Edit Document Name</h5>
      </div>

      <div class="modal-body">

        <asp:HiddenField ID="hfId" runat="server" />

        Document Name:
        <asp:TextBox ID="txtEditDoc" runat="server" CssClass="form-control" />

      </div>

      <div class="modal-footer">
        <asp:Button ID="btnUpdate" runat="server" Text="Update"
            CssClass="btn btn-success" OnClick="btnUpdate_Click" />
      </div>

    </div>
  </div>
</div>
</asp:Content>
