using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TaskTracker.Source.FileHandler;

public interface IFileHandler
{
    public List<T> ReadFile<T>();

    public void WriteToFile<T>(List<T> items);

}