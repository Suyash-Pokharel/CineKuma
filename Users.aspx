<%@ Page Title="Manage Users" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Users.aspx.cs" Inherits="CineKuma.Users" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
        <div class="container mt-4">
            <h2>Manage Users</h2>
            <hr />

            <!-- CREATE: Form to add a new User -->
            <div class="card mb-4">
                <div class="card-header bg-primary text-white">Add New User</div>
                <div class="card-body">
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="text-danger mb-3" ValidationGroup="InsertUser" />

                    <!-- Row 1: Username / Full Name / Email -->
                    <div class="row g-3">
                        <div class="col-md-4">
                            <label class="form-label">Username <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control"
                                Placeholder="e.g. johndoe"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername"
                                ErrorMessage="Username is required." Display="None" ValidationGroup="InsertUser">
                            </asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">Full Name <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtUserFullName" runat="server" CssClass="form-control"
                                Placeholder="e.g. John Doe">
                            </asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvUserFullName" runat="server"
                                ControlToValidate="txtUserFullName" ErrorMessage="Full Name is required."
                                Display="None" ValidationGroup="InsertUser"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">Email <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" type="email"
                                Placeholder="e.g. john.doe@example.com"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                                ErrorMessage="Email is required." Display="None" ValidationGroup="InsertUser"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                                ErrorMessage="Invalid Email format."
                                ValidationExpression="^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$" Display="None" ValidationGroup="InsertUser">
                            </asp:RegularExpressionValidator>
                        </div>
                    </div>

                    <!-- Row 2: Phone / Password -->
                    <div class="row g-3 mt-1">
                        <div class="col-md-4">
                            <label class="form-label">Phone Number <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtPhoneNumber" runat="server" CssClass="form-control"
                                Placeholder="e.g. 98xxxxxxxx"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvPhone" runat="server" ControlToValidate="txtPhoneNumber"
                                ErrorMessage="Phone Number is required." Display="None" ValidationGroup="InsertUser"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">Password</label>
                            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control"
                                Placeholder="(leave blank to auto-generate)"></asp:TextBox>
                        </div>
                    </div>
                    <!-- Row 3: Add User button only (right aligned like Showtimes) -->
                    <div class="row g-3 mt-2">
                        <div class="col-md-12 d-flex justify-content-end">
                            <asp:Button ID="btnAddUser" runat="server" Text="Add User" CssClass="btn btn-success"
                                OnClick="btnAddUser_Click" ValidationGroup="InsertUser" />
                        </div>
                    </div>
                    <!-- Message Label for feedback -->
                    <asp:Label ID="lblMessage" runat="server" CssClass="mt-3 d-block font-weight-bold"></asp:Label>
                </div>
            </div>

            <!-- READ, UPDATE, DELETE: GridView to display and manage users -->
            <asp:GridView ID="gvUsers" runat="server" AutoGenerateColumns="False"
                CssClass="table table-striped table-bordered table-hover" DataKeyNames="USER_ID"
                OnRowEditing="gvUsers_RowEditing" OnRowCancelingEdit="gvUsers_RowCancelingEdit"
                OnRowUpdating="gvUsers_RowUpdating" OnRowDeleting="gvUsers_RowDeleting">
                <Columns>
                    <asp:BoundField DataField="USER_ID" HeaderText="User ID" ReadOnly="True" />
                    <asp:BoundField DataField="USERNAME" HeaderText="Username" />
                    <asp:BoundField DataField="USER_FULL_NAME" HeaderText="Full Name" />
                    <asp:BoundField DataField="EMAIL" HeaderText="Email" />
                    <asp:BoundField DataField="PHONE_NUMBER" HeaderText="Phone Number" />

                    <asp:CommandField ShowEditButton="True" ShowDeleteButton="True"
                        ControlStyle-CssClass="btn btn-sm btn-outline-dark m-1" />
                </Columns>
            </asp:GridView>
        </div>
    </asp:Content>