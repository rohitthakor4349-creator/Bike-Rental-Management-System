<%@ Page Title="" Language="C#" MasterPageFile="~/AdminSide/AdminSide.master" AutoEventWireup="true" CodeFile="AddBrandForm.aspx.cs" Inherits="AdminSide_AddBrandForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" runat="Server">

   
        <div class="container">
            <div class="row d-flex justify-content-center">
                <div class="col-md-7">
                    <div class="card my-5">
                        <div class="card-header bg-body-secondary">
                            <h4 class="card-title">Add Accessories</h4>
                            <asp:HyperLink ID="HyperLink1" NavigateUrl="~/AdminSide/Brands.aspx"
                                CssClass="fs-6 btnadd text-center btn  btn-primary text-light float-end "
                                runat="server"><--Back </asp:HyperLink>

                        </div>
                        <div class="card-body">
                            <div class="mb-3">
                                <label for="formGroupExampleInput" class="form-label">Brand Name</label>
                                <input type="text" class="form-control" id="txtBrand">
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
                            <input type="button" class="btn btn-primary" id="btnSave" value="Submit"
                                onclick="btnClick()" />
                        </div>
                    </div>
                </div>
            </div>
        </div>


</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceJavaScript" runat="Server">
    <script src="../JS/jquery-3.7.1.min.js"></script>
    <script src="AjaxCall/Brand.js"></script>
    <script>

        const Qs = new URLSearchParams(window.location.search);

        var BraId = "";

        if (Qs.has("BrandId") != null) {
            
            BraId = Qs.get("BrandId").toString();
            Editbtn(BraId);
        }
        function btnClick() {
            
            if (btnSave.value == "Submit") {
                
               AddBrand();

            }
            else
            {
                UpdateBrand();
            }
        }
        
    </script>

</asp:Content>

