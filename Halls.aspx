<%@ Page Title="Manage Halls" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Halls.aspx.cs" Inherits="CineKuma.Halls" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
        <div class="container mt-4">
            <h2>Manage Halls</h2>
            <hr />

            <!-- CREATE: Form to add a new Hall and its seating layout -->
            <div class="card mb-4">
                <div class="card-header bg-primary text-white">Add New Hall</div>
                <div class="card-body">
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="text-danger mb-3" ValidationGroup="InsertHall" />
                    <!-- Row 1: Hall fields (evenly spaced) -->
                    <div class="row g-3">
                        <div class="col-md-3">
                            <label class="form-label">Theater <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlTheaters" runat="server" CssClass="form-select"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvTheater" runat="server" ControlToValidate="ddlTheaters"
                                InitialValue="" ErrorMessage="Theater is required." Display="None" ValidationGroup="InsertHall">
                            </asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Hall Name <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtHallName" runat="server" CssClass="form-control"
                                Placeholder="e.g. Hall 1"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvHallName" runat="server" ControlToValidate="txtHallName"
                                ErrorMessage="Hall Name is required." Display="None" ValidationGroup="InsertHall"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Seat Rows (A, B, C...) <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtSeatRows" runat="server" CssClass="form-control" TextMode="Number"
                                Placeholder="e.g. 10"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvSeatRows" runat="server"
                                ControlToValidate="txtSeatRows" ErrorMessage="Seat rows are required."
                                Display="None" ValidationGroup="InsertHall"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Seat Columns (1, 2, 3...) <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtSeatColumns" runat="server" CssClass="form-control" TextMode="Number"
                                Placeholder="e.g. 15"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvSeatColumns" runat="server"
                                ControlToValidate="txtSeatColumns" ErrorMessage="Seat columns are required."
                                Display="None" ValidationGroup="InsertHall"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <!-- Row 2: Add Hall button only (right aligned like Showtimes) -->
                    <div class="row g-3 mt-2">
                        <div class="col-md-12 d-flex justify-content-end">
                            <asp:Button ID="btnAddHall" runat="server" Text="Add Hall" CssClass="btn btn-success"
                                OnClick="btnAddHall_Click" ValidationGroup="InsertHall" />
                        </div>
                    </div>
                </div>
                <asp:Label ID="lblMessage" runat="server" CssClass="mt-3 d-block font-weight-bold"></asp:Label>
            </div>

            <!-- READ, UPDATE, DELETE: GridView to display and manage halls -->
            <asp:GridView ID="gvHalls" runat="server" AutoGenerateColumns="False"
                CssClass="table table-striped table-bordered table-hover" DataKeyNames="HALL_ID"
                OnRowEditing="gvHalls_RowEditing" OnRowCancelingEdit="gvHalls_RowCancelingEdit"
                OnRowUpdating="gvHalls_RowUpdating" OnRowDeleting="gvHalls_RowDeleting">
                <Columns>
                    <asp:BoundField DataField="HALL_ID" HeaderText="Hall ID" ReadOnly="True" />
                    <asp:BoundField DataField="THEATER_NAME" HeaderText="Theater" ReadOnly="True" />
                    <asp:BoundField DataField="HALL_NAME" HeaderText="Hall Name" />
                    <asp:BoundField DataField="HALL_CAPACITY" HeaderText="Capacity" ReadOnly="True" />

                    <asp:CommandField ShowEditButton="True" ShowDeleteButton="True"
                        ControlStyle-CssClass="btn btn-sm btn-outline-dark m-1" />
                </Columns>
            </asp:GridView>
        </div>
    </asp:Content>