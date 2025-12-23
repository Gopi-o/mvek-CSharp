using Microsoft.AspNetCore.Mvc;
using GuestBook.Models;
using GuestBook.data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace GuestBook.Controllers;

public class ReviewsController : Controller
{
    private readonly AppDbContext _context;

    public ReviewsController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index(int page = 1)
    {
        int pageSize = 5; 

        int totalItems = _context.Reviews.Count();

        int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        var reviews = _context.Reviews
            .OrderByDescending(r => r.Created_At)
            .Skip((page - 1) * pageSize) 
            .Take(pageSize)            
            .ToList();

        var viewModel = new IndexViewModel
        {
            Reviews = reviews,
            CurrentPage = page,
            TotalPages = totalPages
        };

        return View(viewModel);
    }

    public IActionResult Details(int? id)
    {
        if (id == null)
            return NotFound();
        
        var review = _context.Reviews
            .FirstOrDefault(m => m.id == id);
        
        if (review == null)
            return NotFound();
        return View(review);
    }


    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Review review)
    {
        if (ModelState.IsValid)
        {
            review.Created_At = DateTime.Now;
            
            _context.Add(review);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        return View(review);
    }


    public IActionResult Edit(int? id)
    {
        if (id == null)
            return NotFound();
        
        var review = _context.Reviews.Find(id);
        
        if (review == null)
            return NotFound();

        return View(review);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Review review)
    {
        if (id != review.id)
            return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(review);
                _context.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if(!_context.Reviews.Any(m => m.id == review.id))
                    return NotFound();
                else
                    throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(review);
    }


    public IActionResult Delete(int? id)
    {
        if (id == null)
            return NotFound();
        
        var review = _context.Reviews
            .FirstOrDefault(m => m.id == id);
        
        if (review == null)
            return NotFound();
        
        return View(review);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var review = _context.Reviews.Find(id);
        if (review != null)
        {
            _context.Reviews.Remove(review);
            _context.SaveChanges();
        }
        return RedirectToAction(nameof(Index));
        
    }
}