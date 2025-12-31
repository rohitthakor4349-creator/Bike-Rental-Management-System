
function AddVehicleType() {


    var TransferObj = {
        Name: txtVehiclesType.value,
        Status: DropStatus.value
    };

    $.ajax({

        method: "POST",
        url: "/WebServices/VehiclesTypeWebService.asmx/VehicleTypeInsert",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(TransferObj),
        success: function (response) {

            var res = response.d;
            alert(res);
            txtVehiclesType.value = "";
            DropStatus.value = "";
            console.log(res);
        },
        error: function (err) {

            console.log(err);
        },
        complate: function () {

            FillGridView();
        }


    });
}

function FillGridView() {


    $.ajax({

        method: "POST",
        url: "/WebServices/VehiclesTypeWebService.asmx/VehicleTypeList",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        success: function (response) {

            var res = JSON.parse(response.d);
            $("#TBlData").empty();
            for (const item of res) {

                var row = ` <tr>
                                <td>${item.VehicleTypeId}</td>
                                <td>${item.VehicleTypeName}</td>
                                <td>${item.Status}</td>
                                <td>${item.EntryDate}</td>
                                <td><a class="btn btn-primary" href="VehicleTypeForn.aspx?VehicleId=${item.VehicleTypeId}" >Edit</a></td>
                                <td><button type="Button" class="btn btn-danger" onclick="Deletebtn(${item.VehicleTypeId})">Delete</button></td>
                                
                            </tr>`;
                $("#TBlData").append(row);


            }


        },
        error: function (err) {

            console.log(err);
        },
        complate: function () {

            UpdateVehicleType();

        }


    });
}

function Editbtn(Id) {

    var TransferObj = {

        VehicleTypeId: Id
    };

    $.ajax({
       
        method: "POST",
        url: "/WebServices/VehiclesTypeWebService.asmx/VehicleTypeEdit",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(TransferObj),
        success: function (response) {

            var res = JSON.parse(response.d)[0];

            txtVehiclesType.value = res.Name;
            DropStatus.value = res.Status;
            btnSave.value = "Update";
            HidId.value = res.VehicleTypeId;

            console.log(res);
        },
        error: function (err) {

            console.log(err);
        }


    });
}



function UpdateVehicleType() {


    var TransferObj = {
        VehicleTypeId: HidId.value,
        Name: txtVehiclesType.value,
        Status: DropStatus.value
    };

    $.ajax({

        method: "POST",
        url: "/WebServices/VehiclesTypeWebService.asmx/VehicleTypeUpdate",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(TransferObj),
        success: function (response) {

            var res = response.d;
            alert(res);
            txtVehiclesType.value = "";
            DropStatus.value = "";
            HidId.value = "0";
            btnSave.value = "Submit";
            console.log(res);
        },
        error: function (err) {

            console.log(err);
        },
        complate: function () {

            FillGridView();
        }


    });
}

function Deletebtn(Id) {
    if (confirm('Are You Sure want To a dalete Data!') == true) {

        var TransferObj = {

            VehicleTypeId: Id
        };

        $.ajax({

            method: "POST",
            url: "/WebServices/VehiclesTypeWebService.asmx/VehicleTypeDelete",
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

                window.location.href="VehicleType.aspx";

            }


        });
    }

}

function btnView(Id)
{
    const MyWindow = window.open("AdminInvoice.aspx?BillNo=" + Id, "PageName", "width=500,height=500, left=500,top=150");
    
}