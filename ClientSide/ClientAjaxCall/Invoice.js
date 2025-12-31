function BillDetails(Id) {
   
    var ArrTransferBookingDataDataObj = {
        BillNoId: Id,
    };


    $.ajax({
        method: "POST",
        url: "/WebServices/InvoiceWebService.asmx/BookDetaile",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(ArrTransferBookingDataDataObj),
        success: function (response) {
          

            var Res = JSON.parse(response.d)[0];

            LblName.innerHTML = Res.UserName
            LblVehicleTitle.innerHTML = Res.VehicleTitle
            LblPickDate.innerHTML = Res.Pickdate
            LblEndDate.innerHTML = Res.EndDate
            LblTotalDay.innerHTML = Res.TotalDays
            LblPaymentMethod.innerHTML = Res.paymentMethod
            ImgIdProof.src = Res.IdProofimg
            LblBookingStatus.innerHTML = Res.BookingStatus

            LblTotalAmount.innerHTML = "₹ " + Res.TotalRant;
            LblPaidAmount.innerHTML = "₹ " + Res.TotalRant;

            if (Res.PayMentMethod == "Cash") {
                LblBalanceDue.innerHTML = "₹ 0";
            }
            else {
                LblBalanceDue.innerHTML = "₹ " + Res.TotalRent;
            }

            TxtInVoice.value = Res.BookingNo;
            const max = new Date(Res.EntryDate);
            var DateValue = max.getDate() + "/" + parseInt(max.getMonth() + 1) + "/" + max.getFullYear();
            TxtAmountDue.value = "₹ " + Res.TotalRant
            TxtData.value = DateValue;
            console.log(Res);


        },
        error: function (err) {
            console.log(err);
        },
        complete: function () {

        }
    })
}

function BookingOrder(Id) {
  
    var ArrTransferBookingDataDataObj = {
        BillNoId: Id,
    };


    $.ajax({
        method: "POST",
        url: "/WebService/InvoiceWebService.asmx/BookingMyOrder",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(ArrTransferBookingDataDataObj),
        success: function (response) {
 

            var Res = JSON.parse(response.d)[0];

            LblName.innerHTML = Res.UserName
            LblVehicleTitle.innerHTML = Res.VehicleTitle
            LblPickDate.innerHTML = Res.Pickdate
            LblEndDate.innerHTML = Res.EndDate
            LblTotalDay.innerHTML = Res.TotalDays
            LblPaymentMethod.innerHTML = Res.paymentMethod
            ImgIdProof.src = Res.IdProofimg
            LblBookingStatus.innerHTML = Res.BookingStatus

            LblTotalAmount.innerHTML = "₹ " + Res.TotalRant;
            LblPaidAmount.innerHTML = "₹ " + Res.TotalRant;

            if (Res.paymentMethod == "Cash") {
                LblBalanceDue.innerHTML = "₹ 0";
            }
            else {
                LblBalanceDue.innerHTML = "₹ " + Res.TotalRant;
            }

            TxtInVoice.value = Res.BookingNo;
            const max = new Date(Res.EntryDate);
            var DateValue = max.getDate() + "/" + parseInt(max.getMonth() + 1) + "/" + max.getFullYear();
            TxtAmountDue.value = "₹ " + Res.TotalRant
            TxtData.value = DateValue;
            console.log(Res);


        },
        error: function (err) {
            console.log(err);
        },
        complete: function () {

        }
    })
}