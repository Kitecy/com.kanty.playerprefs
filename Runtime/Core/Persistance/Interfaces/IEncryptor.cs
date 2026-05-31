namespace Kanty.PlayerPrefs
{
    internal interface IEncryptor
    {
        byte[] Encrypt(byte[] data);

        byte[] Decrypt(byte[] data);
    }
}
