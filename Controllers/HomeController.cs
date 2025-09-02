using Microsoft.AspNetCore.Mvc;
using AIinRobotics.Models;
using System.Collections.Generic;

namespace AIinRobotics.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var model = new IndexViewModel
            {
                RobotVisionImage = "/images/robot_vision.jpg",
                PerformanceMetrics = new Dictionary<string, int>
                {
                    { "Object Detection", 92 },
                    { "Path Planning", 87 },
                    { "Energy Efficiency", 75 }
                }
            };
            return View(model);          
        }

        public IActionResult Dashboard()
        {
            var model = new DashboardViewModel
            {
                RobotVisionImage = "/images/robot_vision.jpg",
                PerformanceMetrics = new Dictionary<string, int>
                {
                    { "Object Detection", 92 },
                    { "Path Planning", 87 },
                    { "Energy Efficiency", 75 }
                }
            };
            return View(model);
        }
    }
}
