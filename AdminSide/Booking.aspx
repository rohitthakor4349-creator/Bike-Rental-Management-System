<%@ Page Title="" Language="C#" MasterPageFile="~/AdminSide/AdminSide.master" AutoEventWireup="true"
    CodeFile="Booking.aspx.cs" Inherits="AdminSide_Booking" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    </asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" Runat="Server">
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
                                <h4 class="card-title">Booking Info</h4>
                                <div class="float-end">
                                     <label>DateWiseBooking</label>
                                     <input type="Date"  name="date" id="txtDate" />
                                      <label>MonthWiseBooking</label>
                                     <input type="Month" name="Month" id="txtMonth" />
                                       <label>YearWiseBooking</label>
                                     <input type="Year" name="Year" id="txtYear" />
                                </div>
                               
                            </div>
                            <div class="card-body">
                                <div class="table-responsive">
                                    <table id="basic-datatables" class="display table table-striped table-hover">
                                        <thead>
                                            <tr>
                                                <th>BookingId</th>
                                                <th>UserName</th>
                                                <th>BookingNo</th>
                                                <th>VehicleName</th>
                                                <th>Pickdate</th>
                                                <th>EndDate</th>
                                                <th>TotalDays</th>
                                                <th>paymentMethod</th>
                                                <th>TotalRant</th>
                                                <th>IdProofimg</th>
                                                <th>BookingStatus</th>
                                                <th>EntryDate</th>
                                                <th>Cancle</th>
                                                <th>delete</th>
                                                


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
    <asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceJavaScript" Runat="Server">
        <script src="../JS/jquery-3.7.1.min.js"></script>
        <script src="AjaxCall/Booking.js"></script>
       
        <script>
            window.onload = function () {
                FillGridView();
            }
        </script>

        
    </asp:Content>