using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TaskTracker.Source.FileHandler;

public interface IFileHandler
{
    public T ReadFromFile<T>();

    public void WriteToFile<T>(T data);

}