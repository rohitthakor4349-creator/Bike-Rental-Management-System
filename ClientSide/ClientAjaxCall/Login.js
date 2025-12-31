function loginUser() {

    var TransferObj = {

        Email: txtEmail.value,
        password: txtPassword.value,
    };

    $.ajax({

        method: "POST",
        url: "/WebServices/RegistrationWebService.asmx/UserLogin",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(TransferObj),
        success: function (response) {
            
            var UserId = response.d;
            if (parseInt(UserId) > 0) {

                console.log(UserId);
               sessionStorage.setItem("User", UserId);
                window.location.href = "Home.aspx";
            }
            else {
                
                alert("Email or Mobile no is Wrong.")
            }


        },
        error: function (err) {

            console.log(err);
        }



    });

}

