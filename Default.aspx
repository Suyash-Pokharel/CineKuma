<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Default.aspx.cs" Inherits="CineKuma.Default" %>

    <asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
        <div class="text-center py-5">
            <h1 class="display-4 fw-bold text-primary">CineKuma Management Dashboard</h1>
            <p class="lead">Welcome! Monitor your cinema at a glance and jump into detailed management pages when
                needed.</p>
            <hr class="my-4" />
        </div>

        <!-- High-level metrics -->
        <div class="row text-center mb-4">
            <div class="col-md-3 mb-3">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body">
                        <h5 class="card-title">🎬 Movies</h5>
                        <p class="display-6 mb-1">
                            <asp:Label ID="lblMovieCount" runat="server" Text="-" />
                        </p>
                        <p class="text-muted mb-2">Total movies in library</p>
                        <a href="Movies.aspx" class="btn btn-outline-primary btn-sm">Manage Movies</a>
                    </div>
                </div>
            </div>
            <div class="col-md-3 mb-3">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body">
                        <h5 class="card-title">🏛️ Theaters / Halls</h5>
                        <p class="display-6 mb-1">
                            <asp:Label ID="lblTheaterCount" runat="server" Text="-" /> /
                            <asp:Label ID="lblHallCount" runat="server" Text="-" />
                        </p>
                        <p class="text-muted mb-2">Active theaters and halls</p>
                        <a href="Theaters.aspx" class="btn btn-outline-primary btn-sm">Manage Theaters</a>
                        <a href="Halls.aspx" class="btn btn-outline-secondary btn-sm ms-1">Manage Halls</a>
                    </div>
                </div>
            </div>
            <div class="col-md-3 mb-3">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body">
                        <h5 class="card-title">🕒 Showtimes</h5>
                        <p class="display-6 mb-1">
                            <asp:Label ID="lblUpcomingShowtimes" runat="server" Text="-" />
                        </p>
                        <p class="text-muted mb-2">Total showtimes in database</p>
                        <a href="Showtimes.aspx" class="btn btn-outline-primary btn-sm">Manage Showtimes</a>
                    </div>
                </div>
            </div>
            <div class="col-md-3 mb-3">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body">
                        <h5 class="card-title">🎟️ Tickets / Users</h5>
                        <p class="display-6 mb-1">
                            <asp:Label ID="lblTicketsToday" runat="server" Text="-" />
                        </p>
                        <p class="text-muted mb-2">Total tickets sold •
                            <asp:Label ID="lblUserCount" runat="server" Text="-" /> users
                        </p>
                        <a href="Tickets.aspx" class="btn btn-outline-primary btn-sm">Manage Tickets</a>
                        <a href="Users.aspx" class="btn btn-outline-secondary btn-sm ms-1">Manage Users</a>
                    </div>
                </div>
            </div>
        </div>

        <!-- Tables: Upcoming showtimes & recent tickets -->
        <div class="row">
            <div class="col-md-6 mb-4">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-header bg-light fw-bold">Next 5 Upcoming Showtimes</div>
                    <div class="card-body p-0">
                        <asp:GridView ID="gvUpcomingShowtimes" runat="server" AutoGenerateColumns="False"
                            CssClass="table table-striped table-bordered mb-0"
                            EmptyDataText="No upcoming showtimes found.">
                            <Columns>
                                <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Movie" />
                                <asp:BoundField DataField="THEATER_NAME" HeaderText="Theater" />
                                <asp:BoundField DataField="HALL_NAME" HeaderText="Hall" />
                                <asp:BoundField DataField="SHOWTIME" HeaderText="Date & Time" />
                                <asp:BoundField DataField="BASE_PRICE" HeaderText="Base Price"
                                    DataFormatString="{0:F2}" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
            <div class="col-md-6 mb-4">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-header bg-light fw-bold">Last 5 Tickets Sold</div>
                    <div class="card-body p-0">
                        <asp:GridView ID="gvRecentTickets" runat="server" AutoGenerateColumns="False"
                            CssClass="table table-striped table-bordered mb-0" EmptyDataText="No tickets sold yet.">
                            <Columns>
                                <asp:BoundField DataField="TICKET_ID" HeaderText="Ticket" />
                                <asp:BoundField DataField="USER_DISPLAY" HeaderText="User" />
                                <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Movie" />
                                <asp:BoundField DataField="SHOWTIME" HeaderText="Showtime" />
                                <asp:BoundField DataField="PRICE_PAID" HeaderText="Price" DataFormatString="{0:F2}" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </asp:Content>