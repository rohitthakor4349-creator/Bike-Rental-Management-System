function FillVehicleType() {


  
    $.ajax({

        method: "POST",
        url: "/WebServices/MasterClientWebService.asmx/SelectVehicleType",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
   
        success: function (response) {
       
            var res = JSON.parse(response.d);
             $("#menu").empty();
       console.log(res);

            for (const item of res) {

                
                
                var row = `
                       <li><a href="Shop.aspx?VehiId=${item.VehicleTypeId}">${item.VehicleTypeName}</a>
                      
                       </li>`;
                 $("#menu").append(row);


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

function FindVehicle(Id) {
    
     var TransferObj = {

        VehicleTypeId: Id
    };

    $.ajax({
       
        method: "POST",
        url: "/WebServices/MasterClientWebService.asmx/FindVehicleType",
        contentType: "application/json; charset=UTF-8",
        dataType: 'json',
        data: JSON.stringify(TransferObj),
        success: function (response) {

            var res = JSON.parse(response.d);

           console.log(res);
            $("#Product").empty();
            console.log(res);

            for (const item of res) {

                
                
                var row = `
                
                        <div class="product-width col-md-6 col-xl-4 col-lg-6">
                                          <div class="product-wrapper mb-35">
                                                <div class="product-img">
                                                    <a href="product-details.html">
                                                        <img src="${item.Image1}" alt="">
                                                    </a>
                                                    <div class="product-item-dec">
                                                        <ul>
                                                            <li>2018</li>
                                                            <li>MANUAL</li>
                                                            <li>PETROL</li>
                                                            <li>270 CC</li>
                                                        </ul>
                                                    </div>
                                                    <div class="product-action">
                                                        <a class="action-plus-2 p-action-none" title="Add To Cart" href="VehicleDetailes.aspx?PostVehiId=${item.PostVehicleId}">
                                                            <i class=" ti-shopping-cart"></i>
                                                        </a>
                                                        <a class="action-cart-2" title="Wishlist" href="#">
                                                            <i class=" ti-heart"></i>
                                                        </a>
                                                        <a class="action-reload" title="Quick View" data-bs-toggle="modal" data-bs-target="#exampleModal" href="#">
                                                            <i class=" ti-zoom-in"></i>
                                                        </a>
                                                    </div>
                                                    <div class="product-content-wrapper">
                                                        <div class="product-title-spreed">
                                                            <h4><a href="product-details.html">${item.VehicleTitle}</a></h4>
                                                            <span>6600 RPM</span>
                                                        </div>
                                                        <div class="product-price">
                                                            <h6>PerDayRant: <span>${item.PerdayPrice}</span></h6>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="product-list-details">
                                                    <h2><a href="product-details.html">Gloriori GSX 250 R</a></h2>
                                                    <div class="quick-view-rating">
                                                        <i class="fa fa-star reting-color"></i>
                                                        <i class="fa fa-star reting-color"></i>
                                                        <i class="fa fa-star reting-color"></i>
                                                        <i class="fa fa-star reting-color"></i>
                                                        <i class="fa fa-star reting-color"></i>
                                                    </div>
                                                    <div class="product-price">
                                                        <span>$2549</span>
                                                    </div>
                                                    <p>Lorem ipsum dolor sit amet, consectetur adipic it, sed do eiusmod tempor incididunt ut labore et dolore mag aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo it. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur.</p>
                                                    <div class="shop-list-cart">
                                                        <a href="cart.html"><i class="ti-shopping-cart"></i> Add to cart</a>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                `;
            $("#Product").append(row);


        }
        },
        error: function (err) {

            console.log(err);
        }


    });
}