using SanVicente.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace SanVicente.Controllers;

public class EmailController : Controller
{
    private readonly AppDbContext _context;
    public EmailController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var logs = await _context.EmailRegistrations
            .Include(el => el.Appointment)
            .ThenInclude(a => a.Patient)
            .Include(el => el.MailStatus)
            .OrderByDescending(el => el.SentDate)
            .ToListAsync();

        return View(logs);
    }
}