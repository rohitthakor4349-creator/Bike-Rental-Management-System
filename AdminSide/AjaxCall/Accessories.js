function AddAccessories() {

    TransferObj = {

        Name: txtAccessories.value,
        Status: DropStatus.value
    };

    $.ajax({


        method: "POST",
        url: "/WebServices/AccessoriesWebService.asmx/InsertAccesories",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(TransferObj),
        success: function (response) {

            var res = response.d;
            alert(res);
            txtAccessories.value = "";
            DropStatus.value = "";
            console.log(res);
        },
        error: function (err) {

            console.log(err);

        },
        complate:function () {
            
            FillGridView();
        }
    });
}

function FillGridView() {

    $.ajax({

        method: "POST",
        url: "/WebServices/AccessoriesWebService.asmx/ListAccesories",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        success: function (response) {
            var res = JSON.parse(response.d);
            $("#TblData").empty();
            for (const item of res) {

                var row = ` <tr>
                                <td>${item.AccessoriesId}</td>
                                <td>${item.Name}</td>
                                <td>${item.Status}</td>
                                <td>${item.EntryDate}</td>
                                <td><a class="btn btn-primary" href="AccessoriesForm.aspx?AccesoriesId=${item.AccessoriesId}" >Edit</a></td>
                                <td><button type="Button" class="btn btn-danger" onclick="Deletebtn(${item.AccessoriesId})">Delete</button></td>
                                
                            </tr>`;
                $("#TblData").append(row);
            }
        },
        error: function (err) {

            console.log(err);

        },
        complate:function (){

            UpdateAccesories();
        }
    });
}

function Editbtn(Id) {

    var TransferObj = {

        AccessoriesId: Id
    };

    $.ajax({
       
        method: "POST",
        url: "/WebServices/AccessoriesWebService.asmx/EditAccesories",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(TransferObj),
        success: function (response) {

            var res = JSON.parse(response.d)[0];

            txtAccessories.value = res.Name;
            DropStatus.value = res.Status;
            btnSave.value = "Update";
            HidId.value = res.AccessoriesId;

            console.log(res);
        },
        error: function (err) {

            console.log(err);
        }


    });
}

function UpdateAccesories() {


    var TransferObj = {
        AccessoriesId: HidId.value,
        Name: txtAccessories.value,
        Status: DropStatus.value
    };

    $.ajax({

        method: "POST",
        url: "/WebServices/AccessoriesWebService.asmx/UpdateAccesories",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(TransferObj),
        success: function (response) {

            var res = response.d;
            alert(res);
            txtAccessories.value = "";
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

            AccessoriesId: Id
        };

        $.ajax({

            method: "POST",
            url: "/WebServices/AccessoriesWebService.asmx/DeleteAccesories",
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

                window.location.href="Accessores.aspx";

            }


        });
    }

}
