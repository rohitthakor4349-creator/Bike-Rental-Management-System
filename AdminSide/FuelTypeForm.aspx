<%@ Page Title="" Language="C#" MasterPageFile="~/AdminSide/AdminSide.master" AutoEventWireup="true" CodeFile="FuelTypeForm.aspx.cs" Inherits="AdminSide_FuelTypeForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" Runat="Server">
      <div class="container">
        <div class="row d-flex justify-content-center">
            <div class="col-md-7">
                <div class="card my-5">
                    <div class="card-header bg-body-secondary">
                        <h4 class="card-title">Add Brands</h4>
                        <asp:HyperLink ID="HyperLink1" NavigateUrl="~/AdminSide/FuelType.aspx" CssClass="fs-6 btnadd text-center btn  btn-primary text-light float-end " runat="server"><--Back</asp:HyperLink>

                    </div>
                    <div class="card-body">
                        <div class="mb-3">
                            <label for="formGroupExampleInput" class="form-label">FuelType Name</label>
                            <input type="text" class="form-control" id="txtFuelType">
                        </div>
                         <div class="mb-3">
                            <label for="inputState" class="form-label">Status</label>
                            <select id="DropStatus" class="form-select">
                                <option selected value="0">Choose...</option>
                                <option value="Active">Active</option>
                                <option value="DeActive">DeActive</option>

                            </select>
                        </div>
                    </div>
                    <div class="card-footer">
                      <input type="hidden" name="hidden" id="HidId" value="0">
                        <input type="button" class="btn btn-primary" name="btnSave" id="btnSave" value="Submit" onclick="btnclick()" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceJavaScript" Runat="Server">
    <script src="JS/jquery-3.7.1.min.js"></script>
    <script src="AjaxCall/FuelType.js"></script>
    <script>

         const QS = new URLSearchParams(window.location.search);

         var FuelId = "";

          if (QS.has("FuelTypeId") != null) {


                FuelId = QS.get("FuelTypeId");
                Editbtn(FuelId);
            }
            function btnclick() {
                
                if (btnSave.value == "Submit") {
               
                    AddFuelType();
                    

                }
                else{

                    UpdateFuelType();
                }
            }

    </script>

</asp:Content>

  