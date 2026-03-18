<%@ Page Title="Theater Schedule" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TheaterMovieSchedule.aspx.cs" Inherits="CineKuma.TheaterMovieSchedule" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <div class="d-flex justify-content-between align-items-center">
            <h2>Theater Movie Schedule</h2>
            <asp:HyperLink runat="server" NavigateUrl="~/Default.aspx" CssClass="btn btn-outline-secondary btn-sm">Back to Dashboard</asp:HyperLink>
        </div>
        <hr />

        <!-- SELECTION AREA: Choose a Theater -->
        <div class="card mb-4 border-0 shadow-sm">
            <div class="card-body bg-light">
                <div class="row align-items-center">
                    <div class="col-md-4">
                        <label class="form-label fw-bold">Select a Theater / Hall:</label>
                        <asp:DropDownList ID="ddlTheaters" runat="server" CssClass="form-select" 
                            AutoPostBack="true" OnSelectedIndexChanged="ddlTheaters_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-8 pt-4">
                        <p class="text-muted mb-0">Select a theater from the list to view its full movie schedule and timings.</p>
                    </div>
                </div>
            </div>
        </div>

        <!-- RESULTS AREA: The Schedule Grid -->
        <div class="card shadow-sm">
            <div class="card-header bg-dark text-white">
                <h5 class="mb-0">Scheduled Movies</h5>
            </div>
            <div class="card-body">
                <asp:Label ID="lblNoData" runat="server" CssClass="text-danger fw-bold" Visible="false" Text="No movies scheduled for this theater yet."></asp:Label>
                
                <asp:GridView ID="gvSchedule" runat="server" AutoGenerateColumns="False" 
                    CssClass="table table-hover mb-0" GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Movie Title" HeaderStyle-CssClass="text-primary" />
                        <asp:BoundField DataField="LANGUAGE" HeaderText="Language" />
                        <asp:BoundField DataField="GENRE" HeaderText="Genre" />
                        <asp:BoundField DataField="SHOW_DATE" HeaderText="Date" DataFormatString="{0:D}" />
                        <asp:TemplateField HeaderText="Start Time">
                            <ItemTemplate>
                                <span class="badge bg-info text-dark">
                                    <%# Eval("START_TIME") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <HeaderStyle CssClass="table-light" />
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>
