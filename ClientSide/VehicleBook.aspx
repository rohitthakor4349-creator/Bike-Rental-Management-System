<%@ Page Title="" Language="C#" MasterPageFile="~/ClientSide/ClientMasterPage.master" AutoEventWireup="true"
    CodeFile="VehicleBook.aspx.cs" Inherits="ClientSide_VehicleBook" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    </asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" runat="Server">

        <div class="breadcrumb-area pt-200 pb-130" style="background-image: url(assets/img/banner/banner-4.jpg)">
            <div class="container-fluid">
                <div class="breadcrumb-content text-center">
                    <h2>VehicleBookNow</h2>
                    <ul>
                        <li>
                            <a href="#">home</a>
                        </li>
                        <li>Book now</li>
                    </ul>
                </div>
            </div>
        </div>
        <div class="container">        
            <div class="row d-flex justify-content-center">
                <div class="col-8">
                    <div class="card mt-80 mb-100 shadow-lg p-3 mb-5 bg-body-tertiary rounded">
                        <div class="card-body">
                            <div class="mb-3 row">
                                <label for="staticEmail" class="col-sm-2 col-form-label">Pick Date</label>
                                <div class="col-sm-10">
                                    <input type="Date" onchange="PickDateTxt()" class="form-control" id="TxtPickDate">
                                </div>
                            </div>
                            <div class="mb-3 row">
                                <label for="staticEmail" class="col-sm-2 col-form-label">End Date</label>
                                <div class="col-sm-10">
                                    <input type="Date" onchange="PickDateTxt()" class="form-control" id="TxtEndDate">
                                </div>
                            </div>
                            <div class="mb-3 row">
                                <label for="inputPassword" class="col-sm-2 col-form-label">Total Day</label>
                                <div class="col-sm-10">
                                    <input type="text" class="form-control" id="TxtTotalDay" disabled>
                                </div>
                            </div>
                            <div class="mb-3 row">
                                <label for="inputPassword" class="col-sm-2 col-form-label">Day Per Price</label>
                                <div class="col-sm-10">
                                    <input type="text" class="form-control" id="DayPerPrice" disabled>
                                </div>
                            </div>
                            <div class="mb-3 row">
                                <label for="staticEmail" class="col-sm-2 col-form-label">Payment Method</label>

                                <div class="col-sm-10">
                                    <select class="form-select" id="DropPayment" aria-label="Default select example">
                                        <option selected>Select Payment</option>
                                        <option value="Cash">Cash</option>
                                        <option value="Online">Online</option>
                                    </select>
                                </div>
                            </div>
                            <div class="mb-3 row">
                                <label for="staticEmail" class="col-sm-2 col-form-label">Total Rent</label>
                                <div class="col-sm-10">
                                    <input type="text" class="form-control" id="TxtTotalRent" disabled>
                                </div>
                            </div>
                            <div class="mb-3 row">
                                <label for="staticEmail" class="col-sm-2 col-form-label ">ID Proof Image</label>
                                <div class="col-sm-8">
                                    <input type="file" class="form-control mb-2" id="FileUploadIdProofImage">
                                </div>
                                <div class="col-sm-2">
                                    <img src="" alt="" width="100%" height="100%">
                                </div>
                            </div>
                            <div class="mb-3 row">
                                <label for="staticEmail" class="col-sm-2 col-form-label">Booking Status</label>

                                <div class="col-sm-10">
                                    <input type="text" id="TxtBookingStatus" class="form-control mb-2" value="Pending"
                                        disabled />
                                </div>
                            </div>
                        </div>
                        <div class="mb-3 row">

                            <input type="button" class="btn btn-primary rounded-pill" id="btnBook"
                                onclick="btnBooking()" value="BookingNow">
                        </div>
                    </div>

                </div>
            </div>

        </div>
    </asp:Content>
    <asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceJavaScript" runat="Server">
        <script src="../JS/jquery-3.7.1.min.js"></script>
        <script src="ClientAjaxCall/Booking.js"></script>
        <script>
            $(function () {
                var dtToday = new Date();

                var month = dtToday.getMonth() + 1;
                var day = dtToday.getDate();
                var year = dtToday.getFullYear();
                if (month < 10)
                    month = '0' + month.toString();
                if (day < 10)
                    day = '0' + day.toString();

                var minDate = year + '-' + month + '-' + day;

                $('#TxtEndDate').attr('min', minDate);
                $('#TxtPickDate').attr('min', minDate);
            });
            window.onload = function () {

                if (sessionStorage.getItem("User") == null) {

                    window.location.href = "Login.aspx";
                }

            }
            if (sessionStorage.getItem("User") == true) {

                var UserId = sessionStorage.getItem("User").toString();

                var Qs = new URLSearchParams(window.location.search);
                var id = Qs.get("PostveId");
                if (Qs.has("PostveId") == true) {

                    function PickDateTxt() {
                        let start = document.getElementById("TxtPickDate").value;
                        let end = document.getElementById("TxtEndDate").value;
                        let pricePerDay = parseFloat(document.getElementById("DayPerPrice").value) || 0;

                        if (start && end) {
                            let startDate = new Date(start);
                            let endDate = new Date(end);


                            let diffTime = endDate - startDate;


                            let diffDays = diffTime / (1000 * 60 * 60 * 24);


                            let totalDays = diffDays + 1;

                            if (totalDays > 0) {
                                document.getElementById("TxtTotalDay").value = totalDays;
                                document.getElementById("TxtTotalRent").value = (totalDays * pricePerDay).toFixed(2);

                            } else {
                                document.getElementById("TxtTotalDay").value = "";
                                document.getElementById("TxtTotalRent").value = "";
                            }
                        }
                    }
                    PostVehicleData(id);
                    var d = new Date();

                    var BookingNo =
                        ("00" + parseInt(d.getMonth() + 1)).slice(-2) +
                        ("00" + d.getDate()).slice(-2) +
                        d.getFullYear() +
                        ("00" + d.getHours()).slice(-2) +
                        ("00" + d.getMinutes()).slice(-2) +
                        ("00" + d.getSeconds()).slice(-2) +
                        ("00" + d.getMilliseconds()).slice(-2);

                    console.log(BookingNo);

                    function btnBooking() {

                        if (btnBook.value == "BookingNow") {


                            AddBooking(UserId, BookingNo, id);
                        }
                    }

                }
                else {
                    window.location.href = "Shop.aspx";
                }
            }
            else {
                window.location.href = "Login.aspx";
            }
        </script>
    </asp:Content>