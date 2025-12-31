<%@ Page Title="" Language="C#" MasterPageFile="~/AdminSide/AdminSide.master" AutoEventWireup="true" CodeFile="SubVehicleTypeForm.aspx.cs" Inherits="AdminSide_SubVehicleTypeForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" Runat="Server">
      <div class="container">
        <div class="row d-flex justify-content-center">
            <div class="col-md-7">
                <div class="card my-5">
                    <div class="card-header bg-body-secondary">
                        <h4 class="card-title">Add SubVehicleType</h4>
                        <asp:HyperLink ID="HyperLink1" NavigateUrl="~/AdminSide/SubVehicleType.aspx" CssClass="fs-6 btnadd text-center btn  btn-primary text-light float-end " runat="server"><--Back</asp:HyperLink>

                    </div>
                    <div class="card-body">
                          <div class="mb-3">
                            <label for="inputState" class="form-label">VehicleType</label>
                            <select id="DropVehicle" class="form-select">
                                <option selected>Choose...</option>
                             

                            </select>
                        </div>

                        <div class="mb-3">
                            <label for="formGroupExampleInput" class="form-label">SubVehicleType Name</label>
                            <input type="text" class="form-control" id="txtSubVehicleType">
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
                        <input type="hidden" name="HidId" id="HidId" value="0">
                          <input class="btn btn-primary" id="btnSave" type="button" onclick="btn1Click()" value="Submit" />
                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceJavaScript" Runat="Server">
    <script src="JS/jquery-3.7.1.min.js"></script>
    <script src="AjaxCall/SubVehicleType.js"></script>
    <script>
     
    

        DropDownVehicle();

  


        const QS = new URLSearchParams(window.location.search);
        var SubVehiId = "";

        if (QS.has("SubVehicleId") != null) {
            
            SubVehiId = QS.get("SubVehicleId");
            Editbtn(SubVehiId);
        }
        function btn1Click() {
            
            if (btnSave.value == "Submit") {

                 AddSubVehicle();
                
            }
            else
            {
               UpdateSubVehicle();
            }
        }
    </script>
</asp:Content>

