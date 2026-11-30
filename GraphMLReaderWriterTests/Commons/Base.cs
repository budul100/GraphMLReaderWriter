using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using GraphMLReaderWriterTests.Models;

namespace GraphMLReaderWriterTests.Commons
{
    public abstract class Base
        : IDisposable
    {
        #region Private Fields

        private readonly List<string> tempFiles = new List<string>();

        private bool isDisposed;

        #endregion Private Fields

        #region Public Methods

        public void Dispose()
        {
            Dispose(true);

            GC.SuppressFinalize(this);
        }

        #endregion Public Methods

        #region Protected Methods

        protected static Network GetNetwork()
        {
            var pointA = new Point("A")
            {
                IsImportant = true
            };

            var pointB = new Point("B");
            var pointC = new Point("C")
            {
                IsImportant = true
            };

            var area = new Area("BC")
            {
                Points = [pointB, pointC]
            };

            var locations = new Place[] { pointA, area };

            var linkAB = new Link(pointA, pointB);
            var linkAC = new Link(pointA, pointC);
            var linkBC = new Link(pointC, pointB);

            var links = new Link[] { linkAB, linkAC, linkBC };

            return new Network
            {
                Links = links,
                Places = locations,
            };
        }

        protected static void RunWithCulture(string cultureName, Action action)
        {
            var previous = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo(cultureName);

                action.Invoke();
            }
            finally
            {
                CultureInfo.CurrentCulture = previous;
            }
        }

        protected string CreateTempFile()
        {
            var result = Path.GetTempFileName();

            tempFiles.Add(result);

            return result;
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!isDisposed)
            {
                if (disposing)
                {
                    foreach (var tempFile in tempFiles)
                    {
                        if (File.Exists(tempFile))
                        {
                            File.Delete(tempFile);
                        }
                    }
                }

                isDisposed = true;
            }
        }

        #endregion Protected Methods
    }
}
