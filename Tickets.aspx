<%@ Page Title="Manage Tickets" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Tickets.aspx.cs" Inherits="CineKuma.Tickets" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
        <div class="container mt-4">
            <h2>Manage Tickets</h2>
            <hr />

            <!-- CREATE: Form to issue a new Ticket -->
            <div class="card mb-4">
                <div class="card-header bg-primary text-white">Issue New Ticket</div>
                <div class="card-body">
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="text-danger mb-3" ValidationGroup="InsertTicket" />
                    <!-- Row 1: User / Movie / Theater / Time (evenly spaced) -->
                    <div class="row g-3">
                        <div class="col-md-3">
                            <label class="form-label">User <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlUsersInsert" runat="server" CssClass="form-select">
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Movie <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlMoviesInsert" runat="server" CssClass="form-select"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlMoviesInsert_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Theater / Hall <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlTheatersInsert" runat="server" CssClass="form-select"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlTheatersInsert_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Show Time <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlShowtimesInsert" runat="server" CssClass="form-select"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlShowtimesInsert_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <!-- Row 2: Seats Available / Seat Row & Column / Price (Price fixed from Showtimes) -->
                    <div class="row g-3 mt-1">
                        <div class="col-md-3">
                            <label class="form-label">Seats Available</label>
                            <asp:Label ID="lblAvailableSeats" runat="server" CssClass="form-control-plaintext fw-bold"></asp:Label>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Seat Row <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlSeatRow" runat="server" CssClass="form-select"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlSeatRow_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvSeatRow" runat="server" ControlToValidate="ddlSeatRow"
                                InitialValue="" ErrorMessage="Seat row is required." Display="None" ValidationGroup="InsertTicket"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Seat Column <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlSeatColumn" runat="server" CssClass="form-select">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvSeatColumn" runat="server" ControlToValidate="ddlSeatColumn"
                                InitialValue="" ErrorMessage="Seat column is required." Display="None" ValidationGroup="InsertTicket"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Price <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control" Placeholder="e.g. 350" ReadOnly="true">
                            </asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvPrice" runat="server" ControlToValidate="txtPrice"
                                ErrorMessage="Price is required." Display="None" ValidationGroup="InsertTicket"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revPrice" runat="server" ControlToValidate="txtPrice"
                                ErrorMessage="Invalid Price." ValidationExpression="^\d+(\.\d{1,2})?$" Display="None" ValidationGroup="InsertTicket">
                            </asp:RegularExpressionValidator>
                        </div>
                    </div>
                    <!-- Row 3: Add Ticket button (right aligned) -->
                    <div class="row g-3 mt-2">
                        <div class="col-md-12 d-flex justify-content-end">
                            <asp:Button ID="btnAddTicket" runat="server" Text="Add Ticket" CssClass="btn btn-success"
                                OnClick="btnAddTicket_Click" ValidationGroup="InsertTicket" />
                        </div>
                    </div>
                    <!-- Message Label for feedback -->
                    <asp:Label ID="lblMessage" runat="server" CssClass="mt-3 d-block font-weight-bold"></asp:Label>
                </div>
            </div>

            <!-- READ, UPDATE, DELETE: GridView with Template Fields -->
                    <asp:GridView ID="gvTickets" runat="server" AutoGenerateColumns="False"
                CssClass="table table-striped table-bordered table-hover" DataKeyNames="TICKET_ID"
                OnRowEditing="gvTickets_RowEditing" OnRowCancelingEdit="gvTickets_RowCancelingEdit"
                OnRowUpdating="gvTickets_RowUpdating" OnRowDeleting="gvTickets_RowDeleting"
                OnRowDataBound="gvTickets_RowDataBound">
                <Columns>
                    <asp:BoundField DataField="TICKET_ID" HeaderText="Ticket ID" ReadOnly="True" />

                    <asp:TemplateField HeaderText="User">
                        <ItemTemplate>
                            <asp:Label ID="lblUserId" runat="server" Text='<%# Eval("USER_DISPLAY") %>'></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlUsersEdit" runat="server" CssClass="form-select">
                            </asp:DropDownList>
                            <asp:HiddenField ID="hdnUserId" runat="server" Value='<%# Eval("USER_ID") %>' />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Showtime ID">
                        <ItemTemplate>
                            <asp:Label ID="lblShowtimeId" runat="server" Text='<%# Eval("SHOWTIME_ID") %>'></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlShowtimesEdit" runat="server" CssClass="form-select">
                            </asp:DropDownList>
                            <asp:HiddenField ID="hdnShowtimeId" runat="server" Value='<%# Eval("SHOWTIME_ID") %>' />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:BoundField DataField="SEAT_NUMBER" HeaderText="Seat Number" />
                    <asp:BoundField DataField="PRICE" HeaderText="Price" ReadOnly="True" />

                    <asp:CommandField ShowEditButton="True" ShowDeleteButton="True"
                        ControlStyle-CssClass="btn btn-sm btn-outline-dark m-1" />
                </Columns>
            </asp:GridView>
        </div>
    </asp:Content>