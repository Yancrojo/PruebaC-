using SanVicente.Data;
using SanVicente.Interfaces;
using SanVicente.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalSanVicente.Controllers;

public class DoctorController : Controller, ICrudController<Doctor>
{
    private readonly AppDbContext _context;

    public DoctorController(AppDbContext context)
    {
        _context = context;
    }
    
    [HttpGet]
    public async Task<IEnumerable<Doctor>> GetAll()
    {
        var doctors = await _context.Doctors.ToListAsync();
        return await Task.FromResult<IEnumerable<Doctor>>(doctors);
    }

    [HttpPost]
    public async Task<bool> Create(Doctor entity)
    {
        // validation: document must be unique
        if (await _context.Doctors.AnyAsync(f => f.Document == entity.Document))
        {
            var msg = $"ERROR: El Doctor con el documento {entity.Document} ya existe.";
            TempData["AddError"] = msg;
            TempData["ErrorAdd"] = msg; // view expects ErrorAdd
            return false;
        }

        // validation: combination of Name + Especiality must be unique
        if (await _context.Doctors.AnyAsync(d => d.Name == entity.Name && d.Especiality == entity.Especialty))
        {
            var msg = $"ERROR: A doctor with name '{entity.Name}' and specialty '{entity.Especialty}' already exists.";
            TempData["AddError"] = msg;
            TempData["ErrorAdd"] = msg; // view expects ErrorAdd
            return false;
        }

        _context.Doctors.Add(entity);
        await _context.SaveChangesAsync();
    TempData["AddSuccess"] = "Doctor registrado correctamente.";
    TempData["SuccessAdd"] = "Doctor registrado correctamente."; // view expects SuccessAdd
        return true;
    }

    [HttpPost]
    public async Task<IActionResult> Update(int id, Doctor entity)
    {
        var patient = await _context.Doctors.FirstOrDefaultAsync(p => p.Id == id);

        //replace the old data for the new one
        if (patient != null)
        {
            // validate document uniqueness (exclude current)
            if (await _context.Doctors.AnyAsync(d => d.Document == entity.Document && d.Id != id))
            {
                TempData["Error"] = $"ERROR: Another doctor with document {entity.Document} already exists.";
                return RedirectToAction("UpdateView", new { id = id });
            }

            // validate name+especiality uniqueness (exclude current)
            if (await _context.Doctors.AnyAsync(d => d.Name == entity.Name && d.Especiality == entity.Especialty && d.Id != id))
            {
                TempData["Error"] = $"ERROR: Another doctor with name '{entity.Name}' and specialty '{entity.Especialty}' already exists.";
                return RedirectToAction("UpdateView", new { id = id });
            }

            patient.Document = entity.Document;
            patient.Email = entity.Email;
            patient.Name = entity.Name;
            patient.PhoneNumber = entity.Phone;
            patient.Especiality = entity.Especialty;

            _context.Update(patient);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Doctor actualizado exitosamente!";
            return RedirectToAction("UpdateView", "Doctor", new { id = entity.Id });
        }
        else
        {
            TempData["Error"] = $"El Doctor con el id: {id} no se pudo encontrar";
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<bool> Delete(int id)
    {
        var patient = _context.Doctors.FirstOrDefault(p => p.Id == id);
        if (patient != null)
        {
            _context.Doctors.Remove(patient);
            await _context.SaveChangesAsync();
            TempData["DeleteSuccess"] = "Pasajero eliminado exitosamente!";
            return true;
        }else
        {
            TempData["DeleteError"] = $"El pasajero no se pudo encontrar";
            return false;
        }
    }

    // GET: Index with optional filtering by specialty
    public async Task<IActionResult> Index(string specialty = "")
    {
        // get distinct specialties for filter UI
        ViewBag.Specialities = await _context.Doctors.Select(d => d.Especiality).Distinct().ToListAsync();

        var query = _context.Doctors.AsQueryable();
        if (!string.IsNullOrEmpty(specialty))
        {
            query = query.Where(d => d.Especiality == specialty);
            ViewBag.SelectedSpecialty = specialty;
        }

        var doctors = await query.ToListAsync();
        return View(doctors);
    }

    [HttpPost]
    public async Task<IActionResult> CreateView(Doctor entity)
    {
        try
        {
            var patient = await Create(entity);
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Problema al crear un Doctor "+ex.Message;
            
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteView(int id)
    {
        try
        {
            var result = await Delete(id);
        }
        catch (HttpRequestException e)
        {
            TempData["Error"] = "Error al eliminar de la base de datos: "+e.Message;
        }
        catch (Exception e)
        {
            TempData["Error"] = e.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> UpdateView(int id)
    {
        try
        {
            var  patient = await _context.Doctors.FirstOrDefaultAsync(p => p.Id == id);
            return View("Update", patient);
        }
        catch (Exception e)
        {
            TempData["Error"] = "queque? "+e.Message;
        }
        return View("Index");
    }
}