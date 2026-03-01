using System;
using System.Collections.Generic;
using System.Text;

namespace ContactosApp.Services
{
    public interface IFileHelper
    {
        string GetLocalFilePath(string fileName);
    }
}
