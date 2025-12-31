<%@ Page Title="" Language="C#" MasterPageFile="~/AdminSide/AdminSide.master" AutoEventWireup="true"
    CodeFile="VehicleType.aspx.cs" Inherits="AdminSide_VehicleType" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    </asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" runat="Server">
        <div class="container">
            <div class="page-inner">
                <div class="page-header">
                    <h3 class="fw-bold mb-3">DataTables.Net</h3>
                    <ul class="breadcrumbs mb-3">
                        <li class="nav-home">
                            <a href="#">
                                <i class="icon-home"></i>
                            </a>
                        </li>
                        <li class="separator">
                            <i class="icon-arrow-right"></i>
                        </li>
                        <li class="nav-item">
                            <a href="#">Tables</a>
                        </li>
                        <li class="separator">
                            <i class="icon-arrow-right"></i>
                        </li>
                        <li class="nav-item">
                            <a href="#">Datatables</a>
                        </li>
                    </ul>
                </div>
                <div class="row">
                    <div class="col-md-12">
                        <div class="card">
                            <div class="card-header">
                                <h4 class="card-title">Vehicles Data</h4>
                                <asp:HyperLink ID="HyperLink1" NavigateUrl="~/AdminSide/VehicleTypeForn.aspx"
                                    CssClass="fs-6 btnadd text-center btn  btn-primary text-light float-end "
                                    runat="server">+Add</asp:HyperLink>

                            </div>
                            <div class="card-body">
                                <div class="table-responsive">
                                    <table id="basic-datatables" class="display table table-striped table-hover">
                                        <thead>
                                            <tr>
                                                <th>Id</th>
                                                <th>vehicleTypeName</th>
                                                <th>Status</th>
                                                <th>EntryDate</th>
                                                <th>Edit</th>

                                            </tr>
                                        </thead>

                                        <tbody id="TBlData">
                                           
                                        </tbody>
                                    </table>
                                </div>      
                            </div>
                        </div>
                    </div>


                </div>
            </div>
        </div>

    </asp:Content>
    <asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceJavaScript" runat="Server">
        <script src="JS/jquery-3.7.1.min.js"></script>
        <script src="AjaxCall/VehicleType.js"></script>
        <script>
            
            FillGridView();


        </script>
    </asp:Content>