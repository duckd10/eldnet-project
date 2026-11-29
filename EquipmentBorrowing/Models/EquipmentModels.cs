using System.ComponentModel.DataAnnotations;

namespace EquipmentBorrowing.Models;

public enum EquipmentStatus { Available, Borrowed, Maintenance, Retired }
public enum LoanStatus { Active, Returned, Overdue }
public enum ReservationStatus { Pending, Approved, Rejected, Fulfilled, Cancelled }
public enum MaintenanceStatus { Open, InProgress, Resolved }

public class Equipment
{
    public int Id { get; set; }
    [Required, StringLength(30)] public string AssetTag { get; set; } = "";
    [Required, StringLength(120)] public string Name { get; set; } = "";
    [Required, StringLength(60)] public string Category { get; set; } = "";
    [StringLength(100)] public string Location { get; set; } = "";
    [StringLength(40)] public string Condition { get; set; } = "Good";
    public EquipmentStatus Status { get; set; } = EquipmentStatus.Available;
    public DateTime AddedOn { get; set; } = DateTime.UtcNow;
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    public ICollection<MaintenanceRecord> MaintenanceRecords { get; set; } = new List<MaintenanceRecord>();
}

public class Loan
{
    public int Id { get; set; }
    public int EquipmentId { get; set; }
    public Equipment Equipment { get; set; } = null!;
    [Required, StringLength(120)] public string BorrowerName { get; set; } = "";
    [Required, EmailAddress, StringLength(180)] public string BorrowerEmail { get; set; } = "";
    [Required, StringLength(80)] public string BorrowerType { get; set; } = "Student";
    public DateTime CheckedOutOn { get; set; } = DateTime.UtcNow;
    [Required] public DateTime DueOn { get; set; }
    public DateTime? ReturnedOn { get; set; }
    public LoanStatus Status { get; set; } = LoanStatus.Active;
    [StringLength(500)] public string Notes { get; set; } = "";
}

public class Reservation
{
    public int Id { get; set; }
    public int EquipmentId { get; set; }
    public Equipment Equipment { get; set; } = null!;
    [Required, StringLength(120)] public string RequesterName { get; set; } = "";
    [Required, EmailAddress, StringLength(180)] public string RequesterEmail { get; set; } = "";
    [Required] public DateTime StartOn { get; set; }
    [Required] public DateTime EndOn { get; set; }
    [Required, StringLength(250)] public string Purpose { get; set; } = "";
    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}

public class MaintenanceRecord
{
    public int Id { get; set; }
    public int EquipmentId { get; set; }
    public Equipment Equipment { get; set; } = null!;
    [Required, StringLength(300)] public string Issue { get; set; } = "";
    [Required, StringLength(120)] public string ReportedBy { get; set; } = "";
    public DateTime ReportedOn { get; set; } = DateTime.UtcNow;
    public MaintenanceStatus Status { get; set; } = MaintenanceStatus.Open;
    [Required, StringLength(20)] public string Priority { get; set; } = "Medium";
    [StringLength(600)] public string ResolutionNotes { get; set; } = "";
}
