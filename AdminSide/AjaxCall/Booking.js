function FillGridView() {


    $.ajax({

        method: "POST",
        url: "/WebServices/BookingWebService.asmx/SelectBookDataList",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        success: function (response) {

            var res = JSON.parse(response.d);
            $("#TblData").empty();
            for (const item of res) {

                var row = ` <tr>
                                <td>${item.BookingId}</td>
                                <td>${item.UserName}</td>
                                <td>${item.BookingNo}</td>
                                <td>${item.VehicleTitle}</td>
                                <td>${item.Pickdate}</td>
                                <td>${item.EndDate}</td>
                                <td>${item.TotalDays}</td>
                                <td>${item.paymentMethod}</td>
                                <td>${item.TotalRant}</td>
                                <td>${item.IdProofimg}</td>

                                <td>${item.BookingStatus}</td>

                                <td>${item.EntryDate}</td>
                                <td><button onclick="btnAccepted(${item.BookingId})" type="button" id="BtnAccepted" class="btn btn-success">Accepted</button></td>
                                <td><button type="button"  onclick="btnRejected(${item.BookingId})"  class="btn btn-danger">Rejected</button></td>
                                <td><button type="button"  onclick="btnView(${item.BookingId})"  class="btn btn-primary">View</button></td>
                                
                            </tr>`;
                $("#TblData").append(row);


            }


        },
        error: function (err) {

            console.log(err);
        },
        complate: function () {

            btnAccepted();

        }


    });
}

async function btnAccepted(BookingId) {

    var TransferObj = {

        BookingId: BookingId,
        BookingStatus: "Accept"
    };

    const res = await fetch('/WebServices/BookingWebService.asmx/UpdateBookingAccept', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(TransferObj)
    })
        .then(response => {
            console.log(response.d);
        }).catch(err => {
            console.log(err);
        })
        .finally(() => {
            FillGridView();
        })
    // $.ajax({

    //     method:"POST",
    //     url:"/WebServices/BookingWebService.asmx/UpdateBookingAccept",
    //     contentType:"application/json; charset=UTF-8",
    //     dataType:'json',
    //     data: JSON.stringify(TransferObj),
    //     success:function(response)
    //     {
    //         var res = response.d;

    //         alert(res);
    //         FillGridView();
    //     },
    //     error:function(err)
    //     {
    //         console.log(err)
    //     },
    //     complate:function()
    //     {

    //     }
    // });
}

async function btnRejected(BookingId) {

    var TransferObj = {

        BookingId: BookingId,
        BookingStatus: "Rejected"
    };

    const res = await fetch('/WebServices/BookingWebService.asmx/UpdateBookingReject', {

        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(TransferObj)

    })
        .then(response => {

            console.log(response.d);
        }).catch(err => {

            console.log(err);
        }).finally(() => {

            FillGridView();
        })
}
function btnView(Id) {
    const MyWindow = window.open("AdminInvoice.aspx?BookId=" + Id, "PageName", "width=500,height=500, left=500,top=150");

}


// function DateWiseBook(EntryDate) {

//         var TransferObj={

//             EntryDate:EntryDate
//         };

//     $.ajax({

//         method: "POST",
//         url: "/WebServices/BookingWebService.asmx/DateWiseSelectData",
//         contentType: "application/json; charset=UTF-8",
//         dataType: 'json',
//         data: JSON.stringify(TransferObj),
//         success: function (response) {
//             var res = response.d;



//             console.log(res);
//         },
//         error: function (err) {

//             console.log(err);
//         }


//     });
// }

$(document).ready(function () {

    $('#txtDate').on('change', function () {
        var selectedDate = $(this).val();
        console.log(selectedDate);
        $.ajax({
            type: "POST",
            url: "/WebServices/BookingWebService.asmx/DateWiseSelectData",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            data: JSON.stringify({ EntryDate: selectedDate }),
            success: function (response) {
                var res = JSON.parse(response.d);
                console.log(res);
                $("#TblData").empty();
                for (const item of res) {

                    var row = ` <tr>
                                <td>${item.BookingId}</td>
                                <td>${item.UserName}</td>
                                <td>${item.BookingNo}</td>
                                <td>${item.VehicleTitle}</td>
                                <td>${item.Pickdate}</td>
                                <td>${item.EndDate}</td>
                                <td>${item.TotalDays}</td>
                                <td>${item.paymentMethod}</td>
                                <td>${item.TotalRant}</td>
                                <td>${item.IdProofimg}</td>

                                <td>${item.BookingStatus}</td>

                                <td>${item.EntryDate}</td>
                                <td><button onclick="btnAccepted(${item.BookingId})" type="button" id="BtnAccepted" class="btn btn-success">Accepted</button></td>
                                <td><button type="button"  onclick="btnRejected(${item.BookingId})"  class="btn btn-danger">Rejected</button></td>
                                <td><button type="button"  onclick="btnView(${item.BookingId})"  class="btn btn-primary">View</button></td>
                                
                            </tr>`;
                    $("#TblData").append(row); 
                }
            },
            error: function (err) {
                console.error(err);
               
            }
        });
    });
});

$(document).ready(function () {

    $('#txtMonth').on('change', function () {
        var SelectMonth = $(this).val();
        console.log(SelectMonth);
        $.ajax({
            type: "POST",
            url: "/WebServices/BookingWebService.asmx/MonthWiseSelectData",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            data: JSON.stringify({ EntryDate: SelectMonth }),
            success: function (response) {
                var res = JSON.parse(response.d);
                console.log(res);
                $("#TblData").empty();
                for (const item of res) {

                    var row = ` <tr>
                                <td>${item.BookingId}</td>
                                <td>${item.UserName}</td>
                                <td>${item.BookingNo}</td>
                                <td>${item.VehicleTitle}</td>
                                <td>${item.Pickdate}</td>
                                <td>${item.EndDate}</td>
                                <td>${item.TotalDays}</td>
                                <td>${item.paymentMethod}</td>
                                <td>${item.TotalRant}</td>
                                <td>${item.IdProofimg}</td>

                                <td>${item.BookingStatus}</td>

                                <td>${item.EntryDate}</td>
                                <td><button onclick="btnAccepted(${item.BookingId})" type="button" id="BtnAccepted" class="btn btn-success">Accepted</button></td>
                                <td><button type="button"  onclick="btnRejected(${item.BookingId})"  class="btn btn-danger">Rejected</button></td>
                                <td><button type="button"  onclick="btnView(${item.BookingId})"  class="btn btn-primary">View</button></td>
                                
                            </tr>`;
                    $("#TblData").append(row); 
                }
            },
            error: function (err) {
                console.error(err);
               
            }
        });
    });
});

$(document).ready(function () {

    $('#txtYear').on('change', function () {
        var SelectYear = $(this).val();
        console.log(SelectYear);
        $.ajax({
            type: "POST",
            url: "/WebServices/BookingWebService.asmx/YearWiseSelectData",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            data: JSON.stringify({ EntryDate: SelectYear }),
            success: function (response) {
                var res = JSON.parse(response.d);
                console.log(res);
                $("#TblData").empty();
                for (const item of res) {

                    var row = ` <tr>
                                <td>${item.BookingId}</td>
                                <td>${item.UserName}</td>
                                <td>${item.BookingNo}</td>
                                <td>${item.VehicleTitle}</td>
                                <td>${item.Pickdate}</td>
                                <td>${item.EndDate}</td>
                                <td>${item.TotalDays}</td>
                                <td>${item.paymentMethod}</td>
                                <td>${item.TotalRant}</td>
                                <td>${item.IdProofimg}</td>

                                <td>${item.BookingStatus}</td>

                                <td>${item.EntryDate}</td>
                                <td><button onclick="btnAccepted(${item.BookingId})" type="button" id="BtnAccepted" class="btn btn-success">Accepted</button></td>
                                <td><button type="button"  onclick="btnRejected(${item.BookingId})"  class="btn btn-danger">Rejected</button></td>
                                <td><button type="button"  onclick="btnView(${item.BookingId})"  class="btn btn-primary">View</button></td>
                                
                            </tr>`;
                    $("#TblData").append(row); 
                }
            },
            error: function (err) {
                console.error(err);
               
            }
        });
    });
});