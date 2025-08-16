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

    public string _FilePath;

    public FileHandler(IOptions<TaskTrackerOptions> options, ILogger logger)
    {
        _FilePath = options.Value.Path;
        _logger = logger;
    }

    public List<T> ReadFile<T>()
    {
        try
        {
            string fileData = File.ReadAllText(_FilePath);
            var items = JsonSerializer.Deserialize<List<T>>(fileData);
            return items!;
        }
        catch (Exception exp)
        {
            _logger.LogError(exp, "Error reading file at {FilePath}", _FilePath);
            return new List<T>();
        }
    }

    public void WriteToFile<T>(List<T> items)
    {
        try
        {
            var item = JsonSerializer.Serialize(items);
            File.WriteAllText(_FilePath, item);
        }
        catch (Exception exp)
        {
            _logger.LogError(exp, "Error Could not Write to File {exp}", _FilePath);
        }
    }
}