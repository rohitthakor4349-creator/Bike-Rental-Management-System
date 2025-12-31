<%@ Page Title="" Language="C#" MasterPageFile="~/AdminSide/AdminSide.master" AutoEventWireup="true" CodeFile="PostVehicles.aspx.cs" Inherits="AdminSide_Vehicles" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" runat="Server">
    <div class="container">
        <div class="page-inner">
            <div class="page-header">
                <h3 class="fw-bold mb-3">DataTables</h3>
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
                        <a href="#">Datatables Vehicles</a>
                    </li>
                </ul>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <div class="card">
                        <div class="card-header">
                            <h4 class="card-title">Post Vehicles Data</h4>
                           <asp:HyperLink ID="HyperLink1" NavigateUrl="~/AdminSide/PostVehiclesForm.aspx" CssClass="fs-6 btnadd text-center btn  btn-primary text-light float-end " runat="server">+Add</asp:HyperLink>

                        </div>
                        <div class="card-body">
                            <div class="table-responsive">
                                <table
                                    id="basic-datatables"
                                    class="display table table-striped table-hover">
                                    <thead>
                                        <tr>
                                            <th>Id</th>
                                            <th>VehicleTitle</th>
                                            <th>VehicleType</th>
                                            <th>SubVehcleType</th>
                                            <th>Brand</th>
                                            <th>PerdayPrice</th>
                                            <th>FuelType</th>
                                            <th>VehicleOverView</th>
                                            <th>ModelYear</th>
                                            <th>SeatingCapacity</th>
                                            <th>Image1</th>
                                            <th>Image2</th>
                                            <th>Image3</th>
                                            <th>Image4</th>
                                            <th>Image5</th>
                                            <th>Accessories</th>
                                            <th>Status</th>
                                            <th>EntryDate</th>

                                        </tr>
                                    </thead>
                                   
                                    <tbody id="TblData">
                                        
                                     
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
    <script type="text/javascript" src="JS/jquery-3.7.1.min.js"></script>
    <script type="text/javascript" src="AjaxCall/PostVehicle.js"></script>
    <script type="text/javascript">
        FillGridView(); 
    </script>
</asp:Content>

