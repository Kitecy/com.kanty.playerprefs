namespace Kanty.PlayerPrefs
{
    internal class XOREncryptor : IEncryptor
    {
        private readonly byte[] _key;
        
        public XOREncryptor(byte[] key)
        {
            _key = (byte[])key.Clone();
        }
        
        public byte[] Encrypt(byte[] data)
        {
            byte[] result = new byte[data.Length];

            for (int i = 0; i < data.Length; i++)
            {
                result[i] = (byte)(data[i] ^ _key[i % _key.Length]);
            }
            
            return result;
        }

        public byte[] Decrypt(byte[] data)
        {
            byte[] result = new byte[data.Length];

            for (int i = 0; i < data.Length; i++)
            {
                result[i] = (byte)(data[i] ^ _key[i % _key.Length]);
            }
            
            return result;
        }
    }
}