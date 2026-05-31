using System.Threading.Tasks;

namespace Kanty.PlayerPrefs
{
    internal interface IFileStorage
    {
        bool Exists(string fileName);
        
        void Write(string fileName, byte[] data);
        
        Task WriteAsync(string fileName, byte[] data);
        
        byte[] Read(string fileName);

        Task<byte[]> ReadAsync(string fileName);

        void Delete(string fileName);
    }
}