using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TaskTracker.options;
using TaskTracker.Source.Model;

namespace TaskTracker.Source.FileHandler;

public class FileHandler : IFileHandler
{
    public ILogger _logger;

    public static string? _filePath;

    public FileHandler(IOptions<TaskTrackerOptions> options, ILogger logger)
    {
        _filePath = options.Value.Path;
        _logger = logger;
    }

    public T ReadFromFile<T>()
    {
        try
        {
            string json = File.ReadAllText(_filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<T>(json, options);
        }
        catch (Exception exp)
        {
            _logger.LogError("Exception Message{exp}", exp.Message);
            return default;
        }

    }

    public void WriteToFile<T>(T data)
    {
        try
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(_filePath, json);
        }
        catch (Exception exp)
        {
            _logger.LogError("Exception Message{exp}", exp.Message);
        }

    }
}