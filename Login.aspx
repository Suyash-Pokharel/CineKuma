<%@ Page Title="Login" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs"
    Inherits="CineKuma.Login" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
        <div class="auth-wrapper">
            <div class="auth-card card">
                <div class="card-header bg-primary text-white">Sign in</div>
                <div class="card-body auth-form">
                    <h3 class="mb-2">Welcome back</h3>
                    <p class="text-muted mb-3">Sign in to continue to CineKuma.</p>

                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="text-danger mb-3" />

                    <div class="mb-3">
                        <label class="form-label">Email</label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                            ErrorMessage="Email required" Display="None" />
                    </div>

                    <div class="mb-4">
                        <label class="form-label">Password</label>
                        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control">
                        </asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                            ErrorMessage="Password required" Display="None" />
                    </div>

                    <div class="auth-actions mb-3">
                        <asp:Button ID="btnLogin" runat="server" Text="Log in" CssClass="btn btn-primary"
                            OnClick="btnLogin_Click" />
                    </div>
                    <div class="auth-footer-link">Don't have an account? <a href="Register.aspx">Register</a></div>

                    <asp:Label ID="lblMessage" runat="server" CssClass="mt-1 d-block font-weight-bold text-danger">
                    </asp:Label>
                </div>
            </div>
        </div>
    </asp:Content>