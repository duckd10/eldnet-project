using System.ComponentModel.DataAnnotations;
using EquipmentBorrowing.Data;
using EquipmentBorrowing.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EquipmentBorrowing.Pages
{
    public class EquipmentInput
    {
        [Required, StringLength(30)]
        public string AssetTag { get; set; } = "";

        [Required, StringLength(120)]
        public string Name { get; set; } = "";

        [Required, StringLength(60)]
        public string Category { get; set; } = "";

        [StringLength(100)]
        public string Location { get; set; } = "";
    }

    [Authorize(Policy = "DeskStaff")]
    public class IndexModel(ApplicationDbContext db) : PageModel
    {
        public List<Equipment> Equipment { get; private set; } = [];
        public List<Loan> Loans { get; private set; } = [];
        public List<MaintenanceRecord> Maintenance { get; private set; } = [];

        public int AvailableCount => Equipment.Count(x => x.Status == EquipmentStatus.Available);
        public int ActiveLoanCount => Loans.Count(x => x.Status != LoanStatus.Returned);
        public int OverdueCount => Loans.Count(x => x.Status == LoanStatus.Overdue || (x.Status == LoanStatus.Active && x.DueOn.Date < DateTime.UtcNow.Date));

        [BindProperty]
        public EquipmentInput NewEquipment { get; set; } = new();

        [BindProperty]
        public int SelectedEquipmentId { get; set; }

        [BindProperty]
        public string BorrowerName { get; set; } = "";

        [BindProperty]
        public string BorrowerEmail { get; set; } = "";

        [BindProperty]
        public DateTime DueOn { get; set; } = DateTime.UtcNow.Date.AddDays(14);

        [BindProperty]
        public string Issue { get; set; } = "";

        public async Task OnGetAsync() => await LoadAsync();

        public async Task<IActionResult> OnPostAddEquipmentAsync()
        {
            NewEquipment.AssetTag = NewEquipment.AssetTag.Trim();
            NewEquipment.Name = NewEquipment.Name.Trim();
            NewEquipment.Category = NewEquipment.Category.Trim();
            NewEquipment.Location = NewEquipment.Location.Trim();
            ModelState.Clear();
            TryValidateModel(NewEquipment, nameof(NewEquipment));
            if (!ModelState.IsValid)
            {
                await LoadAsync();
                return Page();
            }
            if (await db.Equipment.AnyAsync(x => x.AssetTag == NewEquipment.AssetTag))
            {
                ModelState.AddModelError("NewEquipment.AssetTag", "Asset tag must be unique.");
                await LoadAsync();
                return Page();
            }
            db.Equipment.Add(new Equipment { AssetTag = NewEquipment.AssetTag, Name = NewEquipment.Name, Category = NewEquipment.Category, Location = NewEquipment.Location });
            await db.SaveChangesAsync();
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostCheckoutAsync()
        {
            var item = await db.Equipment.FindAsync(SelectedEquipmentId);
            if (item is null || item.Status != EquipmentStatus.Available || string.IsNullOrWhiteSpace(BorrowerName) || string.IsNullOrWhiteSpace(BorrowerEmail) || DueOn.Date < DateTime.UtcNow.Date)
                return RedirectToPage();
            db.Loans.Add(new Loan { EquipmentId = item.Id, BorrowerName = BorrowerName.Trim(), BorrowerEmail = BorrowerEmail.Trim(), DueOn = DueOn.Date });
            item.Status = EquipmentStatus.Borrowed;
            await db.SaveChangesAsync();
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostReturnAsync(int id)
        {
            var loan = await db.Loans.Include(x => x.Equipment).SingleOrDefaultAsync(x => x.Id == id);
            if (loan is null || loan.Status == LoanStatus.Returned)
                return RedirectToPage();
            loan.Status = LoanStatus.Returned;
            loan.ReturnedOn = DateTime.UtcNow;
            loan.Equipment.Status = EquipmentStatus.Available;
            await db.SaveChangesAsync();
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostLogMaintenanceAsync()
        {
            var item = await db.Equipment.FindAsync(SelectedEquipmentId);
            if (item is null || string.IsNullOrWhiteSpace(Issue))
                return RedirectToPage();
            db.MaintenanceRecords.Add(new MaintenanceRecord { EquipmentId = item.Id, Issue = Issue.Trim(), ReportedBy = User.Identity?.Name ?? "Desk staff" });
            item.Status = EquipmentStatus.Maintenance;
            await db.SaveChangesAsync();
            return RedirectToPage();
        }

        private async Task LoadAsync()
        {
            Equipment = await db.Equipment.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
            Loans = await db.Loans.Include(x => x.Equipment).OrderByDescending(x => x.CheckedOutOn).ToListAsync();
            foreach (var loan in Loans.Where(x => x.Status == LoanStatus.Active && x.DueOn.Date < DateTime.UtcNow.Date))
                loan.Status = LoanStatus.Overdue;
            Maintenance = await db.MaintenanceRecords.Include(x => x.Equipment).AsNoTracking().Where(x => x.Status != MaintenanceStatus.Resolved).ToListAsync();
        }
    }
}