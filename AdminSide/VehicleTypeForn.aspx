<%@ Page Title="" Language="C#" MasterPageFile="~/AdminSide/AdminSide.master" AutoEventWireup="true"
    CodeFile="VehicleTypeForn.aspx.cs" Inherits="AdminSide_VehicleTypeForn" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    </asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" Runat="Server">
        <div class="container">
            <div class="row d-flex justify-content-center">
                <div class="col-md-7">
                    <div class="card my-5">
                        <div class="card-header bg-body-secondary">
                            <h4 class="card-title">VehicleType Form</h4>
                            <asp:HyperLink ID="HyperLink1" NavigateUrl="~/AdminSide/VehicleType.aspx" CssClass="fs-6 btnadd text-center btn  btn-primary text-light float-end "  runat="server"><--Back </asp:HyperLink>


                        </div>
                        <div class="card-body">
                            <div class="mb-3">
                                <label class="form-label">VehiclesType Name</label>
                                <input type="text" class="form-control" name="txtVehiclesType" id="txtVehiclesType">
                            </div>
                            <div class="mb-3">
                                <label class="form-label">Status</label>
                                <select id="DropStatus" name="DropStatus" class="form-select">
                                    <option selected value="0">Choose...</option>
                                    <option value="Active">Active</option>
                                    <option value="DeActive">DeActive</option>

                                </select>
                            </div>
                        </div>
                        <div class="card-footer">
                            <input type="hidden" name="HidId" id="HidId" value="0">
                            <input class="btn btn-primary" id="btnSave" type="button" onclick="btn1Click()"
                                value="Submit" />
                        </div>
                    </div>
                </div>
            </div>
        </div>

    </asp:Content>
    <asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceJavaScript" Runat="Server">

        <script src="AjaxCall/VehicleType.js"></script>
        <script>


            const Qs = new URLSearchParams(window.location.search);
            var VehiId = "";

            if (Qs.has("VehicleId") != null) {


                VehiId = Qs.get("VehicleId");
                Editbtn(VehiId);
            }



            function btn1Click() {
                if (btnSave.value == "Submit") {

                    AddVehicleType();

                }
                else {

                    UpdateVehicleType();

                }
            }
        </script>


    </asp:Content>