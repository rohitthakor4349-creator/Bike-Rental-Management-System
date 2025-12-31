<%@ Page Title="" Language="C#" MasterPageFile="~/AdminSide/AdminSide.master" AutoEventWireup="true"
    CodeFile="PostVehiclesForm.aspx.cs" Inherits="AdminSide_VehiclesPost" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    </asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" runat="Server">
        <div class="container">
            <div class="row d-flex justify-content-center">
                <div class="col-md-10">
                    <div class="card my-5">
                        <div class="card-header bg-body-secondary">
                            <h4 class="card-title">Post a Vehicles</h4>
                        <asp:HyperLink ID="HyperLink1" NavigateUrl="~/AdminSide/PostVehicles.aspx" CssClass="fs-6 btnadd text-center btn  btn-primary text-light float-end " runat="server"><--Back</asp:HyperLink>

                        </div>
                        <div class="card-body">

                            <div class="row g-3">
                                <div class="col-md-6">
                                    <label class="form-label">Vehicles Title</label>
                                    <input type="text" class="form-control" id="txtVehicles">
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label">Brand</label>
                                    <select id="DropBrand" class="form-select">
                                        <option value="0">Choose...</option>

                                    </select>
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label">VehicleType</label>
                                    <select id="DropVehicleType" class="form-select">
                                        <option selected>Choose...</option>

                                    </select>
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label">SubVehicleType</label>
                                    <select id="DropSubVehicleType" class="form-select">
                                        <option selected>Choose...</option>

                                    </select>
                                </div>

                                <div class="col-12">
                                    <label class="form-label">Vehicles Overview</label>
                                    <textarea class="form-control" id="txtVehiclesOverview" name="vehicalorcview"
                                        rows="3" required=""></textarea>
                                </div>

                                <div class="col-md-6">
                                    <label class="form-label">Price Per Day(in INR)*</label>
                                    <input type="text" class="form-control" id="txtPrice">
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label">Select Fuel Type*</label>
                                    <select id="DropFuelType" class="form-select">
                                        <option selected>Choose...</option>
                                        <option>...</option>
                                    </select>
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label">Model Year</label>
                                    <input type="text" class="form-control" id="txtModelYear">
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label">Seating Capacity</label>
                                    <input type="text" class="form-control" id="txtSeatingCapacity">
                                </div>

                                <div class="col-md-6">
                                    <label class="form-label">Status</label>
                                    <select id="DropStatus" class="form-select">
                                        <option selected>Choose...</option>
                                        <option value="Active">Active</option>
                                        <option value="DeActive">DeActive</option>


                                    </select>
                                </div>

                                <div class="col-md-12">
                                    <h4>
                                        <b>Upload Images</b>
                                    </h4>
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label">Image 1</label>
                                    <input type="file" name="image1" id="image1">

                                </div>
                                <div class="col-md-6">
                                    <input type="image" id="img1" height="100px" width="100px">
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label">Image 2</label>
                                    <input type="file" id="image2">
                                </div>
                                <div class="col-md-6">
                                    <input type="image" id="img2" height="100px" width="100px">
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label">Image 2</label>
                                    <input type="file" id="image3">
                                </div>
                                <div class="col-md-6">
                                    <input type="image" id="img3" height="100px" width="100px">
                                </div>
                                <div class="col-md-6">

                                    <label class="form-label">Image 4</label>
                                    <input type="file" id="image4">
                                </div>
                                <div class="col-md-6">
                                    <input type="image" id="img4" height="100px" width="100px">
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label">Image 5</label>
                                    <input type="file" id="image5">
                                </div>
                                <div class="col-md-6">
                                    <input type="image" id="img5" height="100px" width="100px">
                                </div>
                            </div>

                            <div class="col-12 mt-5">
                                <input type="hidden" name="hidden" id="HidId" value="0">
                                <input type="button" id="btnSave" class="btn btn-primary" value="Submit" />
                            </div>
                        </div>


                    </div>

                    <div class="card">
                        <div class="card-title">
                            <h4>Accessories</h4>
                        </div>
                        <div class="card-body">
                            <div class="row g-3" id="AccesoriesList">


                            </div>

                        </div>
                        <div class="card-footer">
                            <button class="btn btn-danger">Cancel</button>
                            <button class="btn btn-primary" id="btnSaveChanges">Save
                                Changes</button>

                        </div>
                    </div>

                </div>
            </div>
        </div>
        </div>

    </asp:Content>
    <asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceJavaScript" runat="Server">

        <script src="JS/jquery-3.7.1.min.js"></script>
        <script src="AjaxCall/PostVehicle.js"></script>
        <script>

            $(document).ready(function () {

                FillBrand();
                FillVehicleType();
                FillAccessories();
                FillFuelType();
                debugger;
                const Qs = new URLSearchParams(window.location.search);

                if (Qs.has("PostVehicleId") == true) {
                    var PostVeId = Qs.get("PostVehicleId");
                    debugger
                    Editbtn(PostVeId);
                }
                $("#btnSave").click(function () {
                   
                    
                    if (btnSave.value == "Submit") {

                        FileUpload();

                    }
                    else {

                        UpdatePostVehicle();
                    }
                });
               



                $("#DropVehicleType").change(() => {
                    var id = $("#DropVehicleType").val();
                    console.log(id);
                    FillSubVehicleType(id, 0);

                });
            });


        </script>
    </asp:Content>