using System;
using System.Collections.Generic;

public class SmartFridge
{
    public delegate void FridgeHandler(string message);
    public event FridgeHandler? OnTemperatureChanged;
    public event FridgeHandler? OnAlert;

    private IsothermalCabinet cabinet;
    private Compressor compressor;

    private List<Product> products;

    private double currentTemperature;
    public double targetTemperature { get; set; } = 4.0; // Default target temperature in Celsius

    // Parameterless constructor delegates to the list-taking ctor
    public SmartFridge() : this(new List<Product>()) { }

    // Added constructor that accepts initial products
    public SmartFridge(List<Product> initialProducts)
    {
        cabinet = new IsothermalCabinet();
        compressor = new Compressor();
        products = initialProducts ?? new List<Product>();
        currentTemperature = 10.0; // Initial temperature
    }

    // New: Execute voice commands sent to the fridge
    public void ExecuteVoiceCommand(string command)
    {
        if (string.IsNullOrWhiteSpace(command))
            throw new ArgumentException("Command cannot be null or whitespace.", nameof(command));

        // Simple command handler for product status
        if (command.Equals("Product status?", StringComparison.OrdinalIgnoreCase))
        {
            if (products.Count == 0)
            {
                OnAlert?.Invoke("No products in the fridge.");
                return;
            }

            foreach (var product in products)
            {
                // Preserve Product class usage (Name, IsExpired, ExpiryDate)
                string status = product.IsExpired()
                    ? "Expired"
                    : $"Expires on {product.ExpiryDate:d}";
                OnAlert?.Invoke($"{product.Name}: {status}");
            }
            return;
        }

        // Unknown command
        OnAlert?.Invoke($"Unknown command: {command}");
    }

    public void Work()
    {
        Console.WriteLine("SmartFridge is working...");

        // Simulate random compressor failure
        Random random = new Random();
        if (random.Next(0, 10) == 7)
            throw new SmartDeviceException("Critical compressor error!");

        CheckProducts();
        RegulateTemperature();
    }

    private void CheckProducts()
    {
        foreach (var product in products)
        {
            // Use Product.IsExpired() and Product.ExpiryDate naming from Product.cs
            if (product.IsExpired())
            {
                OnAlert?.Invoke($"Product {product.Name} has expired!");
            }
        }
    }

    private void RegulateTemperature()
    {
        if (currentTemperature > targetTemperature)
        {
            compressor.Start();
            currentTemperature -= 0.5; // Simulate cooling
            OnTemperatureChanged?.Invoke($"Current temperature: {currentTemperature}\u00b0C");
        }
        else
        {
            compressor.Stop();
            OnTemperatureChanged?.Invoke($"Current temperature: {currentTemperature}\u00b0C");
        }
    }
}