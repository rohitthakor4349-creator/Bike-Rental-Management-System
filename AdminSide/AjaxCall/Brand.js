function AddBrand() {

      var TransferObj = {
        BrandName: txtBrand.value,
        Status: DropStatus.value
    };

    $.ajax({

        method: "POST",
        url: "/WebServices/BrandsWebService.asmx/InsertBrand",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(TransferObj),
        success: function (response) {

            var res = response.d;
            alert(res);
            txtBrand.value = "";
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
        url: "/WebServices/BrandsWebService.asmx/ListBrand",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        success: function (response) {

            var res = JSON.parse(response.d);
            $("#TblData").empty();
            for (const item of res) {
           
                var row = ` <tr>
                                <td>${item.BrandId}</td>
                                <td>${item.BrandName}</td>
                                <td>${item.Status}</td>
                                <td>${item.EntryDate}</td>
                                <td><a class="btn btn-primary" href="AddBrandForm.aspx?BrandId=${item.BrandId}" >Edit</a></td>
                                <td><button type="Button" class="btn btn-danger" onclick="Deletebtn(${item.BrandId})">Delete</button></td>
                                
                            </tr>`;
                $("#TblData").append(row);


            }


        },
        error: function (err) {

            console.log(err);
        },
        complate: function () {

            UpdateBrand();

        }


    });
}

function Editbtn(Id) {

    var TransferObj = {

        BrandId: Id
    };

    $.ajax({
       
        method: "POST",
        url: "/WebServices/BrandsWebService.asmx/EditBrand",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(TransferObj),
        success: function (response) {

            var res = JSON.parse(response.d)[0];

            txtBrand.value = res.BrandName;
            DropStatus.value = res.Status;
            btnSave.value = "Update";
            HidId.value = res.BrandId;

            console.log(res);
        },
        error: function (err) {

            console.log(err);
        }


    });
}


function UpdateBrand() {

    debugger;
    var TransferObj = {
        BrandId: HidId.value,
        BrandName: txtBrand.value,
        Status: DropStatus.value
    };

    $.ajax({

        method: "POST",
        url: "/WebServices/BrandsWebService.asmx/UpdateBrand",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(TransferObj),
        success: function (response) {

            var res = response.d;
            alert(res);
            txtBrand.value = "";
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

            BrandId: Id
        };

        $.ajax({

            method: "POST",
            url: "/WebServices/BrandsWebService.asmx/DeleteBrand",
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

                window.location.href="Brands.aspx";

            }


        });
    }

}