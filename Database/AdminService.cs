using System.Data;
using Microsoft.Data.SqlClient;
using BloodConnect.Data;
using BloodConnect.Models;

namespace BloodConnect.Services;

public class AdminService
{
    private readonly DataAccess _database;

    public AdminService(DataAccess database)
    {
        _database = database;
    }

    public IReadOnlyList<Donor> SearchDonors(string? bloodGroup)
    {
        var sql = @"
SELECT
    d.DonorId,
    d.UserId,
    ISNULL(u.Name, '') AS DonorName,
    d.BloodGroup,
    d.Age,
    d.Phone,
    d.Address,
    d.LastDonationDate
FROM Donors d
LEFT JOIN Users u ON u.UserId = d.UserId
WHERE 1 = 1";

        var parameters = new List<SqlParameter>();
        if (!string.IsNullOrWhiteSpace(bloodGroup))
        {
            sql += " AND d.BloodGroup = @BloodGroup";
            parameters.Add(new SqlParameter("@BloodGroup", bloodGroup));
        }

        sql += " ORDER BY d.DonorId;";

        var table = _database.ExecuteQuery(sql, parameters.ToArray());
        return table.Rows.Cast<DataRow>().Select(MapDonor).ToList();
    }

    public bool DeleteDonor(int donorId)
    {
        const string sql = "DELETE FROM Donors WHERE DonorId = @DonorId;";
        return _database.ExecuteNonQuery(sql, new SqlParameter("@DonorId", donorId)) > 0;
    }

    public IReadOnlyList<BloodRequest> SearchRequests(string? status, string? bloodGroup)
    {
        var sql = @"
SELECT
    br.RequestId,
    br.ReceiverId,
    ISNULL(u.Name, '') AS ReceiverName,
    br.BloodGroup,
    br.Quantity,
    br.Status,
    br.RequestDate,
    ISNULL(r.Phone, '') AS ReceiverPhone
FROM BloodRequests br
LEFT JOIN Receivers r ON r.ReceiverId = br.ReceiverId
LEFT JOIN Users u ON u.UserId = r.UserId
WHERE 1 = 1";

        var parameters = new List<SqlParameter>();

        if (!string.IsNullOrWhiteSpace(status))
        {
            sql += " AND br.Status = @Status";
            parameters.Add(new SqlParameter("@Status", status));
        }

        if (!string.IsNullOrWhiteSpace(bloodGroup))
        {
            sql += " AND br.BloodGroup = @BloodGroup";
            parameters.Add(new SqlParameter("@BloodGroup", bloodGroup));
        }

        sql += " ORDER BY br.RequestDate DESC;";

        var table = _database.ExecuteQuery(sql, parameters.ToArray());
        return table.Rows.Cast<DataRow>().Select(MapRequest).ToList();
    }

    public bool UpdateRequestStatus(int requestId, string newStatus)
    {
        if (!IsRequestStatusAllowed(newStatus))
        {
            return false;
        }

        const string sql = @"
UPDATE BloodRequests
SET Status = @Status
WHERE RequestId = @RequestId;";

        return _database.ExecuteNonQuery(
            sql,
            new SqlParameter("@Status", newStatus),
            new SqlParameter("@RequestId", requestId)) > 0;
    }

    public bool CompleteRequestAndUpdateHistory(int requestId)
    {
        const string findSql = @"
SELECT TOP 1
    br.RequestId,
    br.Status AS RequestStatus,
    br.BloodGroup,
    br.Quantity,
    da.AppointmentId,
    da.DonorId,
    da.AppointmentDate
FROM BloodRequests br
INNER JOIN DonationAppointments da ON da.RequestId = br.RequestId
WHERE br.RequestId = @RequestId
  AND da.Status = 'Approved'
ORDER BY da.CreatedAt DESC;";

        var table = _database.ExecuteQuery(findSql, new SqlParameter("@RequestId", requestId));
        if (table.Rows.Count == 0)
        {
            return false;
        }

        var row = table.Rows[0];
        var requestStatus = Convert.ToString(row["RequestStatus"]) ?? string.Empty;
        if (!requestStatus.Equals("Approved", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var appointmentId = Convert.ToInt32(row["AppointmentId"]);
        var donorId = Convert.ToInt32(row["DonorId"]);
        var donationDate = Convert.ToDateTime(row["AppointmentDate"]);
        var bloodGroup = Convert.ToString(row["BloodGroup"]) ?? string.Empty;
        var quantity = Convert.ToInt32(row["Quantity"]);

        var requestUpdated = _database.ExecuteNonQuery(
            @"
UPDATE BloodRequests
SET Status = 'Completed'
WHERE RequestId = @RequestId
  AND Status = 'Approved';",
            new SqlParameter("@RequestId", requestId)) > 0;

        if (!requestUpdated)
        {
            return false;
        }

        _database.ExecuteNonQuery(
            @"
UPDATE DonationAppointments
SET Status = 'Completed'
WHERE AppointmentId = @AppointmentId
  AND Status = 'Approved';",
            new SqlParameter("@AppointmentId", appointmentId));

        _database.ExecuteNonQuery(
            @"
INSERT INTO DonationHistory (DonorId, BloodGroup, DonationDate, Quantity)
VALUES (@DonorId, @BloodGroup, @DonationDate, @Quantity);",
            new SqlParameter("@DonorId", donorId),
            new SqlParameter("@BloodGroup", bloodGroup),
            new SqlParameter("@DonationDate", donationDate),
            new SqlParameter("@Quantity", quantity));

        _database.ExecuteNonQuery(
            @"
UPDATE Donors
SET LastDonationDate = @DonationDate
WHERE DonorId = @DonorId;",
            new SqlParameter("@DonationDate", donationDate.Date),
            new SqlParameter("@DonorId", donorId));

        return true;
    }

    public bool DeleteRequest(int requestId)
    {
        const string sql = "DELETE FROM BloodRequests WHERE RequestId = @RequestId;";
        return _database.ExecuteNonQuery(sql, new SqlParameter("@RequestId", requestId)) > 0;
    }

    public bool UpsertBloodStock(string bloodGroup, int quantity, string hospitalName)
    {
        const string existsSql = @"
SELECT COUNT(1)
FROM BloodStock
WHERE BloodGroup = @BloodGroup
  AND HospitalName = @HospitalName;";

        var exists = _database.ExecuteScalar<int>(
            existsSql,
            new SqlParameter("@BloodGroup", bloodGroup),
            new SqlParameter("@HospitalName", hospitalName));

        if (exists == 0)
        {
            const string insertSql = @"
INSERT INTO BloodStock (BloodGroup, Quantity, HospitalName)
VALUES (@BloodGroup, @Quantity, @HospitalName);";

            return _database.ExecuteNonQuery(
                insertSql,
                new SqlParameter("@BloodGroup", bloodGroup),
                new SqlParameter("@Quantity", quantity),
                new SqlParameter("@HospitalName", hospitalName)) > 0;
        }

        const string updateSql = @"
UPDATE BloodStock
SET Quantity = @Quantity
WHERE BloodGroup = @BloodGroup
  AND HospitalName = @HospitalName;";

        return _database.ExecuteNonQuery(
            updateSql,
            new SqlParameter("@Quantity", quantity),
            new SqlParameter("@BloodGroup", bloodGroup),
            new SqlParameter("@HospitalName", hospitalName)) > 0;
    }

    public bool DeleteBloodStock(int stockId)
    {
        const string sql = "DELETE FROM BloodStock WHERE StockId = @StockId;";
        return _database.ExecuteNonQuery(sql, new SqlParameter("@StockId", stockId)) > 0;
    }

    public IReadOnlyList<BloodStock> GetAllBloodStock()
    {
        const string sql = @"
SELECT StockId, BloodGroup, Quantity, HospitalName
FROM BloodStock
ORDER BY HospitalName, BloodGroup;";

        var table = _database.ExecuteQuery(sql);
        return table.Rows.Cast<DataRow>().Select(MapStock).ToList();
    }

    public bool ScheduleAppointment(int donorId, DateTime appointmentDate, string status)
    {
        const string sql = @"
INSERT INTO DonationAppointments (DonorId, RequestId, AppointmentDate, Status)
VALUES (@DonorId, NULL, @AppointmentDate, @Status);";

        return _database.ExecuteNonQuery(
            sql,
            new SqlParameter("@DonorId", donorId),
            new SqlParameter("@AppointmentDate", appointmentDate),
            new SqlParameter("@Status", status)) > 0;
    }

    public IReadOnlyList<DonationAppointment> SearchAppointments(string? status)
    {
        var sql = @"
SELECT
    da.AppointmentId,
    da.DonorId,
    da.RequestId,
    da.AppointmentDate,
    da.Status,
    da.CreatedAt,
    ISNULL(br.BloodGroup, '') AS BloodGroup,
    ISNULL(br.Quantity, 0) AS Quantity,
    ISNULL(r.Phone, '') AS ReceiverPhone
FROM DonationAppointments da
LEFT JOIN BloodRequests br ON br.RequestId = da.RequestId
LEFT JOIN Receivers r ON r.ReceiverId = br.ReceiverId
WHERE 1 = 1";

        var parameters = new List<SqlParameter>();
        if (!string.IsNullOrWhiteSpace(status))
        {
            sql += " AND da.Status = @Status";
            parameters.Add(new SqlParameter("@Status", status));
        }

        sql += " ORDER BY da.CreatedAt DESC;";

        var table = _database.ExecuteQuery(sql, parameters.ToArray());
        return table.Rows.Cast<DataRow>().Select(MapAppointment).ToList();
    }

    public bool UpdateAppointmentStatus(int appointmentId, string newStatus)
    {
        if (newStatus.Equals("Approved", StringComparison.OrdinalIgnoreCase))
        {
            const string validationSql = @"
SELECT TOP 1
    da.RequestId,
    ISNULL(br.Status, '') AS RequestStatus,
    ISNULL(d.BloodGroup, '') AS DonorGroup,
    ISNULL(br.BloodGroup, '') AS RequestGroup
FROM DonationAppointments da
LEFT JOIN BloodRequests br ON br.RequestId = da.RequestId
LEFT JOIN Donors d ON d.DonorId = da.DonorId
WHERE da.AppointmentId = @AppointmentId;";

            var validationTable = _database.ExecuteQuery(validationSql, new SqlParameter("@AppointmentId", appointmentId));
            if (validationTable.Rows.Count == 0)
            {
                return false;
            }

            var row = validationTable.Rows[0];
            if (row["RequestId"] == DBNull.Value)
            {
                return false;
            }

            var requestStatus = Convert.ToString(row["RequestStatus"]) ?? string.Empty;
            var donorGroup = Convert.ToString(row["DonorGroup"]) ?? string.Empty;
            var requestGroup = Convert.ToString(row["RequestGroup"]) ?? string.Empty;

            if (!requestStatus.Equals("Approved", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (!donorGroup.Equals(requestGroup, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        const string sql = @"
UPDATE DonationAppointments
SET Status = @Status
WHERE AppointmentId = @AppointmentId;";

        return _database.ExecuteNonQuery(
            sql,
            new SqlParameter("@Status", newStatus),
            new SqlParameter("@AppointmentId", appointmentId)) > 0;
    }

    public IReadOnlyDictionary<string, int> GenerateReport()
    {
        var report = new Dictionary<string, int>
        {
            ["Total Users"] = _database.ExecuteScalar<int>("SELECT COUNT(1) FROM Users;"),
            ["Total Donors"] = _database.ExecuteScalar<int>("SELECT COUNT(1) FROM Donors;"),
            ["Total Receivers"] = _database.ExecuteScalar<int>("SELECT COUNT(1) FROM Receivers;"),
            ["Pending Requests"] = _database.ExecuteScalar<int>("SELECT COUNT(1) FROM BloodRequests WHERE Status = 'Pending';"),
            ["Approved Requests"] = _database.ExecuteScalar<int>("SELECT COUNT(1) FROM BloodRequests WHERE Status = 'Approved';"),
            ["Completed Requests"] = _database.ExecuteScalar<int>("SELECT COUNT(1) FROM BloodRequests WHERE Status = 'Completed';"),
            ["Pending Donation Schedules"] = _database.ExecuteScalar<int>("SELECT COUNT(1) FROM DonationAppointments WHERE Status = 'Pending';"),
            ["Approved Donation Schedules"] = _database.ExecuteScalar<int>("SELECT COUNT(1) FROM DonationAppointments WHERE Status = 'Approved';"),
            ["Total Blood Units In Stock"] = _database.ExecuteScalar<int>("SELECT ISNULL(SUM(Quantity), 0) FROM BloodStock;")
        };

        return report;
    }

    private static Donor MapDonor(DataRow row)
    {
        return new Donor
        {
            DonorId = Convert.ToInt32(row["DonorId"]),
            UserId = Convert.ToInt32(row["UserId"]),
            Name = row.Table.Columns.Contains("DonorName")
                ? Convert.ToString(row["DonorName"]) ?? string.Empty
                : string.Empty,
            BloodGroup = Convert.ToString(row["BloodGroup"]) ?? string.Empty,
            Age = Convert.ToInt32(row["Age"]),
            Phone = Convert.ToString(row["Phone"]) ?? string.Empty,
            Address = Convert.ToString(row["Address"]) ?? string.Empty,
            LastDonationDate = row["LastDonationDate"] == DBNull.Value
                ? null
                : Convert.ToDateTime(row["LastDonationDate"])
        };
    }

    private static BloodRequest MapRequest(DataRow row)
    {
        return new BloodRequest
        {
            RequestId = Convert.ToInt32(row["RequestId"]),
            ReceiverId = Convert.ToInt32(row["ReceiverId"]),
            ReceiverName = row.Table.Columns.Contains("ReceiverName")
                ? Convert.ToString(row["ReceiverName"]) ?? string.Empty
                : string.Empty,
            BloodGroup = Convert.ToString(row["BloodGroup"]) ?? string.Empty,
            Quantity = Convert.ToInt32(row["Quantity"]),
            Status = Convert.ToString(row["Status"]) ?? string.Empty,
            RequestDate = Convert.ToDateTime(row["RequestDate"]),
            ReceiverPhone = row.Table.Columns.Contains("ReceiverPhone")
                ? Convert.ToString(row["ReceiverPhone"]) ?? string.Empty
                : string.Empty,
            DonorPhone = row.Table.Columns.Contains("DonorPhone")
                ? Convert.ToString(row["DonorPhone"]) ?? string.Empty
                : string.Empty,
            DonorName = row.Table.Columns.Contains("DonorName")
                ? Convert.ToString(row["DonorName"]) ?? string.Empty
                : string.Empty,
            ScheduleStatus = row.Table.Columns.Contains("ScheduleStatus")
                ? Convert.ToString(row["ScheduleStatus"]) ?? string.Empty
                : string.Empty
        };
    }

    private static BloodStock MapStock(DataRow row)
    {
        return new BloodStock
        {
            StockId = Convert.ToInt32(row["StockId"]),
            BloodGroup = Convert.ToString(row["BloodGroup"]) ?? string.Empty,
            Quantity = Convert.ToInt32(row["Quantity"]),
            HospitalName = Convert.ToString(row["HospitalName"]) ?? string.Empty
        };
    }

    private static DonationAppointment MapAppointment(DataRow row)
    {
        return new DonationAppointment
        {
            AppointmentId = Convert.ToInt32(row["AppointmentId"]),
            DonorId = Convert.ToInt32(row["DonorId"]),
            RequestId = row.Table.Columns.Contains("RequestId") && row["RequestId"] != DBNull.Value
                ? Convert.ToInt32(row["RequestId"])
                : null,
            AppointmentDate = Convert.ToDateTime(row["AppointmentDate"]),
            Status = Convert.ToString(row["Status"]) ?? string.Empty,
            CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
            BloodGroup = row.Table.Columns.Contains("BloodGroup")
                ? Convert.ToString(row["BloodGroup"]) ?? string.Empty
                : string.Empty,
            Quantity = row.Table.Columns.Contains("Quantity")
                ? Convert.ToInt32(row["Quantity"])
                : 0,
            ReceiverPhone = row.Table.Columns.Contains("ReceiverPhone")
                ? Convert.ToString(row["ReceiverPhone"]) ?? string.Empty
                : string.Empty
        };
    }

    private static bool IsRequestStatusAllowed(string status)
    {
        return status.Equals("Pending", StringComparison.OrdinalIgnoreCase)
            || status.Equals("Approved", StringComparison.OrdinalIgnoreCase)
            || status.Equals("Rejected", StringComparison.OrdinalIgnoreCase)
            || status.Equals("Completed", StringComparison.OrdinalIgnoreCase);
    }
}
