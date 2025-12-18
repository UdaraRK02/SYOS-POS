using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYOS_POS.SYOSSystem.ReportGenerationSystem
{
    public abstract class ReportGenerator
    {
        // Template Method
        public void GenerateReport()
        {
            FetchData();
            ProcessData();
            DisplayReport();
        }

        // Abstract steps to be implemented by subclasses
        protected abstract void FetchData();
        protected abstract void ProcessData();
        protected abstract void DisplayReport();
    }
}
