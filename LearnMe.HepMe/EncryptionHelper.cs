using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace LearnMe.HepMe
{
    public class EncryptionHelper
    {
        public enum EncryptionAlgorithmEnum
        {
            DES = 1,
            Rc2,
            Rijndael,
            TripleDes
        }


        private class DecryptTransformer
        {
            private string _SecurityKey = "";


            public void SetSecurityKey(string Key)
            {
                _SecurityKey = Key;
            }


            public ICryptoTransform GetCryptoTransform(short algorithmId, byte[] IV)
            {
                bool bHasSecuityKey = false;
                if (_SecurityKey.Length != 0)
                    bHasSecuityKey = true;
                byte[] key = Encoding.ASCII.GetBytes(_SecurityKey);

                switch (algorithmId)
                {
                    case (short)EncryptionAlgorithmEnum.DES:
                        {
                            DES des = new DESCryptoServiceProvider();
                            if (bHasSecuityKey)
                                des.Key = key;
                            des.IV = IV;
                            return des.CreateDecryptor();
                        }

                    case (short)EncryptionAlgorithmEnum.Rc2:
                        {
                            RC2 rc = new RC2CryptoServiceProvider();
                            if (bHasSecuityKey)
                                rc.Key = key;
                            rc.IV = IV;
                            return rc.CreateDecryptor();
                        }

                    case (short)EncryptionAlgorithmEnum.Rijndael:
                        {
                            Rijndael rj = new RijndaelManaged();
                            if (bHasSecuityKey)
                                rj.Key = key;
                            rj.IV = IV;
                            return rj.CreateDecryptor();
                        }

                    case (short)EncryptionAlgorithmEnum.TripleDes:
                        {
                            TripleDES tDes = new TripleDESCryptoServiceProvider();
                            if (bHasSecuityKey)
                                tDes.Key = key;
                            tDes.IV = IV;
                            return tDes.CreateDecryptor();
                        }

                    default:
                        {
                            throw new CryptographicException("Algorithm ID '" + algorithmId + "' not supported.");
                        }
                }
            }
        }



        public static string Decrypt(string MainString, string key, short algorithmId, string initializationVector)
        {
            byte[] IV = Convert.FromBase64String(initializationVector);

            DecryptTransformer dt = new DecryptTransformer();
            dt.SetSecurityKey(key);
            byte[] buffer = Convert.FromBase64String(MainString.Trim());
            MemoryStream ms = new MemoryStream(buffer);
            CryptoStream encStream = new CryptoStream(ms, dt.GetCryptoTransform(algorithmId, IV), CryptoStreamMode.Read);
            StreamReader sr = new StreamReader(encStream);
            string val = sr.ReadLine();
            sr.Close();
            encStream.Close();
            ms.Close();
            return val;
        }
    }

}
