<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="LaliSports.AdminMaster.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Admin Login | Lali Sports</title>

    <!-- Bootstrap CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />

    <!-- FontAwesome -->
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" rel="stylesheet" />

    <!-- Animate.css + WOW.js -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/animate.css/4.1.1/animate.min.css" />
    <script src="https://cdn.jsdelivr.net/npm/wowjs@1.1.3/dist/wow.min.js"></script>

    <!-- Custom Styles -->
    <style>
        body {
            background: linear-gradient(135deg, #1e293b, #0f172a);
            color: #f1f5f9;
            font-family: 'Poppins', sans-serif;
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .login-card {
            background: rgba(255, 255, 255, 0.08);
            backdrop-filter: blur(10px);
            border-radius: 15px;
            padding: 40px;
            box-shadow: 0 0 30px rgba(0, 0, 0, 0.2);
            transition: all 0.4s ease-in-out;
        }

        .login-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 0 40px rgba(0, 0, 0, 0.35);
        }

        .form-control {
            background: rgba(255, 255, 255, 0.1);
            border: none;
            color: white;
        }

        .form-control::placeholder {
            color: #cbd5e1;
        }

        .input-group-text {
            background: rgba(255, 255, 255, 0.1);
            border: none;
            color: #f1f5f9;
        }

        .btn-login {
            background: linear-gradient(45deg, #ef4444, #dc2626);
            border: none;
            font-weight: 600;
            transition: all 0.3s ease;
        }

        .btn-login:hover {
            background: linear-gradient(45deg, #f87171, #ef4444);
            box-shadow: 0 0 15px rgba(239, 68, 68, 0.5);
        }

        .eye-icon {
            cursor: pointer;
        }

        .title {
            font-weight: 700;
            margin-bottom: 10px;
        }

        .subtitle {
            color: #9ca3af;
            font-size: 0.9rem;
            margin-bottom: 30px;
        }

        @media (max-width: 768px) {
            .login-card {
                padding: 25px;
            }
        }
    </style>

    <link rel="shortcut icon" href="../images/logo.png" type="image/png" />
</head>
<body>
    <form id="form1" runat="server" class="w-100">
        <div class="container wow animate__animated animate__fadeInDown">
            <div class="row justify-content-center">
                <div class="col-sm-10 col-lg-6">
                    <div class="login-card text-center">
                        <img src="../images/logo.png" alt="Lali Sports" width="80" class="mb-3 animate__animated animate__pulse animate__infinite" />
                        <h2 class="title">Admin Login</h2>
                        <p class="subtitle">(Restricted Access Only)</p>

                        <asp:Label ID="lbllogmsg" runat="server" CssClass="text-danger fw-bold mb-2 d-block"></asp:Label>
                        <div class="input-group mb-3">
                            <span class="input-group-text"><i class="fa fa-user"></i></span>
                            <asp:TextBox ID="txtemail" runat="server" CssClass="form-control p-3" placeholder="Enter User ID"></asp:TextBox>
                        </div>
                        <div class="input-group mb-4">
                            <span class="input-group-text"><i class="fa fa-lock"></i></span>
                            <asp:TextBox ID="txtpassword" runat="server" CssClass="form-control p-3" TextMode="Password" placeholder="Enter Password"></asp:TextBox>
                            <span class="input-group-text eye-icon" onclick="togglePassword()">
                                <i class="fa fa-eye" id="toggleIcon"></i>
                            </span>
                        </div>
                        <asp:Button ID="btnLogin" runat="server" Text="Login" OnClick="btnLogIn_Click" CssClass="btn btn-login form-control p-3 text-white" />
                    </div>
                </div>
            </div>
        </div>
    </form>
    <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
    <script>
        new WOW().init();

        function togglePassword() {
            const passwordInput = document.getElementById('<%= txtpassword.ClientID %>');
            const toggleIcon = document.getElementById('toggleIcon');
            if (passwordInput.type === 'password') {
                passwordInput.type = 'text';
                toggleIcon.classList.remove('fa-eye');
                toggleIcon.classList.add('fa-eye-slash');
            } else {
                passwordInput.type = 'password';
                toggleIcon.classList.remove('fa-eye-slash');
                toggleIcon.classList.add('fa-eye');
            }
        }
    </script>
</body>
</html>
