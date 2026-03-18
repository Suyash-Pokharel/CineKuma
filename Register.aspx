<%@ Page Title="Register" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Register.aspx.cs" Inherits="CineKuma.Register" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
        <div class="auth-wrapper">
            <div class="auth-card card">
                <div class="card-header bg-primary text-white">
                    <h3 class="mb-1">Create an account</h3>
                </div>
                <div class="card-body auth-form">
                    <p class="text-muted mb-3">Sign up to manage your account and view your tickets.</p>

                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="text-danger mb-3" />

                    <div class="mb-3">
                        <label class="form-label">Username*</label>
                        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername"
                            ErrorMessage="Username required" Display="None" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Full Name</label>
                        <asp:TextBox ID="txtUserFullName" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Email*</label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                            ErrorMessage="Email required" Display="None" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Phone</label>
                        <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Password*</label>
                        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control">
                        </asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                            ErrorMessage="Password required" Display="None" />
                    </div>

                    <div class="mb-4">
                        <label class="form-label">Confirm Password*</label>
                        <asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" CssClass="form-control">
                        </asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvConfirm" runat="server" ControlToValidate="txtConfirm"
                            ErrorMessage="Confirm password" Display="None" />
                        <asp:CompareValidator ID="cmpPasswords" runat="server" ControlToCompare="txtPassword"
                            ControlToValidate="txtConfirm" ErrorMessage="Passwords must match" Display="None" />
                    </div>

                    <div class="auth-actions mb-2">
                        <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn btn-success"
                            OnClick="btnRegister_Click" />
                    </div>
                    <div class="auth-footer-link">Already have an account? <a href="Login.aspx">Sign in</a></div>

                    <asp:Label ID="lblMessage" runat="server" CssClass="mt-3 d-block font-weight-bold"></asp:Label>
                </div>
            </div>
        </div>
    </asp:Content>