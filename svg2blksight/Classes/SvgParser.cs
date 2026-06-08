using System.Xml.Linq;

namespace svg2blksight.Classes
{
    public class SvgParser : IDisposable
    {
        private bool disposedValue;

        private readonly FileStream fileStream;

        private SvgParser(FileStream fileStream)
        {
            this.fileStream = fileStream;
        }

        public static SvgParser CreateSvgParser(FileInfo filePath)
        {
            SvgParser parser = new(fileStream);
            return parser;
        }

        public async Task<IAsyncEnumerable<BaseSvgComponent>> ParseSvg(CancellationToken cancellationToken)
        {
            XDocument svgDocument = await XDocument.LoadAsync(fileStream, LoadOptions.None, cancellationToken);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    fileReader.Complete();
                    fileStream.Dispose();
                }
                disposedValue = true;
            }
        }

        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
