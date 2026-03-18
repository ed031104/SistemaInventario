<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Error404.aspx.cs" Inherits="SistemaInventario.Error404" %>


<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <title>Página no encontrada - 404</title>
    <style>
        /* Reset básico */
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }

        body {
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
            background: #f7f7f7;
            color: #333;
            text-align: center;
        }

        .container {
            max-width: 600px;
            padding: 20px;
        }

        h1 {
            font-size: 10rem;
            font-weight: bold;
            color: #ff6b6b;
        }

        h2 {
            font-size: 2rem;
            margin-bottom: 20px;
        }

        p {
            font-size: 1.1rem;
            margin-bottom: 30px;
            color: #555;
        }

        a.button {
            display: inline-block;
            padding: 12px 30px;
            background-color: #ff6b6b;
            color: #fff;
            text-decoration: none;
            border-radius: 6px;
            transition: background-color 0.3s ease;
            font-weight: bold;
        }

        a.button:hover {
            background-color: #ff4c4c;
        }

        @media(max-width: 500px) {
            h1 {
                font-size: 6rem;
            }

            h2 {
                font-size: 1.5rem;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>404</h1>
            <h2>Página no encontrada</h2>
            <p>Lo sentimos, pero la página que buscas no existe o ha sido movida.</p>
            <a class="button" href="Default.aspx">Regresar al inicio</a>
        </div>
    </form>
</body>
</html>