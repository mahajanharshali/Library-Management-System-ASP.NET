<%@ Page Language="C#" MasterPageFile="~/Site1.Master"  AutoEventWireup="true" CodeBehind="Book.aspx.cs" Inherits="LibraryManagement.Pages.Book" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-4">
        <div class="row">
            <!-- Add Book Form -->
            <div class="col-md-4">
                <div class="card">
                    <div class="card-header bg-primary text-white">
                        Add New Book
                    </div>
                    <div class="card-body">
                        <div class="mb-3">
                            <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" Placeholder="Book Title"></asp:TextBox>
                        </div>
                        <div class="mb-3">
                            <asp:TextBox ID="txtAuthor" runat="server" CssClass="form-control" Placeholder="Author"></asp:TextBox>
                        </div>
                        <asp:Button ID="btnAdd" runat="server" Text="Add Book" CssClass="btn btn-success w-100" OnClick="btnAdd_Click" />
                    </div>
                </div>
            </div>

            <!-- Books List -->
            <div class="col-md-8">
                <div class="card">
                    <div class="card-header bg-info text-white">
                        Books List
                    </div>
                    <div class="card-body">
                        <asp:GridView ID="GridBooks" runat="server" CssClass="table table-bordered table-striped"
                            AutoGenerateColumns="False" DataKeyNames="BookId"
                            OnRowEditing="GridBooks_RowEditing" OnRowUpdating="GridBooks_RowUpdating"
                            OnRowCancelingEdit="GridBooks_RowCancelingEdit" OnRowDeleting="GridBooks_RowDeleting"
                            OnRowCommand="GridBooks_RowCommand">
                            <Columns>
                                <asp:BoundField DataField="BookId" HeaderText="Book ID" ReadOnly="True" />
                                <asp:BoundField DataField="Title" HeaderText="Title" />
                                <asp:BoundField DataField="Author" HeaderText="Author" />
                                <asp:BoundField DataField="Available" HeaderText="Available" />
                                <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
                                <asp:ButtonField Text="Borrow" CommandName="Borrow" ButtonType="Button" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>