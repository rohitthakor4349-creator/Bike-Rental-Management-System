function FillTodayBooking() {


    $.ajax({

        method: "POST",
        url: "/WebServices/DashaboardWebService.asmx/TodayBooking",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',

        success: function (response) {
            debugger;
            var res = JSON.parse(response.d);
            console.log(res)
            TodayBooking.innerHTML = res;

        },
        error: function (err) {

            console.log(err);
        }


    });
}

function FillMonthBooking() {
    
     $.ajax({

        method: "POST",
        url: "/WebServices/DashaboardWebService.asmx/MonthBooking",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',

        success: function (response) {
            debugger;
            var res = JSON.parse(response.d);
            console.log(res)
            MonthBooking.innerHTML = res;

        },
        error: function (err) {

            console.log(err);
        }


    });
}

function FillYearBooking() {
    
     $.ajax({

        method: "POST",
        url: "/WebServices/DashaboardWebService.asmx/YearBooking",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',

        success: function (response) {
           
            var res = JSON.parse(response.d);
            console.log(res)
            YearBooking.innerHTML = res;

        },
        error: function (err) {

            console.log(err);
        }


    });
}

function FillFincialYearBooking() {
    
     $.ajax({

        method: "POST",
        url: "/WebServices/DashaboardWebService.asmx/FincialYearBooking",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',

        success: function (response) {
           
            var res = JSON.parse(response.d);
            console.log(res)
            FincialBooking.innerHTML = res;

        },
        error: function (err) {

            console.log(err);
        }


    });
}