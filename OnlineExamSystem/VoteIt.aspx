<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="VoteIt.aspx.cs" Inherits="OnlineExamSystem.VoteIt" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Vote</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 0;
            background-color: #f4f4f4;
            background-image: url("Images/Wallpaper6.jpg");
        }

        .carousel {
         /*   width: 80%;
            margin: 0 auto;
            background-color: rgba(212, 242, 182, 0.8);
            height: 90%;*/
        }

        .carousel-slide {
            text-align: center;
            padding: 20px;
        }

        .photo-container {
            display: flex;
            flex-wrap: wrap;
            justify-content: center;
        }

        .photo-item {
            margin: 10px;
            padding: 10px;
            border: 1px solid #ccc;
            border-radius: 5px;
            text-align: center;
        }

        .voteModal {
            background-color: red;
            height: 50px;
            width: 50px;
        }

        /* Modal Background */
        .modal-background {
            display: none;
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0, 0, 0, 0.5);
            z-index: 9998;
        }

        /* Modal Content */
        .modal-content {
            display: none;
            position: fixed;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            background-color: white;
            padding: 20px;
            box-shadow: 0px 0px 10px rgba(0, 0, 0, 0.5);
            z-index: 9999;
            border-radius: 10px;
            width: 400px;
        }

        /* Close Button */
        .close-button {
            display: block;
            text-align: right;
        }

            .close-button button {
                background-color: red;
                color: white;
                border: none;
                padding: 5px 10px;
                cursor: pointer;
                border-radius: 5px;
            }

                .close-button button:hover {
                    background-color: darkred;
                }

        #voteButton {
            background-color: greenyellow;
        }

        #form1 {
            max-width:80%;
            margin: 50px auto;
            background: #fff;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
        }
    </style>

    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/slick-carousel/1.8.1/slick.css" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.6.0/jquery.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/slick-carousel/1.8.1/slick.min.js"></script>
    <script>
        $(document).ready(function () {
            $('#carousel').slick({
                infinite: true,
                slidesToShow: 1,
                slidesToScroll: 1,
            });
        });

        function showModal(UploadID) {
            document.getElementById('<%= hiddenUploadID.ClientID %>').value = UploadID;
            document.getElementById('modalBackground').style.display = 'block';
            document.getElementById('modalContent').style.display = 'block';

        }

        function closeModal() {
            document.getElementById('modalBackground').style.display = 'none';
            document.getElementById('modalContent').style.display = 'none';
        }

    </script>

</head>
<body>
    <form id="form1" runat="server">
        <div id="carousel" class="carousel" runat="server">
            <asp:Repeater ID="GroupRepeater" runat="server" OnItemDataBound="GroupRepeater_ItemDataBound">
                <ItemTemplate>
                    <div class="carousel-slide">
                        <h2 style="font-size: 50px; color: forestgreen"><%# Eval("Key") %></h2>
                        <div class="photo-container">
                            <asp:Repeater ID="PhotoRepeater" runat="server">
                                <ItemTemplate>
                                    <div class="photo-item">
                                        <img src="data:image/png;base64,<%# Convert.ToBase64String((byte[])Eval("Media")) %>" alt="Photo" style="width: 350px; height: 400px;" />
                                        <p><strong>Team:</strong> <%# Eval("TeamName") %></p>
                                        <asp:Button class="LikeButton" runat="server" Text="Vote" OnClientClick='<%# "showModal(" + Eval("UploadID") + "); return false;" %>' />
                                        <p><strong><%# Eval("voteCount") %></strong> </p>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
        <asp:HiddenField ID="hiddenUploadID" runat="server" />
        <%-- <div>
            <!-- Button to Open Modal -->
            <asp:Button ID="btnOpenModal" runat="server" Text="Open Modal"
                OnClientClick="showModal(); return false;" />
        </div>--%>

        <!-- Modal Background -->
        <div id="modalBackground" class="modal-background" onclick="closeModal()"></div>

        <!-- Modal Content -->
        <div id="modalContent" class="modal-content">
            <div class="close-button">
                <button onclick="closeModal()">X</button>
            </div>
            <div class="modal-header">
                <h5 class="modal-title" id="voteModalLabel"></h5>
            </div>
            <div class="modal-body">
                <label for="employeeComboBox">Select Employee:</label>
                <asp:DropDownList ID="employeeComboBox" runat="server" CssClass="form-control">
                </asp:DropDownList>
            </div>
            <div class="modal-footer">
                <asp:Button ID="voteButton" runat="server" Text="Vote" CssClass="btn btn-primary" OnClick="voteButton_Click" />
            </div>
        </div>
    </form>

</body>
</html>
