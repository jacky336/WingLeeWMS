using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Utilities.Encoders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace WebApplication.Common
{
    public class EncryptionUtil
    {
        public string ComputeKeccak256Hash(string input)
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(input);
            IDigest keccak256Digest = new KeccakDigest(256);

            byte[] hashBytes = new byte[keccak256Digest.GetDigestSize()];
            keccak256Digest.BlockUpdate(inputBytes, 0, inputBytes.Length);
            keccak256Digest.DoFinal(hashBytes, 0);

            string hash = Hex.ToHexString(hashBytes);
            return hash;
        }
    }
}