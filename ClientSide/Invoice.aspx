<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Invoice.aspx.cs" Inherits="ClientSide_Invoice" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="license" href="https://www.opensource.org/licenses/mit-license/">
    <link href="assets/css/bootstrap.min.css" rel="stylesheet" />
    <link href="assets/css/Invoice.css" rel="stylesheet" />

    <script src="https://cdnjs.cloudflare.com/ajax/libs/jspdf/2.4.0/jspdf.umd.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/html2canvas/1.4.1/html2canvas.min.js"></script>
    <script src="assets/js/Invoice.js"></script>
</head>
<body>
    <div id="content">
        <header>
    <h1>Invoice</h1>
    <address contenteditable>
       <label id="LblName"></label>
      <p>101 E. Chapman Ave<br>Orange, CA 92866</p>
      <p>(800) 555-1234</p>
    </address>
    <span><img alt="" src="http://www.jonathantneal.com/examples/invoice/logo.png"><input type="file" accept="image/*"></span>
  </header>
        <article>
    <h1>Recipient</h1>
    <address contenteditable>
      <p>Some Company<br>c/o Some Guy</p>
    </address>
    <table class="meta">
      <tr>
        <th><span contenteditable>Invoice #</span></th>
        <td><input type="text" name="TxtInVoice" id="TxtInVoice"  disabled /></td>
      </tr>
      <tr>
        <th><span contenteditable>Date</span></th>
        <td><input type="text" name="TxtData" id="TxtData" disabled /></td>
      </tr>
      <tr>
        <th><span contenteditable>Amount Due</span></th>
        <td><input type="text" name="TxtAmountDue"  id="TxtAmountDue" disabled /></td>
      </tr>
    </table>
    <table class="inventory">
      <thead>
        <tr>
          <th><span contenteditable>VehicleTitle</span></th>
          <th><span contenteditable>PickDate</span></th>
          <th><span contenteditable>EndDate</span></th>
          <th><span contenteditable>TotalDay</span></th>
          <th><span contenteditable>PaymentMethod</span></th>
          <th><span contenteditable>IdProof</span></th>
          <th><span contenteditable>BookingStatus</span></th>
        </tr>
      </thead>
      <tbody>
        <tr>
          <td><a class="cut">-</a><label id="LblVehicleTitle"></label></td>
          <td><label id="LblPickDate"></label></td>
          <td><label id="LblEndDate"></label></td>
          <td><label id="LblTotalDay"></label></td>
          <td><label id="LblPaymentMethod"></label></td>
          <td><img  id="ImgIdProof" width="100" height="100" /></td>
          <td><label id="LblBookingStatus"></label></td>
        </tr>
      </tbody>
    </table>
    <a class="add">+</a>
    <table class="balance">
      <tr>
        <th><span contenteditable>Total</span></th>
        <td><label id="LblTotalAmount"></label></td>
      </tr>
      <tr>
        <th><span contenteditable>Amount Paid</span></th>
        <td><label id="LblPaidAmount"></label></td>
      </tr>
      <tr>
        <th><span contenteditable>Balance Due</span></th>
        <td><label id="LblBalanceDue"></label></td>
      </tr>
    </table>
  </article>

        <div class="footer my-5 text-center">
            <button class="btn btn-primary p-2 mx-5">Print</button>
            <button class="btn btn-danger" onclick="downloadPDF()">Download</button>
            <button class="btn btn-danger">OrderCancle</button>
        </div>

        <aside>
    <h1><span contenteditable>Additional Notes</span></h1>
    <div contenteditable>
      <p>A finance charge of 1.5% will be made on unpaid balances after 30 days.</p>
    </div>
  </aside>
    </div>

    <script src="../JS/jquery-3.7.1.min.js"></script>

    <script src="ClientAjaxCall/Invoice.js"></script>

    <script>
        window.onload = function()
        {

            var QS = new URLSearchParams(window.location.search);
      
            var No = QS.get("BillNo");
            var id = QS.get("BillId");
            if (QS.has("BillNo") == true) {
                BillDetails(No);

            }
            else if (QS.has("BillId") == true) {
         
                BookingOrder(id);
    
            }
        }
     
        async function downloadPDF() {
       
            const { jsPDF } = window.jspdf;
        const pdf = new jsPDF('p', 'mm', 'a4');

        // Target the content div
        const content = document.getElementById('content');
        const canvas = await html2canvas(content);
        const imgData = canvas.toDataURL('image/png');

        const imgWidth = 200; // A4 width in mm
        const imgHeight = (canvas.height * imgWidth) / canvas.width;

        pdf.addImage(imgData, 'PNG', 0, 0, imgWidth, imgHeight);
        pdf.save("InvoiceBill.pdf");
        }
        
        
        // function btncancle() {
          
        //     if (LblBookingStatus.innerHTML == "Pending") {
              
        //       LblBookingStatus.innerHTML = "Cancle";
        //     }
        // }
    </script>

</body>

</html>
