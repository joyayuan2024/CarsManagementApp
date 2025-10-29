using CarsManagementApp.Data;
using CarsManagementApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CarsManagementApp.Services
{
    public class CarService
    {
        private readonly CarDbContext _context;

        public CarService()
        {
            _context = new CarDbContext();
        }

        // CREATE - Add new car
        public bool AddCar(Car car)
        {
            try
            {
                // Check if VIN already exists
                if (_context.Cars.Any(c => c.VIN == car.VIN))
                {
                    throw new Exception("A car with this VIN already exists!");
                }

                _context.Cars.Add(car);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding car: {ex.Message}");
            }
        }

        // READ - Get all cars
        public List<Car> GetAllCars()
        {
            try
            {
                return _context.Cars.OrderByDescending(c => c.DateAdded).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving cars: {ex.Message}");
            }
        }

        // READ - Get car by ID
        public Car GetCarById(int carId)
        {
            try
            {
                var car = _context.Cars.Find(carId);
                if (car == null)
                {
                    throw new Exception("Car not found!");
                }
                return car;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving car: {ex.Message}");
            }
        }

        // READ - Search cars
        public List<Car> SearchCars(string searchTerm)
        {
            try
            {
                searchTerm = searchTerm.ToLower();
                return _context.Cars
                    .Where(c => c.VIN.ToLower().Contains(searchTerm) ||
                               c.Make.ToLower().Contains(searchTerm) ||
                               c.Model.ToLower().Contains(searchTerm) ||
                               c.Color.ToLower().Contains(searchTerm) ||
                               c.Status.ToLower().Contains(searchTerm))
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error searching cars: {ex.Message}");
            }
        }

        // UPDATE - Update existing car
        public bool UpdateCar(Car car)
        {
            try
            {
                var existingCar = _context.Cars.Find(car.CarId);
                if (existingCar == null)
                {
                    throw new Exception("Car not found!");
                }

                // Check if new VIN conflicts with another car
                if (_context.Cars.Any(c => c.VIN == car.VIN && c.CarId != car.CarId))
                {
                    throw new Exception("Another car with this VIN already exists!");
                }

                existingCar.VIN = car.VIN;
                existingCar.Make = car.Make;
                existingCar.Model = car.Model;
                existingCar.Year = car.Year;
                existingCar.Price = car.Price;
                existingCar.Color = car.Color;
                existingCar.Status = car.Status;

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating car: {ex.Message}");
            }
        }

        // DELETE - Delete car
        public bool DeleteCar(int carId)
        {
            try
            {
                var car = _context.Cars.Find(carId);
                if (car == null)
                {
                    throw new Exception("Car not found!");
                }

                _context.Cars.Remove(car);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting car: {ex.Message}");
            }
        }

        // Get statistics
        public Dictionary<string, object> GetStatistics()
        {
            try
            {
                var stats = new Dictionary<string, object>
                {
                    ["TotalCars"] = _context.Cars.Count(),
                    ["AvailableCars"] = _context.Cars.Count(c => c.Status == "Available"),
                    ["SoldCars"] = _context.Cars.Count(c => c.Status == "Sold"),
                    ["AveragePrice"] = _context.Cars.Average(c => (double)c.Price),
                    ["TotalValue"] = _context.Cars.Sum(c => (double)c.Price)
                };
                return stats;
            }
            catch
            {
                return new Dictionary<string, object>();
            }
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}