using Microsoft.AspNetCore.Mvc;
using System.Linq;
using FitnessTracker.Models;
using FitnessTracker.Data;
using System;

namespace FitnessTracker.Controllers
{
    public class FitnessController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FitnessController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var activities = _context.FitnessActivities.ToList();
            return View(activities);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(FitnessActivity activity)
        {
            if (ModelState.IsValid)
            {
                _context.FitnessActivities.Add(activity);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(activity);
        }

        public IActionResult Edit(int id)
        {
            var activity = _context.FitnessActivities.Find(id);
            if (activity == null)
            {
                return NotFound();
            }
            return View(activity);
        }

        [HttpPost]
        public IActionResult Edit(FitnessActivity updatedActivity)
        {
            if (ModelState.IsValid)
            {
                _context.FitnessActivities.Update(updatedActivity);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(updatedActivity);
        }

        public IActionResult Delete(int id)
        {
            var activity = _context.FitnessActivities.Find(id);
            if (activity != null)
            {
                _context.FitnessActivities.Remove(activity);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public IActionResult BMI()
        {
            return View();
        }

        [HttpPost]
        public IActionResult BMI(double Height, double Weight)
        {
            if (Height <= 0 || Weight <= 0)
            {
                ViewData["BMI"] = "Invalid input";
                ViewData["Category"] = "Please enter valid height and weight";
                ViewData["Color"] = "red";
                return View();
            }

            double heightInMeters = Height / 100;
            double bmi = Weight / (heightInMeters * heightInMeters);
            string category;
            string color;

            if (bmi < 18.5)
            {
                category = "Underweight";
                color = "blue";
            }
            else if (bmi >= 18.5 && bmi < 24.9)
            {
                category = "Normal weight";
                color = "green";
            }
            else if (bmi >= 25 && bmi < 29.9)
            {
                category = "Overweight";
                color = "orange";
            }
            else
            {
                category = "Obese";
                color = "red";
            }

            ViewData["BMI"] = bmi.ToString("0.00");
            ViewData["Category"] = category;
            ViewData["Color"] = color;

            return View();
        }

        public IActionResult Goal()
        {
            return View();
        }

        public IActionResult Sorting(string sort)
        {
            var activities = _context.FitnessActivities.AsQueryable();

            if (sort == "desc")
            {
                activities = activities.OrderByDescending(a => a.Date);
            }
            else
            {
                activities = activities.OrderBy(a => a.Date);
            }

            return View("Sorting", activities.ToList());
        }
        public IActionResult GroupByDate()
        {
            var activities = _context.FitnessActivities.ToList();
            return View("Grouping", activities);
        }
    }
}
