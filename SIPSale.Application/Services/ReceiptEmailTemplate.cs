using SIPSale.Application.Dtos.Bookings;

namespace SIPSale.WebAPI.CustomService
{
  public static class ReceiptEmailTemplate
  {
    public static string GenerateBookingReceipt(BookingResponse booking)
    {
      var addOnsSection = booking.BookingAddOns != null && booking.BookingAddOns.Any()
        ? $@"
        <tr>
          <td class='responsive-padding'>
            <h3>Add-Ons</h3>
            <table cellpadding='0' cellspacing='0' border='0'>
              <tr>
                <th>Item</th>
                <th align='right'>Total</th>
              </tr>
              {string.Join("", booking.BookingAddOns.Select(a => $@"
              <tr>
                <td>
                  <span style='font-weight:600;'>{a.AddOnName}</span><br>
                  <span>Qty: {a.Quantity} × {a.CurrencyName}{a.UnitPrice:N2}</span>
                </td>
                <td align='right'>
                  {a.CurrencyName}{a.TotalPrice:N2}
                </td>
              </tr>
              "))}
            </table>
          </td>
        </tr>"
        : "";

      var addOnOptionsSection = booking.BookingAddOnOptions != null && booking.BookingAddOnOptions.Any()
        ? $@"
        <tr>
          <td class='responsive-padding'>
            <h3>Add-On Options</h3>
            <table cellpadding='0' cellspacing='0' border='0'>
              <tr>
                <th>Item</th>
                <th align='right'>Total</th>
              </tr>
              {string.Join("", booking.BookingAddOnOptions.Select(o => $@"
              <tr>
                <td>
                  <span style='font-weight:600;'>{o.AddOnOptionName}</span><br>
                  <span>Qty: {o.Quantity} × {o.CurrencyName}{o.UnitPrice:N2}</span>
                </td>
                <td align='right'>
                  {o.CurrencyName}{(o.Quantity * o.UnitPrice):N2}
                </td>
              </tr>
              "))}
            </table>
          </td>
        </tr>"
        : "";

      return $@"<!DOCTYPE html>
<html lang='en'>
<head>
  <meta charset='UTF-8'>
  <meta name='viewport' content='width=device-width, initial-scale=1.0'>
  <meta http-equiv='X-UA-Compatible' content='IE=edge'>
  <title>Booking Receipt - TNT Beach House</title>
  <style>
    body {{
      margin: 0;
      padding: 0;
      font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Arial, sans-serif;
      background-color: #f5f5f5;
      color: #212529;
      -webkit-font-smoothing: antialiased;
      -moz-osx-font-smoothing: grayscale;
    }}

    .email-wrapper {{
      width: 100%;
      background-color: #f5f5f5;
      padding: 16px 0;
    }}

    .email-container {{
      max-width: 600px;
      margin: 0 auto;
      background-color: #ffffff;
      border-radius: 10px;
      overflow: hidden;
      box-shadow: 0 2px 8px rgba(0,0,0,0.08);
    }}

    h2, h3 {{
      margin: 0 0 8px;
      font-weight: 600;
      color: #212529;
    }}

    h2 {{
      font-size: 22px;
    }}

    h3 {{
      font-size: 16px;
      border-bottom: 2px solid #6764ff;
      padding-bottom: 6px;
    }}

    .responsive-padding {{
      padding: 16px;
    }}

    .info-row {{
      display: flex;
      justify-content: space-between;
      margin-bottom: 6px;
    }}

    .info-label {{
      color: #6c757d;
      font-size: 13px;
    }}

    .info-value {{
      color: #212529;
      font-size: 13px;
      font-weight: 600;
      text-align: right;
    }}

    table {{
      border-collapse: collapse;
      width: 100%;
    }}

    table th {{
      text-align: left;
      background: #6764ff;
      color: #fff;
      padding: 10px;
      font-size: 13px;
      font-weight: 600;
    }}

    table td {{
      padding: 10px;
      font-size: 13px;
      color: #495057;
      border-bottom: 1px solid #e9ecef;
    }}

    .summary-table {{
      background: #f8f9fa;
      border-radius: 6px;
      padding: 10px;
    }}

    .summary-table td {{
      padding: 6px 0;
    }}

    .footer {{
      background: #f8f9fa;
      padding: 20px;
      text-align: center;
      border-top: 3px solid #6764ff;
    }}

    .footer p {{
      margin: 4px 0;
      font-size: 13px;
      color: #6c757d;
    }}

    .footer a {{
      color: #6764ff;
      text-decoration: none;
    }}

    @media only screen and (max-width: 600px) {{
      .email-container {{
        border-radius: 0;
        box-shadow: none;
      }}
      .responsive-padding {{
        padding: 14px !important;
      }}
      .info-label, .info-value, table th, table td {{
        font-size: 12px !important;
      }}
      h2 {{
        font-size: 18px !important;
      }}
      h3 {{
        font-size: 14px !important;
      }}
    }}
  </style>
</head>
<body>
  <table class='email-wrapper' cellpadding='0' cellspacing='0' border='0'>
    <tr>
      <td align='center'>
        <table class='email-container' cellpadding='0' cellspacing='0' border='0'>

          <!-- Header -->
          <tr>
            <td style='background:linear-gradient(135deg,#6764ff 0%,#8e8aff 100%);padding:24px 16px;text-align:center;'>
              <img src='https://app.agabconstruction.com/tntapi/uploads/85e6e0df-06c0-4eee-9f08-5c3b7ec271a6.png' 
                   alt='TNT Beach House' 
                   style='max-height:55px;margin-bottom:10px;display:block;margin-left:auto;margin-right:auto;' />
              <h2 style='color:#fff;'>Booking Receipt</h2>
              <p style='margin:4px 0 0;color:#fff;font-size:13px;opacity:0.9;'>Ref: <b>{booking.BookingNumber}</b></p>
            </td>
          </tr>

          <!-- Reservation Details -->
          <tr>
            <td class='responsive-padding'>
              <h3>Reservation Details</h3>
              <div class='info-row'><span class='info-label'>Room Type:</span><span class='info-value'>{booking.BookingType}</span></div>
              <div class='info-row'><span class='info-label'>Check-in:</span><span class='info-value'>{booking.CheckInDate:MMMM dd, yyyy}</span></div>
              <div class='info-row'><span class='info-label'>Check-out:</span><span class='info-value'>{booking.CheckOutDate:MMMM dd, yyyy}</span></div>
              {(booking.CheckInDate.Value.Date == booking.CheckOutDate.Value.Date ? $@"1 day" : $"{(booking.CheckOutDate.Value - booking.CheckInDate.Value).Days} {( (booking.CheckOutDate.Value - booking.CheckInDate.Value).Days == 1 ? "night" : "nights")}")}
            </td>
          </tr>

          <!-- Guest Details -->
          <tr>
            <td class='responsive-padding'>
              <h3>Guest Details</h3>
              <div class='info-row'><span class='info-label'>Name:</span><span class='info-value'>{booking.VistorName}</span></div>
              <div class='info-row'><span class='info-label'>Email:</span><span class='info-value'>{booking.Email}</span></div>
              <div class='info-row'><span class='info-label'>Phone:</span><span class='info-value'>{booking.VistorPhone}</span></div>
              <div class='info-row'><span class='info-label'>Guests:</span><span class='info-value'>{booking.NumberOfGuests}</span></div>
            </td>
          </tr>

          <!-- Add-Ons & Options -->
          {addOnsSection}
          {addOnOptionsSection}

          <!-- Pricing Summary -->
          <tr>
            <td class='responsive-padding'>
              <h3>Pricing Summary</h3>
              <table class='summary-table'>
                <tr>
                  <td><span style='color:#6c757d;font-size:13px;'>Amount Due:</span></td>
                  <td align='right'><span style='font-weight:600;'>{booking.CurrencyName} {(booking.TotalPrice / (1 + 0.15m)):N2}</span></td>
                </tr>
                <tr>
                  <td><span style='color:#6c757d;font-size:13px;'>Total Paid:</span></td>
                  <td align='right'><span style='font-weight:600;'>0</span></td>
                </tr>
                <tr>
                  <td><span style='color:#6c757d;font-size:13px;'>Balance:</span></td>
                  <td align='right'><span style='font-weight:600;'>{booking.CurrencyName} {(booking.TotalPrice / (1 + 0.15m)):N2}</span></td>
                </tr>
              </table>
            </td>
          </tr>

          <!-- Special Requests -->
          {(string.IsNullOrWhiteSpace(booking.SpecialRequests) ? "" : $@"
          <tr>
            <td class='responsive-padding'>
              <h3>Special Requests</h3>
              <p style='margin:0;color:#6c757d;font-size:13px;line-height:1.6;background:#f8f9fa;padding:10px;border-radius:6px;'>
                {booking.SpecialRequests}
              </p>
            </td>
          </tr>")}

          <!-- Footer -->
          <tr>
            <td class='footer'>
              <p><b>Thank you for booking with TNT Beach House! 🌴</b></p>
              <p>TNT Chalet, Big Ada</p>
              <p>📞 <a href='tel:0548055555'>0548055555</a></p>
              <p>📧 <a href='mailto:tntbeachhouse@gmail.com'>tntbeachhouse@gmail.com</a></p>
              <p>🌐 <a href='https://www.tntbeachhouse.com'>www.tntbeachhouse.com</a></p>
            </td>
          </tr>

        </table>
      </td>
    </tr>
  </table>
</body>
</html>";
    }
    
     public static string GenerateBookingConfirmation(BookingResponse booking)
{
    return $@"<!DOCTYPE html>
<html lang='en'>
<head>
  <meta charset='UTF-8'>
  <meta name='viewport' content='width=device-width, initial-scale=1.0'>
  <meta http-equiv='X-UA-Compatible' content='IE=edge'>
  <title>Booking Confirmation - TNT Beach House</title>
</head>
<body style='margin:0;padding:0;font-family:-apple-system,BlinkMacSystemFont,""Segoe UI"",Arial,sans-serif;background-color:#f5f5f5;color:#212529;'>
  <table width='100%' cellpadding='0' cellspacing='0' border='0' style='background-color:#f5f5f5;padding:24px 0;'>
    <tr>
      <td align='center'>
        <table cellpadding='0' cellspacing='0' border='0' style='max-width:600px;background:#ffffff;border-radius:10px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,0.08);'>

          <!-- Header -->
          <tr>
            <td style='background:linear-gradient(135deg,#6764ff 0%,#8e8aff 100%);padding:24px 16px;text-align:center;'>
              <img src='https://app.agabconstruction.com/tntapi/uploads/85e6e0df-06c0-4eee-9f08-5c3b7ec271a6.png' 
                   alt='TNT Beach House' 
                   style='max-height:55px;margin-bottom:10px;display:block;margin-left:auto;margin-right:auto;' />
              <h2 style='color:#fff;margin:0;'>Booking Confirmed! 🎉</h2>
              <p style='margin:4px 0 0;color:#fff;font-size:13px;opacity:0.9;'>Reference: <b>{booking.BookingNumber}</b></p>
            </td>
          </tr>

          <!-- Body -->
          <tr>
            <td style='padding:24px;background:#f9f9f9;color:#333;'>
              <h2 style='color:#007BFF;margin-top:0;'>Payment Confirmation</h2>
              <p>Dear {booking.VistorName},</p>
              <p>We’ve received your payment for your booking at <strong>TNT Beach House</strong>.</p>

              <p><strong>Booking Details:</strong></p>
              <ul style='padding-left:20px;line-height:1.6;'>
                <li><strong>Reference:</strong> {booking.BookingNumber}</li>
                <li><strong>Check-in:</strong> {booking.CheckInDate:dddd, MMMM dd, yyyy}</li>
                <li><strong>Check-out:</strong> {booking.CheckOutDate:dddd, MMMM dd, yyyy}</li>
                <li><strong>Duration:</strong>{(booking.CheckInDate.Value.Date == booking.CheckOutDate.Value.Date ? $@"1 day" : $"{(booking.CheckOutDate.Value - booking.CheckInDate.Value).Days} {( (booking.CheckOutDate.Value - booking.CheckInDate.Value).Days == 1 ? "night" : "nights")}")}</li>
                <li><strong>Guests:</strong> {booking.NumberOfGuests}</li>
                <li><strong>Amount Paid:</strong> {booking.CurrencyName} {booking.TotalPrice:N2}</li>
              </ul>

              <p>Your reservation is now <strong>fully confirmed</strong>.</p>
              <p>We look forward to hosting you soon!</p>

              {(string.IsNullOrWhiteSpace(booking.SpecialRequests) ? "" : $@"
              <p style='margin-top:16px;'><strong>Special Requests:</strong></p>
              <div style='background:#fff;border:1px solid #e9ecef;padding:10px;border-radius:6px;color:#6c757d;'>{booking.SpecialRequests}</div>")}

              <p style='margin-top:24px;'>Warm regards,<br><strong>TNT Beach House Team</strong></p>
            </td>
          </tr>

          <!-- Footer -->
          <tr>
            <td style='background:#f8f9fa;padding:20px;text-align:center;border-top:3px solid #6764ff;'>
              <p style='margin:4px 0;font-size:13px;color:#6c757d;'><b>Thank you for choosing TNT Beach House 🌴</b></p>
              <p style='margin:4px 0;font-size:13px;color:#6c757d;'>TNT Chalet, Big Ada</p>
              <p style='margin:4px 0;font-size:13px;color:#6c757d;'>📞 <a href='tel:0548055555' style='color:#6764ff;text-decoration:none;'>0548055555</a></p>
              <p style='margin:4px 0;font-size:13px;color:#6c757d;'>📧 <a href='mailto:tntbeachhouse@gmail.com' style='color:#6764ff;text-decoration:none;'>tntbeachhouse@gmail.com</a></p>
              <p style='margin:4px 0;font-size:13px;color:#6c757d;'>🌐 <a href='https://www.tntbeachhouse.com' style='color:#6764ff;text-decoration:none;'>www.tntbeachhouse.com</a></p>
            </td>
          </tr>

        </table>
      </td>
    </tr>
  </table>
</body>
</html>";
}
  };
  
 

}
