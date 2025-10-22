using SanVicente.Data;
using SanVicente.Interfaces;
using SanVicente.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalSanVicente.Controllers;

// Controller for handling Patient CRUD operations in the HospitalSanVicente system.
public class PatientController : Controller, ICrudController<Patient>
{
    // Constructor: Injects the database context.
    private readonly AppDbContext _context;

    public PatientController(AppDbContext context)
    {
        _context = context;
    }
    
    // GET: Returns all patients as an IEnumerable.
    [HttpGet]
    public async Task<IEnumerable<Patient>> GetAll()
    {
        var patients = await _context.Patients.ToListAsync();
        return await Task.FromResult<IEnumerable<Patient>>(patients);
    }

    // POST: Creates a new patient if the document does not already exist.
    [HttpPost]
    public async Task<bool> Create(Patient entity)
    {
        //validation if there is any Patient with the document that we are trying to create
        if (_context.Patients.Any(f => f.Document == entity.Document))
        {
            var msg = $"ERROR: El Paciente con el documento {entity.Document} ya existe.";
            TempData["AddError"] = msg;
            TempData["ErrorAdd"] = msg; // view expects ErrorAdd
            return false;
        }

    _context.Patients.Add(entity);
    await _context.SaveChangesAsync();
    TempData["AddSuccess"] = "Paciente registrado correctamente.";
    TempData["SuccessAdd"] = "Paciente registrado correctamente."; // view expects SuccessAdd
        return true;
    }

    // POST: Updates an existing patient by Id.
    [HttpPost]
    public async Task<IActionResult> Update(int id, Patient entity)
    {
        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.Id == id);

        //replace the old data for the new one
        if (patient != null)
        {
            patient.Document = entity.Document;
            patient.Email = entity.Email;
            patient.Name = entity.Name;
            patient.Phone= entity.Phone;
            patient.Age = entity.Age;

            _context.Update(patient);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Paciente actualizado exitosamente!";
            return RedirectToAction("UpdateView", "Patient", new { id = entity.Id });
        }
        else
        {
            TempData["Error"] = $"El Paciente con el documento: {id} no se pudo encontrar";
            return RedirectToAction("Index");
        }
    }

    // POST: Deletes a patient by Id.
    [HttpPost]
    public async Task<bool> Delete(int id)
    {
        var patient = _context.Patients.FirstOrDefault(p => p.Id == id);
        if (patient != null)
        {
            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();
            TempData["DeleteSuccess"] = "Pasajero eliminado exitosamente!";
            return true;
        }else
        {
            TempData["DeleteError"] = $"El pasajero no se pudo encontrar";
            return false;
        }
    }

    // GET: Displays the list of patients.
    public async Task<IActionResult> Index()
    {
        var patients = await _context.Patients.ToListAsync();
        return View(patients);
    }

    [HttpPost]
    public async Task<IActionResult> CreateView(Patient entity)
    {
        try
        {
            // here Invoke the Create method to add a new patient
            var patient = await Create(entity);
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Problema al crear un paciente "+ex.Message;
            
        }
        return RedirectToAction("Index");
    }

    // POST: Handles the deletion of a patient and redirects to the Index view.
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

    // GET: Displays the update view for a specific patient by Id.
    [HttpGet]
    public async Task<IActionResult> UpdateView(int id)
    {
        try
        {
            var  patient = await _context.Patients.FirstOrDefaultAsync(p => p.Id == id);
            return View("Update", patient);
        }
        catch (Exception e)
        {
            TempData["Error"] = "queque? "+e.Message;
        }
        return View("Index");
    }
}