namespace EventTicketingAPI_Clean.Utilities;

public class MailUtils
{
    public static string GetEmailWrapper(string title, string content)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
<meta charset='utf-8'>
<meta name='viewport' content='width=device-width, initial-scale=1.0'>
<title>{title}</title>

<style>

body {{
    margin:0;
    padding:40px 20px;
    background:#F4F6FB;
    font-family:'Segoe UI',Tahoma,Geneva,Verdana,sans-serif;
    color:#2D3748;
}}

.wrapper {{
    width:100%;
}}

.container {{
    max-width:650px;
    margin:auto;
    background:#FFFFFF;
    border-radius:18px;
    overflow:hidden;
    box-shadow:0 10px 30px rgba(0,0,0,.08);
}}

.header {{
    background:#4B5694;
    padding:35px;
    text-align:center;
}}

.header h1 {{
    margin:0;
    color:#FFFFFF;
    font-size:28px;
    font-weight:700;
}}

.header p {{
    margin-top:10px;
    color:#E8EBFF;
    font-size:15px;
}}

.content {{
    padding:40px 35px;
}}

.content h2 {{
    color:#4B5694;
    margin-top:0;
}}

.content p {{
    line-height:1.8;
    color:#4A5568;
}}

.details-table {{
    width:100%;
    border-collapse:collapse;
    margin-top:25px;
    border:1px solid #E8ECF5;
    border-radius:10px;
    overflow:hidden;
}}

.details-table th {{
    background:#F7F8FC;
    color:#4B5694;
    text-align:left;
    padding:14px;
    width:40%;
    border-bottom:1px solid #E8ECF5;
}}

.details-table td {{
    padding:14px;
    border-bottom:1px solid #E8ECF5;
    color:#2D3748;
}}

.details-table tr:last-child th,
.details-table tr:last-child td {{
    border-bottom:none;
}}

.amount-highlight {{
    display:block;
    text-align:center;
    margin:30px auto;
    background:#EEF1FF;
    color:#4B5694;
    font-size:30px;
    font-weight:bold;
    padding:18px;
    border-radius:12px;
    border-left:6px solid #4B5694;
}}

.footer {{
    background:#F8F9FC;
    text-align:center;
    padding:25px;
    font-size:13px;
    color:#718096;
    border-top:1px solid #E8ECF5;
}}

.badge {{
    display:inline-block;
    background:#4B5694;
    color:#FFFFFF;
    padding:6px 14px;
    border-radius:50px;
    font-size:12px;
    font-weight:600;
}}

.success {{
    color:#16A34A;
    font-weight:bold;
}}

.danger {{
    color:#DC2626;
    font-weight:bold;
}}

</style>

</head>

<body>

<div class='wrapper'>

<div class='container'>

<div class='header'>
<h1>TicketFlow</h1>
<p>Fast • Secure • Event Ticketing Platform</p>
</div>

<div class='content'>

{content}

</div>

<div class='footer'>
<strong>TicketFlow</strong>

© {{DateTime.UtcNow.Year}} TicketFlow. All rights reserved.<br><br>

    This is an automated security notification.<br>

    Please do not reply directly to this email.

    </div>

    </div>

    </div>

    </body>

    </html>";

    }

    
    public static string GetWelcomeEmailHtml(
        string customerName,
        string role)
    {
        var title = "Welcome to TicketFlow";
    
        var content = $@"
    <div style='text-align:center;margin-bottom:30px;'>
    
    <div style='font-size:60px;'>🎉</div>
    
    <h2>Welcome, {customerName}!</h2>
    
    <p style='color:#6B7280;'>
    
    Your TicketFlow account has been created successfully.
    
    </p>
    
    </div>
    
    <table class='details-table'>
    
    <tr>
    
    <th>Name</th>
    
    <td>{customerName}</td>
    
    </tr>
    
    <tr>
    
    <th>Role</th>
    
    <td>{role}</td>
    
    </tr>
    
    <tr>
    
    <th>Status</th>
    
    <td><span class='badge'>ACTIVE</span></td>
    
    </tr>
    
    <tr>
    
    <th>Date Joined</th>
    
    <td>{DateTime.UtcNow:f} (UTC)</td>
    
    </tr>
    
    </table>
    
    <div style='margin-top:30px;
    padding:18px;
    background:#F8F9FC;
    border-left:4px solid #4B5694;
    border-radius:10px;'>
    
    <strong style='color:#4B5694;'>
    
    Welcome to TicketFlow
    
    </strong>
    
    <p style='margin-top:10px;margin-bottom:0;'>
    
    You can now create events (Organizers) or book tickets (Attendees).
    
    Thank you for joining TicketFlow.
    
    </p>
    
    </div>";
    
        return GetEmailWrapper(title, content);
    }
    
    
    public static string GetBookingEmailHtml(
        string customerName,
        string eventName)
    {
        var title = "Booking Successful";

        var content = $@"
<div style='text-align:center; margin-bottom:30px;'>
    <div style='font-size:55px;'>🎟️</div>
    <h2 style='margin-bottom:10px;'>Booking Confirmed!</h2>

    <p style='color:#6B7280;'>
        Hello <strong>{customerName}</strong>,
        your ticket has been booked successfully.
    </p>
</div>

<table class='details-table'>

<tr>
<th>Event</th>
<td>{eventName}</td>
</tr>

<tr>
<th>Status</th>
<td>
<span class='badge'>BOOKED</span>
</td>
</tr>

<tr>
<th>Booking Date</th>
<td>{DateTime.UtcNow:f} (UTC)</td>
</tr>

</table>

<div style='margin-top:30px;
padding:18px;
background:#F8F9FC;
border-left:4px solid #4B5694;
border-radius:10px;'>

<strong style='color:#4B5694;'>Ticket Information</strong>

<p style='margin-top:10px;margin-bottom:0;'>

Thank you for choosing TicketFlow.
Your booking has been confirmed and your seat has been reserved.

</p>

</div>";

        return GetEmailWrapper(title, content);
    }

    public static string GetTransferEmailHtml(
        string customerName,
        string eventName)
    {
        var title = "Ticket Transferred";

        var content = $@"
<div style='text-align:center; margin-bottom:30px;'>
    <div style='font-size:55px;'>🎁</div>

    <h2 style='margin-bottom:10px;'>You've Received a Ticket!</h2>

    <p style='color:#6B7280;'>
        Hello <strong>{customerName}</strong>,
        a ticket has been transferred to you.
    </p>
</div>

<table class='details-table'>

<tr>
<th>Event</th>
<td>{eventName}</td>
</tr>

<tr>
<th>Status</th>
<td>
<span class='badge'>ACTIVE</span>
</td>
</tr>

<tr>
<th>Transfer Date</th>
<td>{DateTime.UtcNow:f} (UTC)</td>
</tr>

</table>

<div style='margin-top:30px;
padding:18px;
background:#F8F9FC;
border-left:4px solid #4B5694;
border-radius:10px;'>

<strong style='color:#4B5694;'>Enjoy Your Event!</strong>

<p style='margin-top:10px;margin-bottom:0;'>

This ticket is now registered under your account.
We hope you have a wonderful experience.

</p>

</div>";

        return GetEmailWrapper(title, content);
    }

    public static string GetCancellationEmailHtml(
        string customerName,
        string eventName)
    {
        var title = "Ticket Cancelled";

        var content = $@"
    <div style='text-align:center; margin-bottom:30px;'>
        <div style='font-size:55px;'>❌</div>
        <h2 style='margin-bottom:10px;'>Ticket Cancelled</h2>
        <p style='color:#6B7280;'>
            Hello <strong>{customerName}</strong>, your ticket has been cancelled successfully.
        </p>
    </div>

    <table class='details-table'>
        <tr>
            <th>Event</th>
            <td>{eventName}</td>
        </tr>

        <tr>
            <th>Status</th>
            <td><span class='danger'>Cancelled</span></td>
        </tr>

        <tr>
            <th>Date</th>
            <td>{DateTime.UtcNow:f} (UTC)</td>
        </tr>
    </table>

    <div style='margin-top:30px;
                padding:18px;
                background:#FEF2F2;
                border-left:4px solid #DC2626;
                border-radius:10px;'>

        <strong style='color:#DC2626;'>Cancellation Notice</strong>

        <p style='margin-top:10px; margin-bottom:0;'>
            Your ticket has been cancelled successfully and can no longer be used
            to gain entry to the event. If this cancellation was not initiated by
            you, please contact support immediately.
        </p>

    </div>";

        return GetEmailWrapper(title, content);
    
    }
}