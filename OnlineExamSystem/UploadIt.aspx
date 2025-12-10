<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UploadIt.aspx.cs" Inherits="OnlineExamSystem.UploadIt" %>


<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Upload</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 0;
            background-color: #f4f4f4;
            background-image: url("Images/Wallpaper6.jpg");
        }

        .container {
            max-width: 600px;
            margin: 50px auto;
            background: #fff;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
        }

        h1 {
            text-align: center;
            color: #333;
        }

        label {
            display: block;
            margin-top: 15px;
            font-weight: bold;
            color: #555;
        }

        input[type="file"],
        select,
        textarea {
            width: 100%;
            padding: 10px;
            margin-top: 5px;
            border: 1px solid #ccc;
            border-radius: 4px;
        }

        textarea {
            resize: vertical;
            height: 80px;
        }

        button {
            width: 100%;
            padding: 12px;
            margin-top: 20px;
            background-color: #28a745;
            color: white;
            border: none;
            border-radius: 4px;
            font-size: 16px;
            cursor: pointer;
        }

            button:hover {
                background-color: #218838;
            }
    </style>
</head>
<body>
    <div class="container">
        <h1>UploadIt</h1>
        <form runat="server">
            <label for="fileUpload">Upload Photo/Video</label>
            <asp:FileUpload type="file" ID="FileUpload" name="fileUpload" accept="image/*,video/*" AllowMultiple="true" runat="server" />
            <label for="teamName">Select Your Team</label>
            <asp:DropDownList ID="teamName" runat="server" AutoPostBack="false">
                <asp:ListItem Text="Select your team" Value="" Disabled="True" Selected="True" />
                <asp:ListItem Text="Team Dominators" Value="Team Dominators" />
                <asp:ListItem Text="Team Mavericks" Value="Team Mavericks" />
                <asp:ListItem Text="Team Blaze" Value="Team Blaze" />
                <asp:ListItem Text="Team Garuda" Value="Team Garuda" />
            </asp:DropDownList>

            <label for="eventName">Select Event</label>
            <asp:DropDownList ID="eventName" runat="server" AutoPostBack="false">
                <asp:ListItem Text="Select Event" Value="" Disabled="True" Selected="True" />
                <asp:ListItem Text="State Day" Value="State Day" />
                <asp:ListItem Text="Bollywood Day" Value="Bollywood Day" />
                <asp:ListItem Text="Twin Day" Value="Twin Day" />
                <asp:ListItem Text="No Bag Pack Day" Value="No Bag Pack Day" />
                <asp:ListItem Text="Jhenga" Value="Jhenga" />
            </asp:DropDownList>
            
            <asp:Button ID="UploadBtn" runat="server" Text="Upload" OnClick="Upload_Click"/>

        </form>
    </div>
</body>
</html>

