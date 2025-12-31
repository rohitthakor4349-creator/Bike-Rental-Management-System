//FileUpload Function
function FileUpload() {




    var File1 = $("#image1")[0].files[0];
    var File2 = $("#image2")[0].files[0];
    var File3 = $("#image3")[0].files[0];
    var File4 = $("#image4")[0].files[0];
    var File5 = $("#image5")[0].files[0];

    var SelectedCheckBox = [];
    var container = document.querySelector("#AccesoriesList");


    var CheckBoxes = container.querySelectorAll('input[type="checkbox"]');

    CheckBoxes.forEach(checkbox => {
        if (checkbox.checked && !SelectedCheckBox.includes(checkbox.value)) {
            SelectedCheckBox.push(checkbox.value);
        }
    });

    console.log(SelectedCheckBox);

    var formData = new FormData();
    formData.append("VehicleTitle", txtVehicles.value);
    formData.append("Brand", DropBrand.value);
    formData.append("VehicleType", DropVehicleType.value);
    formData.append("SubVehicleType", DropSubVehicleType.value);
    formData.append("VehiclesOverview", txtVehiclesOverview.value);
    formData.append("Price", txtPrice.value);
    formData.append("FuelType", DropFuelType.value);
    formData.append("ModelYear", txtModelYear.value);
    formData.append("SeatingCapacity", txtSeatingCapacity.value);
    formData.append("image1", File1);
    formData.append("image2", File2);
    formData.append("image3", File3);
    formData.append("image4", File4);
    formData.append("image5", File5);
    formData.append("Accessores", SelectedCheckBox);
    formData.append("Status", DropStatus.value);

    $.ajax({
        url: '/WebServices/PostVehicleWebService.asmx/InsertPostVehicle',
        method: 'POST',
        data: formData,
        cache: false,
        contentType: false,
        processData: false,
        success: function (fileName) {
          
            alert(fileName);
             txtVehicles.value = "";
           DropBrand.value = "";
           DropVehicleType.value = "";
           DropSubVehicleType.value = "";
           txtVehiclesOverview.value = "";
           txtPrice.value = "";
           DropFuelType.value = "";
           txtModelYear.value = "";
           txtSeatingCapacity.value = "";
           DropStatus.value = "";
           img1.value = "";
           img2.value = "";
           img3.value = "";
           img4.value = "";
           img5.value = "";
             
            console.log(fileName);
        },
        error: function (err) {

            console.log(err);
        }


    });

}

//FillBrand Function
function FillBrand() {


    $.ajax({

        method: "POST",
        url: "/WebServices/PostVehicleWebService.asmx/DropDownBrand",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',

        success: function (response) {

            var res = JSON.parse(response.d);
            $("#DropBrand").empty();
            $("#DropBrand").append(
                `<option value='0'>--- Select Brand ---</option>`
            );
            for (const item of res) {

                var Select = ` <option value="${item.BrandId}">${item.BrandName}</option>`;
                $("#DropBrand").append(Select);


            }

            console.log(response);

        },
        error: function (err) {

            console.log(err);
        }
    });
}

// FillVehicle Function
function FillVehicleType() {


    $.ajax({

        method: "POST",
        url: "/WebServices/PostVehicleWebService.asmx/DropDownVehicle",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',

        success: function (response) {

            var res = JSON.parse(response.d);
            $("#DropVehicleType").empty();
            $("#DropVehicleType").append(
                `<option value='0'>--- Select Vehicle Type ---</option>`
            );
            for (const item of res) {

                var Select = `<option value="${item.VehicleTypeId}">${item.VehicleTypeName}</option>`;
                $("#DropVehicleType").append(Select);
            }

            console.log(response);

        },
        error: function (err) {

            console.log(err);
        }
    });
}

//FillAccessories Function
function FillAccessories() {


    $.ajax({

        method: "POST",
        url: "/WebServices/PostVehicleWebService.asmx/DropDownAccessories",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',

        success: function (response) {

            var res = JSON.parse(response.d);
            $("#AccesoriesList").empty();

            for (const item of res) {

                var Check = `
                              
                               <div class="col-lg-3 col-md-6">
                                <div class="form-check">
                                    <input class="form-check-input" value="${item.Name}" type="checkbox" id="checkbox1">
                                    <label class="form-check-label" >
                                       ${item.Name}
                                    </label>
                                </div>
                            </div>
                            
                             
                `;
                $("#AccesoriesList").append(Check);


            }

            console.log(response);

        },
        error: function (err) {

            console.log(err);
        }
    });
}

// FillFuelType Function
function FillFuelType() {


    $.ajax({

        method: "POST",
        url: "/WebServices/PostVehicleWebService.asmx/DropDownFuelType",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        success: function (response) {

            var res = JSON.parse(response.d);
            $("#DropFuelType").empty();
            $("#DropFuelType").append(
                `<option value='0'>--- Select FuelType ---</option>`
            );
            for (const item of res) {

                var Select = `
                                <option value="${item.FuelTypeId}">${item.FuelTypeName}</option>
                
                `;
                $("#DropFuelType").append(Select);


            }

            console.log(response);

        },
        error: function (err) {

            console.log(err);
        }
    });
}

// FillSubVehicleType Function
function FillSubVehicleType(VehiclTypeId, VehicleSubTypeId) {

    var TransferObj = {

        VehiclTypeId: VehiclTypeId,
    };

    $.ajax({

        method: 'POST',
        url: "/WebServices/PostVehicleWebService.asmx/DropDownSubVehicleType",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(TransferObj),

        success: function (response) {

            var res = JSON.parse(response.d);
            $("#DropSubVehicleType").empty();
            $("#DropSubVehicleType").append(
                `<option value='0'>--- Select Sub Vehicle Type ---</option>`
            );
            for (const item of res) {

                if (item.SubVehicleId == VehicleSubTypeId) {

                    var Select = `<option selected value="${item.SubVehicleId}">${item.SubVehicleName}</option>`;
                }
                else {

                    var Select = `<option value="${item.SubVehicleId}">${item.SubVehicleName}</option> `;
                }

                $("#DropSubVehicleType").append(Select);


            }

            console.log(response);

        },
        error: function (err) {

            console.log(err);
        }
    });
}

// List Of PostVehicle FillGridView Function
function FillGridView() {


    $.ajax({

        method: "POST",
        url: "/WebServices/PostVehicleWebService.asmx/PostVehicleList",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        success: function (response) {

            var res = JSON.parse(response.d);
            $("#TblData").empty();
            for (const item of res) {

                var row = ` <tr>
                                <td>${item.PostVehicleId}</td>
                                <td>${item.VehicleTitle}</td>
                                <td>${item.VehicleTypeName}</td>
                                <td>${item.SubVehicleName}</td>
                                <td>${item.BrandName}</td>
                                <td>${item.PerdayPrice}</td>
                                <td>${item.FuelTypeName}</td>
                                <td>${item.VehicleOverView}</td>
                                <td>${item.ModelYear}</td>
                                <td>${item.SeatingCapacity}</td>
                                <td>${item.Image1}</td>
                                <td>${item.Image2}</td>
                                <td>${item.Image3}</td>
                                <td>${item.Image4}</td>
                                <td>${item.Image5}</td>
                                <td>${item.AccesoriesId}</td>
                                <td>${item.Status}</td>
                                <td>${item.EntryDate}</td>
                                <td><a class="btn btn-primary" href="PostVehiclesForm.aspx?PostVehicleId=${item.PostVehicleId}" >Edit</a></td>
                                <td><button type="Button" class="btn btn-danger" onclick="Deletebtn(${item.PostVehicleId})">Delete</button></td>
                                
                            </tr>`;
                $("#TblData").append(row);


            }


        },
        error: function (err) {

            console.log(err);
        },
        complete: function () {

                UpdatePostVehicle();
        }


    });
}

// Edit Button Function
function Editbtn(Id) {
    debugger;
    var TransferObj = {

        PostVehicleId: Id

    };

    $.ajax({

        method: "POST",
        url: "/WebServices/PostVehicleWebService.asmx/PostVehicleEdit",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(TransferObj),
        success: function (response) {

            debugger;

            var res = JSON.parse(response.d)[0];
            txtVehicles.value = res.VehicleTitle;
            DropBrand.value = res.BrandId;
            DropVehicleType.value = res.VehicleTypeId;
            FillSubVehicleType(res.VehicleTypeId, res.SubVehicleTypeId);

            var SubVehicle = res.SubVehicleTypeId;
            txtVehiclesOverview.value = res.VehicleOverView;
            txtPrice.value = res.PerdayPrice;
            DropSubVehicleType.value = SubVehicle;
            DropFuelType.value = res.FuelTypeId;
            txtModelYear.value = res.ModelYear;
            txtSeatingCapacity.value = res.SeatingCapacity;
            img1.src = res.Image1;
            img2.src = res.Image2;
            img3.src = res.Image3;
            img4.src = res.Image4;
            img5.src = res.Image5;
            debugger;
            var CheckBox = res.AccesoriesId;
            var CheckboxList = CheckBox.split(",");
            var container = document.querySelector("#AccesoriesList");


            var selectCheck = container.querySelectorAll('input[type="checkbox"]');

            for (let i = 0; i < selectCheck.length; i++) {
                for (let j = 0; j < CheckboxList.length; j++) {

                    if (CheckboxList[j] == selectCheck[i].value) {

                        selectCheck[i].checked = true;
                    }

                }

            }
            AccesoriesList.value = res.AccesoriesId;
            DropStatus.value = res.Status;
            btnSave.value = "Update";
            HidId.value = res.PostVehicleId;

            console.log(res);
        },
        error: function (err) {

            console.log(err);
        }


    });
}

// Update PostVehicle
function UpdatePostVehicle() {


    
    var File1 = $("#image1")[0].files[0];
    var File2 = $("#image2")[0].files[0];
    var File3 = $("#image3")[0].files[0];
    var File4 = $("#image4")[0].files[0];
    var File5 = $("#image5")[0].files[0];

    var SelectedCheckBox = [];
    var container = document.querySelector("#AccesoriesList");


    var CheckBoxes = container.querySelectorAll('input[type="checkbox"]');

    CheckBoxes.forEach(checkbox => {
        if (checkbox.checked && !SelectedCheckBox.includes(checkbox.value)) {
            SelectedCheckBox.push(checkbox.value);
        }
    });

    console.log(SelectedCheckBox);

    var formData = new FormData();
    formData.append("PostVehicleId", HidId.value);

    formData.append("VehicleTitle", txtVehicles.value);
    formData.append("Brand", DropBrand.value);
    formData.append("VehicleType", DropVehicleType.value);
    formData.append("SubVehicleType", DropSubVehicleType.value);
    formData.append("VehiclesOverview", txtVehiclesOverview.value);
    formData.append("Price", txtPrice.value);
    formData.append("FuelType", DropFuelType.value);
    formData.append("ModelYear", txtModelYear.value);
    formData.append("SeatingCapacity", txtSeatingCapacity.value);
    if (File1) {

        formData.append("image1", File1);
    }
    if (File2) {

        formData.append("image2", File2);
    }
    if (File3) {

        formData.append("image3", File3);
    }
    if (File4) {

        formData.append("image4", File4);
    }
    if (File5) {

        formData.append("image5", File5);
    }
    formData.append("Accessores", SelectedCheckBox);
    formData.append("Status", DropStatus.value);

    $.ajax({
        method: 'POST',
        url: '/WebServices/PostVehicleWebService.asmx/UpdatePostVehicle',
        data: formData,
        cache: false,
        contentType: false,
        processData: false,

        success: function (response) {
           txtVehicles.value = "";
           DropBrand.value = "";
           DropVehicleType.value = "";
           DropSubVehicleType.value = "";
           txtVehiclesOverview.value = "";
           txtPrice.value = "";
           DropFuelType.value = "";
           txtModelYear.value = "";
           txtSeatingCapacity.value = "";
           DropStatus.value = "";
           img1.value = "";
           img2.value = "";
           img3.value = "";
           img4.value = "";
           img5.value = "";

           HidId.value = "0";
           btnSave.value = "Submit";
            
         
        },
        error: function (err) {

           console.log("Update Error:", err);
        },
        complete: function () {

            FillGridView();
        }


    });

}

//Delete Post Vehicle
function Deletebtn(Id) {
    
    if (confirm('Are You Sure want To a dalete Data!') == true) {

        var TransferObj = {

            PostVehicleId: Id
        };

        $.ajax({

            method: "POST",
            url: "/WebServices/PostVehicleWebService.asmx/PostVehicleDelete",
            contentType: "application/json; charset=UTF-8",
            dataType: 'json',
            data: JSON.stringify(TransferObj),
            success: function (response) {
     
                var res = response.d;

                alert(res);
                FillGridView();

                console.log(res);
            },
            error: function (err) {

                console.log(err);
            },
            complate: function () {

                window.location.href="PostVehicles.aspx";

            }


        });
    }

}
