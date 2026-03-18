<%@ Page Title="Manage Theaters & Halls" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Theaters.aspx.cs" Inherits="CineKuma.Theaters" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
        <div class="container mt-4">
            <h2>Manage Theaters & Halls</h2>
            <hr />

            <!-- CREATE: Form to add a new Theater -->
            <div class="card mb-4">
                <div class="card-header bg-primary text-white">Add New Theater</div>
                <div class="card-body">
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="text-danger mb-3" ValidationGroup="InsertTheater" />
                    <!-- Row 1: Theater fields (evenly spaced) -->
                    <div class="row g-3">
                        <div class="col-md-4">
                            <label class="form-label">Theater Name <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtTheaterName" runat="server" CssClass="form-control"
                                Placeholder="e.g. QFX Cinemas"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvTheaterName" runat="server"
                                ControlToValidate="txtTheaterName" ErrorMessage="Theater Name is required."
                                Display="None" ValidationGroup="InsertTheater"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">Theater City <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtCity" runat="server" CssClass="form-control"
                                Placeholder="e.g. Kathmandu">
                            </asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvCity" runat="server" ControlToValidate="txtCity"
                                ErrorMessage="Theater City is required." Display="None" ValidationGroup="InsertTheater"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">Theater Address <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtHallName" runat="server" CssClass="form-control"
                                Placeholder="e.g. Durbar Marg, Kathmandu">
                            </asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvHallName" runat="server" ControlToValidate="txtHallName"
                                ErrorMessage="Theater Address is required." Display="None" ValidationGroup="InsertTheater"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <!-- Row 2: Add Theater button only (right aligned like Showtimes) -->
                    <div class="row g-3 mt-2">
                        <div class="col-md-12 d-flex justify-content-end">
                            <asp:Button ID="btnAddTheater" runat="server" Text="Add Theater"
                                CssClass="btn btn-success" OnClick="btnAddTheater_Click" ValidationGroup="InsertTheater" />
                        </div>
                    </div>
                </div>
                <!-- Message Label for Success/Error feedback -->
                <asp:Label ID="lblMessage" runat="server" CssClass="mt-3 d-block font-weight-bold"></asp:Label>
            </div>
        </div>

        <!-- READ, UPDATE, DELETE: GridView to display and manage data -->
        <asp:GridView ID="gvTheaters" runat="server" AutoGenerateColumns="False"
            CssClass="table table-striped table-bordered table-hover" DataKeyNames="THEATER_ID"
            OnRowEditing="gvTheaters_RowEditing" OnRowCancelingEdit="gvTheaters_RowCancelingEdit"
            OnRowUpdating="gvTheaters_RowUpdating" OnRowDeleting="gvTheaters_RowDeleting">
            <Columns>
                <asp:BoundField DataField="THEATER_ID" HeaderText="Theater ID" ReadOnly="True" />
                <asp:BoundField DataField="THEATER_NAME" HeaderText="Theater Name" />
                <asp:BoundField DataField="THEATER_CITY" HeaderText="Theater City" />
                <asp:BoundField DataField="THEATER_ADDRESS" HeaderText="Theater Address" />

                <asp:CommandField ShowEditButton="True" ShowDeleteButton="True"
                    ControlStyle-CssClass="btn btn-sm btn-outline-dark m-1" />
            </Columns>
        </asp:GridView>
        </div>
    </asp:Content>