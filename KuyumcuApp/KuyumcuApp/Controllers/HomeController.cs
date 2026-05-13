using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using KuyumcuApp.Models;
using KuyumcuAppApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using System.Net;
using Newtonsoft.Json;
using System.Xml;

namespace KuyumcuApp.Controllers;

public class HomeController : Controller
{
    private readonly KuyumcuContext _context;
    public HomeController(KuyumcuContext context)
    {
         _context = context;
    }
    public IActionResult Index()
    {
        return View();
    }
    
    public async Task<IActionResult> Urunler()
    {
       var urun =  await _context.golds.ToListAsync();
       return View(urun);
    }
    public IActionResult Hakkımızda()
    {
        return View();
    }
    public IActionResult Iletisim()
    {
        return View();
    }
    public IActionResult CanliApi()
    {
        string link ="https://www.tcmb.gov.tr/kurlar/today.xml";
        var xmlDoc = new XmlDocument();
        xmlDoc.Load(link);
        string USD =xmlDoc.SelectSingleNode("Tarih_Date/Currency[@Kod='USD']/BanknoteSelling").InnerXml;
        string Euro =xmlDoc.SelectSingleNode("Tarih_Date/Currency[@Kod='EUR']/BanknoteSelling").InnerXml;
        string Sterlin =xmlDoc.SelectSingleNode("Tarih_Date/Currency[@Kod='GBP']/BanknoteSelling").InnerXml;
        ViewBag.usd = USD;
        ViewBag.euro = Euro;
        ViewBag.Sterlin = Sterlin;
        return View();
    }
    
}