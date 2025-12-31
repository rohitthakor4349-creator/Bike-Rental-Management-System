function AddFuelType() {
    TransferObj = {

        FuelTypeName: txtFuelType.value,
        Status: DropStatus.value
    };

    $.ajax({


        method: "POST",
        url: "/WebServices/FuelTypeWebService.asmx/InsertFuelType",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(TransferObj),
        success: function (response) {

            var res = response.d;
            alert(res);
            txtFuelType.value = "";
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
        url: "/WebServices/FuelTypeWebService.asmx/ListFuelType",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        success: function (response) {

            var res = JSON.parse(response.d);
            $("#TblData").empty();
            for (const item of res) {

                var row = ` <tr>
                                <td>${item.FuelTypeId}</td>
                                <td>${item.FuelTypeName}</td>
                                <td>${item.Status}</td>
                                <td>${item.EntryDate}</td>
                                <td><a class="btn btn-primary" href="FuelTypeForm.aspx?FuelTypeId=${item.FuelTypeId}" >Edit</a></td>
                                <td><button type="Button" class="btn btn-danger" onclick="Deletebtn(${item.FuelTypeId})">Delete</button></td>
                                
                            </tr>`;
                $("#TblData").append(row);


            }


        },
        error: function (err) {

            console.log(err);
        },
        complate: function () {

            UpdateFuelType();

        }


    });
}

function Editbtn(Id) {

    var TransferObj = {

        FuelTypeId: Id
    };

    $.ajax({
       
        method: "POST",
        url: "/WebServices/FuelTypeWebService.asmx/EditFuelType",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(TransferObj),
        success: function (response) {

            var res = JSON.parse(response.d)[0];

            txtFuelType.value = res.FuelTypeName;
            DropStatus.value = res.Status;
            btnSave.value = "Update";
            HidId.value = res.FuelTypeId;

            console.log(res);
        },
        error: function (err) {

            console.log(err);
        }


    });
}

function UpdateFuelType() {

    debugger;

    var TransferObj = {
        FuelTypeId: HidId.value,
        FuelTypeName: txtFuelType.value,
        Status: DropStatus.value
    };

    $.ajax({

        method: "POST",
        url: "/WebServices/FuelTypeWebService.asmx/UpdateFuelType",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(TransferObj),
        success: function (response) {
           debugger;
            var res = response.d;
            alert(res);
            txtFuelType.value = "";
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

            FuelTypeId: Id
        };

        $.ajax({

            method: "POST",
            url: "/WebServices/FuelTypeWebService.asmx/DeleteFuelType",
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

                window.location.href="FuelType.aspx";

            }


        });
    }

}