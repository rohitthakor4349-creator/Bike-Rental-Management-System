function AddSubVehicle() {

    var TransferObj = {

        VehicleTypeId: DropVehicle.value,
        Name: txtSubVehicleType.value,
        Status: DropStatus.value
    };

    $.ajax({

        method: "POST",
        url: "/WebServices/SubVehicleTypeWebService.asmx/InsertSubVehicleType",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(TransferObj),
        success: function (response) {
            var res = response.d;
            alert(res);
            DropVehicle.value = "0";
            txtSubVehicleType.value = "";
            DropStatus.value = "";



            console.log(response);

        },
        error: function (err) {

            console.log(err);
        },
        complete: function () {

            FillGridView();
        }
    });
}
// FillDropDown SubVehicle Function
function DropDownVehicle() {


    $.ajax({

        method: "POST",
        url: "/WebServices/SubVehicleTypeWebService.asmx/FillDropDown",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',

        success: function (response) {

            var res = JSON.parse(response.d);
            $("#DropVehicle").empty();
             $("#DropVehicle").append(
                `<option  value='0'>--- Select Vehicle Type ---</option>`
            );
            for (const item of res) {

                var Select = `
                                <option value="${item.VehicleTypeId}">${item.VehicleTypeName}</option>
                
                `;
                $("#DropVehicle").append(Select);


            }

            console.log(response);

        },
        error: function (err) {

            console.log(err);
        }
    });
}

// FillGridView Function
function FillGridView() {


    $.ajax({

        method: "POST",
        url: "/WebServices/SubVehicleTypeWebService.asmx/ListSubVehicleType",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        success: function (response) {
            debugger;
            var res = JSON.parse(response.d);
            $("#TBlData").empty();
            for (const item of res) {

                var row = ` <tr>
                                <td>${item.SubVehicleId}</td>
                                <td>${item.VehicleTypeId}</td>
                                <td>${item.SubVehicleName}</td>
                                <td>${item.Status}</td>
                                <td>${item.EntryDate}</td>
                                <td><a class="btn btn-primary" href="SubVehicleTypeForm.aspx?SubVehicleId=${item.SubVehicleId}" >Edit</a></td>
                                <td><button type="Button" class="btn btn-danger" onclick="Deletebtn(${item.SubVehicleId})">Delete</button></td>
                                
                            </tr>`;
                $("#TBlData").append(row);


            }


        },
        error: function (err) {

            console.log(err);
        },
        complete:function () {

            UpdateSubVehicle();
        }


    });
}
function Editbtn(Id) {

    var TransferObj = {

        SubVehicleId: Id

    };

    $.ajax({
       
        method: "POST",
        url: "/WebServices/SubVehicleTypeWebService.asmx/EditSubVehicleType",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(TransferObj),
        success: function (response) {
         
            var res = JSON.parse(response.d)[0];
            DropVehicle.value = res.VehicleTypeId;
            txtSubVehicleType.value = res.SubVehicleName;
            DropStatus.value = res.Status;
            btnSave.value = "Update";
            HidId.value = res.SubVehicleId;

            console.log(res);
        },
        error: function (err) {

            console.log(err);
        }


    });
}

function UpdateSubVehicle() {

    var TransferObj = {

        SubVehicleId: HidId.value,
        VehicleTypeId: DropVehicle.value,
        Name: txtSubVehicleType.value,
        Status: DropStatus.value
    };

    $.ajax({

        method: "POST",
        url: "/WebServices/SubVehicleTypeWebService.asmx/UpdateSubVehicleType",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(TransferObj),
        success: function (response) {
            var res = response.d;
            alert(res);
            DropVehicle.value = "";
            txtSubVehicleType.value = "";
            DropStatus.value = "";
            HidId.value = "0";
            btnSave.value = "Submit";

            console.log(response);

        },
        error: function (err) {

            console.log(err);
        },
        complete: function () {

            FillGridView();
        }
    });
}

function Deletebtn(Id) {
    if (confirm('Are You Sure want To a dalete Data!') == true) {

        var TransferObj = {

            SubVehicleId: Id
        };

        $.ajax({

            method: "POST",
            url: "/WebServices/SubVehicleTypeWebService.asmx/DeleteSubVehicleType",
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

                window.location.href="SubVehicleType.aspx";

            }


        });
    }

}

