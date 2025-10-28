<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="LibraryManagement.Pages.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-5">
        <div class="row justify-content-center">
            <div class="col-md-4">
                <div class="card">
                    <div class="card-header bg-primary text-white">
                        Library Login
                    </div>
                    <div class="card-body">
                        <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
                        <div class="mb-3">
                            <asp:TextBox ID="txtUser" runat="server" CssClass="form-control" Placeholder="Username"></asp:TextBox>
                        </div>
                        <div class="mb-3">
                            <asp:TextBox ID="txtPass" runat="server" CssClass="form-control" TextMode="Password" Placeholder="Password"></asp:TextBox>
                        </div>
                        <div class="mb-3">
                            <asp:CheckBox ID="chkRemember" runat="server" Text="Remember Me" />
                        </div>
                        <asp:Button ID="btnLogin" runat="server" CssClass="btn btn-success w-100" Text="Login" OnClick="btnLogin_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>