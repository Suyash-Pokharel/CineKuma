<%@ Page Title="Manage Movies" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Movies.aspx.cs" Inherits="CineKuma.Movies" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
        <div class="container mt-4">
            <h2>Manage Movies</h2>
            <hr />

            <!-- CREATE: Form to add a new Movie -->
            <div class="card mb-4">
                <div class="card-header bg-primary text-white">Add New Movie</div>
                <div class="card-body">
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="text-danger mb-3" ValidationGroup="InsertMovie" />

                    <!-- Row 1: Title / Duration / Language -->
                    <div class="row g-3">
                        <div class="col-md-4">
                            <label class="form-label">Movie Title <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtMovieTitle" runat="server" CssClass="form-control"
                                placeholder="e.g. Dune: Part Two"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvMovieTitle" runat="server"
                                ControlToValidate="txtMovieTitle" ErrorMessage="Movie Title is required."
                                Display="None" ValidationGroup="InsertMovie"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">Duration (Min) <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtDuration" runat="server" CssClass="form-control" TextMode="Number"
                                placeholder="e.g. 166"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvDuration" runat="server" ControlToValidate="txtDuration"
                                ErrorMessage="Duration is required." Display="None" ValidationGroup="InsertMovie"></asp:RequiredFieldValidator>
                            <asp:RangeValidator ID="rngDuration" runat="server" ControlToValidate="txtDuration"
                                MinimumValue="1" MaximumValue="1000" Type="Integer"
                                ErrorMessage="Duration must be a positive number." Display="None" ValidationGroup="InsertMovie"></asp:RangeValidator>
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">Language <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtLanguage" runat="server" CssClass="form-control"
                                placeholder="e.g. English"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvLanguage" runat="server" ControlToValidate="txtLanguage"
                                ErrorMessage="Language is required." Display="None" ValidationGroup="InsertMovie"></asp:RequiredFieldValidator>
                        </div>

                    </div>

                    <!-- Row 2: Genre / Release Date -->
                    <div class="row g-3 mt-1">
                        <div class="col-md-4">
                            <label class="form-label">Genre <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtGenre" runat="server" CssClass="form-control" placeholder="e.g. Sci-Fi">
                            </asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvGenre" runat="server" ControlToValidate="txtGenre"
                                ErrorMessage="Genre is required." Display="None" ValidationGroup="InsertMovie"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">Release Date <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtReleaseDate" runat="server" CssClass="form-control" TextMode="Date">
                            </asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvReleaseDate" runat="server"
                                ControlToValidate="txtReleaseDate" ErrorMessage="Release Date is required."
                                Display="None" ValidationGroup="InsertMovie"></asp:RequiredFieldValidator>
                        </div>
                    </div>

                    <!-- Row 3: Add Movie button only (right aligned like Showtimes) -->
                    <div class="row g-3 mt-2">
                        <div class="col-md-12 d-flex justify-content-end">
                            <asp:Button ID="btnAddMovie" runat="server" Text="Add Movie"
                                CssClass="btn btn-success" OnClick="btnAddMovie_Click" ValidationGroup="InsertMovie" />
                        </div>
                    </div>
                    <!-- Message Label for feedback -->
                    <asp:Label ID="lblMessage" runat="server" CssClass="mt-3 d-block font-weight-bold"></asp:Label>
                </div>
            </div>

            <!-- READ, UPDATE, DELETE: GridView to display and manage movies -->
            <asp:GridView ID="gvMovies" runat="server" AutoGenerateColumns="False"
                CssClass="table table-striped table-bordered table-hover" DataKeyNames="MOVIE_ID"
                OnRowEditing="gvMovies_RowEditing" OnRowCancelingEdit="gvMovies_RowCancelingEdit"
                OnRowUpdating="gvMovies_RowUpdating" OnRowDeleting="gvMovies_RowDeleting">
                <Columns>
                    <asp:BoundField DataField="MOVIE_ID" HeaderText="Movie ID" ReadOnly="True" />
                    <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Title" />
                    <asp:BoundField DataField="DURATION_MINUTES" HeaderText="Duration" />
                    <asp:BoundField DataField="LANGUAGE" HeaderText="Language" />
                    <asp:BoundField DataField="GENRE" HeaderText="Genre" />
                    <asp:BoundField DataField="RELEASE_DATE" HeaderText="Release Date"
                        DataFormatString="{0:yyyy-MM-dd}" />

                    <asp:CommandField ShowEditButton="True" ShowDeleteButton="True"
                        ControlStyle-CssClass="btn btn-sm btn-outline-dark m-1" />
                </Columns>
            </asp:GridView>
        </div>
    </asp:Content>