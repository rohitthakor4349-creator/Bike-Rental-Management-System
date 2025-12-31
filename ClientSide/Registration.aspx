<%@ Page Title="" Language="C#" MasterPageFile="~/ClientSide/ClientMasterPage.master" AutoEventWireup="true" CodeFile="Registration.aspx.cs" Inherits="ClientSide_Registration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" runat="Server">
    <div class="breadcrumb-area pt-255 pb-130" style="background-image: url(assets/img/banner/banner-4.jpg)">
        <div class="container-fluid">
            <div class="breadcrumb-content text-center">
                <h2>login / register</h2>
                <ul>
                    <li>
                        <a href="#">home</a>
                    </li>
                    <li>login register</li>
                </ul>
            </div>
        </div>
    </div>
    <div class="login-register-area ptb-130">
        <div class="container">
            <div class="row">
                <div class="col-lg-7 ms-auto me-auto">
                    <div class="login-register-wrapper">
                        <div class="login-register-tab-list nav">
                           
                            <a data-bs-toggle="tab" href="#lg2">
                                <h4>register </h4>
                            </a>
                        </div>
                        <div class="tab-content">

                            <div id="lg2" class="tab-pane active">
                                <div class="login-form-container">
                                    <div class="login-form">
                                        <form action="#" method="post">
                                            <input type="text" name="user-name" id="txtUserName" placeholder="Username">
                                            <input name="user-email" placeholder="Email" id="txtEmail" type="email">
                                            <input type="password" name="user-password" id="txtpassword" placeholder="Password">
                                            <input type="text" name="Mobile" id="txtMobile" placeholder="MobileNo" />
                                            <input type="radio" name="Gender" id="RdoMale" value="Male" />Male
                                            <input type="radio" name="Gender" id="RdoFemale" value="Female" />Female
                                            <div class="button-box mt-5">
                                                <button type="submit" onclick="AddRegisterData()" class="btn-style cr-btn" id="btnSubmit"><span>Register</span></button>
                                            </div>
                                            <div class="mt-3 text-center">
                                                Already have an account?  <a href="Login.aspx" class="text-primary">Login Here</a>
                                            </div>
                                        </form>
                                    </div>
                                </div>

                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceJavaScript" runat="Server">
    <script src="../JS/jquery-3.7.1.min.js"></script>
    <script src="ClientAjaxCall/Registration.js"></script>
   
</asp:Content>

