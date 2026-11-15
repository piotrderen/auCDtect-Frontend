using System.Drawing;

namespace auCDtectFrontend
{
    public abstract class AnalyzeResult
    {
        protected string fileName;
        public abstract string FormatResult();
        public abstract Color TextColor { get; }

    }
}
