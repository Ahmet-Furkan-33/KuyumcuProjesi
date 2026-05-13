using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using KuyumcuApp.Models;
using Microsoft.AspNetCore.Authorization;
using KuyumcuAppApp.Data;
using Microsoft.EntityFrameworkCore;

namespace KuyumcuApp.Controllers;

[Authorize]
public class KuyumcuController : Controller
{
    private readonly KuyumcuContext _context;
    public KuyumcuController(KuyumcuContext context)
    {
        _context = context;
    }
    public async Task <IActionResult> Index()
    {
        var urun =  await _context.golds.ToListAsync();
        return View(urun);
    }
    
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create(Gold gl)
    {
        _context.golds.Add(gl);
       await _context.SaveChangesAsync();
        return View("Home","Urunler");
    }
    [HttpGet]
    public async Task <IActionResult> Edit(int? id)
    {
        if(id == null)
        {
            return NotFound();
        }
        var urun = await _context.golds.FirstOrDefaultAsync(a =>a.Id == id);
        if(urun == null)
        {
            return NotFound();
        }
        return View(urun);
    }
         [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Gold model)
        {
            if(id != model.Id)
            {
                return NotFound();
            }
            
            if(ModelState.IsValid)
            {
                try
                {
                    _context.Update(new Gold() {Id =model.Id, UrunAd = model.UrunAd, Adet=model.Adet,Image=model.Image, Gram= model.Gram});//kurs bilgilerini günceller.
                        
                    
                    await _context.SaveChangesAsync(); //değişiklikleri kaydeder.
                }
                catch(DbUpdateConcurrencyException)
                {
                    if(!_context.golds.Any(x =>x.Id == model.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction("Index");
            }
            return View(model); //kurs bilgisi çıkmazsa sayfaya modeli geri gönderir.
        }
}