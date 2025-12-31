function AddAdminRegistration() {

    var Gen = ""

    if (RdoMale.checked == true) {

        Gen = RdoMale.value;
    }
    else if (RdoFemale.checked == true) {

        Gen = RdoFemale.value;
    }
    var TransferObj = {
        UserName: txtUserName.value,
        Email: txtEmail.value,
        Password: txtpassword.value,
        Mobile: txtMobile.value,
        Gender: Gen

    };

    $.ajax({

        method: "POST",
        url: "/WebServices/AdminLoginWebService.asmx/AdminRegistration",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(TransferObj),
        success: function (response) {

            var res = response.d;
            alert(res);
            txtUserName.value = "";
            txtMobile.value = "";
            txtpassword.value = "";
            txtMobile.value = "";
            Gen.value = "";


            console.log(res);
        },
        error: function (err) {

            console.log(err);
        },
        complete: function () {
            if (res == "SuccessFully Insert Date!") {

                window.location.href = "AdminLogin.aspx";
            }
        }



    });

}