<%@ Page Title="Manage Showtimes" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Showtimes.aspx.cs" Inherits="CineKuma.Showtimes" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
        <div class="container mt-4">
            <h2>Manage Showtimes</h2>
            <hr />

            <!-- CREATE: Form to add a new Showtime -->
            <div class="card mb-4">
                <div class="card-header bg-primary text-white">Schedule New Showtime</div>
                <div class="card-body">
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="text-danger mb-3"
                        ValidationGroup="InsertShowtime" />
                    <!-- Row 1: Movie / Theater / Show Date (evenly spaced) -->
                    <div class="row g-3">
                        <!-- FK: Movie Dropdown -->
                        <div class="col-md-4">
                            <label class="form-label">Select Movie <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlMoviesInsert" runat="server" CssClass="form-select">
                            </asp:DropDownList>
                        </div>
                        <!-- FK: Theater/Hall Dropdown -->
                        <div class="col-md-4">
                            <label class="form-label">Select Theater/Hall <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlTheatersInsert" runat="server" CssClass="form-select">
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">Show Date <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtShowDate" runat="server" CssClass="form-control" TextMode="Date">
                            </asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvShowDate" runat="server" ControlToValidate="txtShowDate"
                                ErrorMessage="Show Date is required." Display="None" ValidationGroup="InsertShowtime"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <!-- Row 2: Start Time / Base Price (evenly spaced) -->
                    <div class="row g-3 mt-1">
                        <div class="col-md-4">
                            <label class="form-label">Start Time <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtStartTime" runat="server" CssClass="form-control" TextMode="Time">
                            </asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvStartTime" runat="server"
                                ControlToValidate="txtStartTime" ErrorMessage="Start Time is required." Display="None"
                                ValidationGroup="InsertShowtime">
                            </asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">Base Price <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtBasePrice" runat="server" CssClass="form-control" TextMode="Number">
                            </asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvBasePrice" runat="server"
                                ControlToValidate="txtBasePrice" ErrorMessage="Base Price is required." Display="None"
                                ValidationGroup="InsertShowtime">
                            </asp:RequiredFieldValidator>
                            <asp:RangeValidator ID="rngBasePrice" runat="server" ControlToValidate="txtBasePrice"
                                MinimumValue="0" MaximumValue="100000" Type="Double"
                                ErrorMessage="Base Price must be zero or greater." Display="None"
                                ValidationGroup="InsertShowtime"></asp:RangeValidator>
                        </div>
                    </div>
                    <!-- Row 3: Schedule button (right aligned like other pages) -->
                    <div class="row g-3 mt-2">
                        <div class="col-md-12 d-flex justify-content-end">
                            <asp:Button ID="btnAddShowtime" runat="server" Text="Schedule Show" CssClass="btn btn-success"
                                OnClick="btnAddShowtime_Click" ValidationGroup="InsertShowtime" />
                        </div>
                    </div>
                    <asp:Label ID="lblMessage" runat="server" CssClass="mt-3 d-block font-weight-bold"></asp:Label>
                </div>
            </div>

            <!-- READ, UPDATE, DELETE: GridView with Template Fields for Foreign Keys -->
            <asp:GridView ID="gvShowtimes" runat="server" AutoGenerateColumns="False"
                CssClass="table table-striped table-bordered table-hover" DataKeyNames="SHOWTIME_ID"
                OnRowEditing="gvShowtimes_RowEditing" OnRowCancelingEdit="gvShowtimes_RowCancelingEdit"
                OnRowUpdating="gvShowtimes_RowUpdating" OnRowDeleting="gvShowtimes_RowDeleting"
                OnRowDataBound="gvShowtimes_RowDataBound">
                <Columns>
                    <asp:BoundField DataField="SHOWTIME_ID" HeaderText="ID" ReadOnly="True" />

                    <asp:TemplateField HeaderText="Movie">
                        <ItemTemplate>
                            <asp:Label ID="lblMovieId" runat="server" Text='<%# Eval("MOVIE_ID") %>'></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlMoviesEdit" runat="server" CssClass="form-select">
                            </asp:DropDownList>
                            <asp:HiddenField ID="hdnMovieId" runat="server" Value='<%# Eval("MOVIE_ID") %>' />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Theater/Hall">
                        <ItemTemplate>
                            <asp:Label ID="lblTheaterId" runat="server" Text='<%# Eval("THEATER_ID") %>'></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlTheatersEdit" runat="server" CssClass="form-select">
                            </asp:DropDownList>
                            <asp:HiddenField ID="hdnTheaterId" runat="server" Value='<%# Eval("THEATER_ID") %>' />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:BoundField DataField="SHOW_DATE" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                    <asp:BoundField DataField="START_TIME" HeaderText="Start Time" />
                    <asp:BoundField DataField="BASE_PRICE" HeaderText="Base Price" DataFormatString="{0:F2}" />

                    <asp:CommandField ShowEditButton="True" ShowDeleteButton="True"
                        ControlStyle-CssClass="btn btn-sm btn-outline-dark m-1" />
                </Columns>
            </asp:GridView>
        </div>
    </asp:Content>