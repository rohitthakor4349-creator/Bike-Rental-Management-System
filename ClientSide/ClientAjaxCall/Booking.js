function PostVehicleData(Id) {
    
    var TransferObj = {
        PostVehicleId: Id,
    };


    $.ajax({
        method: "POST",
        url: "/WebServices/BookingWebService.asmx/PostVehicleperdayPrice",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(TransferObj),
        success: function (response) {
      

             var Res = response.d;
            DayPerPrice.value = Res;
       


        },
        error: function (err) {
            console.log(err);
        },
        complete: function () {

        }
    })
}

function AddBooking(ClientUserId, NoBookingValue, Id) {
 
 
    var formData = new FormData();

    formData.append("RegistrationId",ClientUserId);
    formData.append("BookingNo",NoBookingValue);
    formData.append("PostVehicleId",Id);
    formData.append("Pickdate",TxtPickDate.value);
    formData.append("EndDate",TxtEndDate.value);
    formData.append("TotalDays",TxtTotalDay.value);
    formData.append("paymentMethod",DropPayment.value);
    formData.append("TotalRant",TxtTotalRent.value);
    formData.append("file1", $("#FileUploadIdProofImage")[0].files[0]);
    formData.append("BookingStatus",TxtBookingStatus.value);


    $.ajax({
        method: "POST",
        url: "/WebServices/BookingWebService.asmx/InsertBooking",
        data: formData,
        cache: false,
        contentType: false,
        processData: false,
        success: function (response) {
         
        
            TxtPickDate.value = "";
            TxtEndDate.value = "";
            TxtTotalDay.value = "";
            DayPerPrice.value = "";
            DropPayment.value = "";
            TxtTotalRent.value = "";

            alert("Insert Data");
            

        },
        error: function(err){

            console.log(err);
        },
         complete: function () {
         
            // var AddProdPhotosId = new URLSearchParams(window.location.search)
            
            
          debugger
            const MyWindow = window.open("Invoice.aspx?BillNo=" + NoBookingValue, "PageName", "width=500,height=500, left=500,top=150");
            
        
        }
    });
}