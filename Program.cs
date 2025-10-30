using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DZ_06_3
{
    internal class TempFileWriter : IDisposable
    {
        private StreamWriter? _writer;
        private bool _disposed;

        public string FilePath { get; }

        public TempFileWriter()
        {
            FilePath = Path.GetTempFileName();
            _writer = new StreamWriter(FilePath, append: true, Encoding.UTF8);
            Console.WriteLine($"Створено тимчасовий файл: {FilePath}");
        }

        public void WriteLine(string text)
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(TempFileWriter), "Неможливо записати - об'єкт уже звільнено.");

            _writer!.WriteLine(text);
            _writer.Flush();
        }

        public void Dispose()
        {
            if (_disposed) return;

            _writer?.Close();
            _writer?.Dispose();
            _disposed = true;

            Console.WriteLine("Ресурси звільнено, файл закрито.");
        }
    }

    internal static class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            using (var temp = new TempFileWriter())
            {
                temp.WriteLine("Перша строка у тимчасовий файл.");
                temp.WriteLine("Друга строка.");
            }

            Console.WriteLine("Після using - об'єкт знищено, запис більше неможливий.");

            try
            {
                var writer = new TempFileWriter();
                writer.Dispose();
                writer.WriteLine("Цей запис повинен викликати виняток.");
            }
            catch (ObjectDisposedException ex)
            {
                Console.WriteLine($"Очікуваний виняток: {ex.Message}");
            }
        }
    }
}
