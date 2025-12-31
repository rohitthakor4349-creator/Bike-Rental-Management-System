<%@ Page Title="" Language="C#" MasterPageFile="~/ClientSide/ClientMasterPage.master" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="ClientSide_Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" runat="Server">
    <div class="breadcrumb-area pt-255 pb-130" style="background-image: url(assets/img/banner/banner-4.jpg)">
        <div class="container-fluid">
            <div class="breadcrumb-content text-center">
                <h2>register</h2>
                <ul>
                    <li>
                        <a href="#">home</a>
                    </li>
                    <li>register</li>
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
                                <h4>Login </h4>
                            </a>
                        </div>
                        <div class="tab-content">

                            <div id="lg1" class="tab-pane active">
                                <div class="login-form-container">
                                    <div class="login-form">
                                        <form action="#" method="post">
                                            <input type="email" name="Email" id="txtEmail" placeholder="Email">
                                            <input type="password" name="user-password" id="txtPassword" placeholder="Password">
                                            <div class="button-box">
                                                <div class="login-toggle-btn">
                                                    <input type="checkbox">
                                                    <label>Remember me</label>
                                                    <a href="#">Forgot Password?</a>
                                                </div>
                                                <button type="submit" id="btnlogin" onclick="loginUser()" class="btn-style cr-btn"><span>Login</span></button>
                                            </div>
                                            <div class="mt-3 text-center">
                                                Don,t have an account? <a href="Registration.aspx" class="text-primary">Registration Now</a>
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
  
    <script src="ClientAjaxCall/Login.js"></script>
</asp:Content>

