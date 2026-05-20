namespace BloodConnect.Models;

public class DonationAppointment
{
    public int AppointmentId { get; set; }
    public int DonorId { get; set; }
    public int? RequestId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string BloodGroup { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string ReceiverPhone { get; set; } = string.Empty;
}
