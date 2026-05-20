namespace BloodConnect.Models;

public class BloodRequest
{
    public int RequestId { get; set; }
    public int ReceiverId { get; set; }
    public string ReceiverName { get; set; } = string.Empty;
    public string BloodGroup { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime RequestDate { get; set; }
    public string ReceiverPhone { get; set; } = string.Empty;
    public string DonorPhone { get; set; } = string.Empty;
    public string DonorName { get; set; } = string.Empty;
    public string ScheduleStatus { get; set; } = string.Empty;
}
