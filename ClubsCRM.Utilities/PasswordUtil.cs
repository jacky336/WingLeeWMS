using Org.BouncyCastle.Crypto.Digests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ClubsCRM.Utilities
{
	[Flags]
	public enum PasseordCategory : byte
	{
		NONE = 0x00,
		DIGIT = 0x01,
		LOWER = 0x02,
		UPPER = 0x04
	}


	[Flags]
	public enum PasseordCombination : byte
	{
		NONE = 0x00,
		DIGIT = 0x01,
		LOWER = 0x02,
		DIGIT_LOWER = 0x03,
		UPPER = 0x04,
		DIGIT_UPPER = 0x05,
		LOWER_UPPER = 0x06,
		DIGIT_LOWER_UPPER = 0x07
	}


	public class PasswordUtil
	{


		private string[] _blockDictionary = { "012", "123", "234",
													"345", "456", "567",
													"678", "789", "890",
													"901", "abc", "bcd",
													"cde", "def", "efg",
													"fgh", "ghi", "hij",
													"ijk", "jkl", "klm",
													"lmn", "mno", "nop",
													"opq", "pqr", "qrs",
													"rst", "stu", "tuv",
													"uvw", "vwx", "wxy"
													};
		private string _tripleRepetitiveCharPtn = @"([\w\-\#\@\%\$\&])\1\1";
		private string _nonWordPtn = @"\W";
		private string _digitPtn = @"\d";
		private string _lowerPtn = @"[a-z]";
		private string _upperPtn = @"[A-Z]";


		/// <summary>
		/// determine whether any char other than digits, letters and undercore shows up in the passed string
		/// </summary>
		/// <param name="strPwd">the string to check against</param>
		/// <returns>ture if it contains, otherwise false</returns>
		public bool containNonWordChar(string strPwd)
		{
			if (string.IsNullOrWhiteSpace(strPwd))
			{
				throw new Exception("The value passed is invalid string.");
			}
			else
			{
				if (Regex.IsMatch(strPwd, _nonWordPtn, RegexOptions.IgnoreCase))
				{
					return true;
				}
				return false;
			}
		}


		/// <summary>
		/// determine whether a string contains consecutive alphanumeric string
		/// </summary>
		/// <param name="strPwd">the string to check against</param>
		/// <returns>ture if it contains, otherwise false</returns>
		public bool containConsecutiveAlphanumeric(string strPwd)
		{
			if (string.IsNullOrWhiteSpace(strPwd))
			{
				throw new Exception("The value passed is invalid string.");
			}
			else
			{
				foreach (string blocked in _blockDictionary)
				{
					if (strPwd.ToLower().Contains(blocked))
					{
						return true;
					}
				}
				return false;
			}
		}


		/// <summary>
		/// determine whether a char shows more than 2 times in succession 
		/// </summary>
		/// <param name="strPwd">the string to check against</param>
		/// <returns>ture if it contains, otherwise false</returns>
		public bool containTripleRepetitiveChar(string strPwd)
		{
			if (string.IsNullOrWhiteSpace(strPwd))
			{
				throw new Exception("The value passed is invalid string.");
			}
			else
			{
				if (Regex.IsMatch(strPwd, _tripleRepetitiveCharPtn, RegexOptions.IgnoreCase))
				{
					return true;
				}
				return false;
			}
		}


		/// <summary>
		/// determine which groups of char does the string contain 
		/// </summary>
		/// <param name="strPwd">the string to check against</param>
		/// <returns>enum</returns>
		public PasseordCombination combination(string strPwd)
		{
			PasseordCategory categories = PasseordCategory.NONE;

			if (string.IsNullOrWhiteSpace(strPwd))
			{
				throw new Exception("The value passed is invalid string.");
			}
			else
			{
				if (Regex.IsMatch(strPwd, _digitPtn))
				{
					categories = categories | PasseordCategory.DIGIT;
				}

				if (Regex.IsMatch(strPwd, _lowerPtn))
				{
					categories = categories | PasseordCategory.LOWER;
				}

				if (Regex.IsMatch(strPwd, _upperPtn))
				{
					categories = categories | PasseordCategory.UPPER;
				}
			}

			return (PasseordCombination)categories;
		}


		public string ComputeKeccak256Hash(string input)
		{
			KeccakDigest keccak = new KeccakDigest(256);
			byte[] inputBytes = Encoding.UTF8.GetBytes(input);
			keccak.BlockUpdate(inputBytes, 0, inputBytes.Length);

			byte[] hash = new byte[keccak.GetDigestSize()];
			keccak.DoFinal(hash, 0);

			// Convert byte array to hexadecimal string
			StringBuilder sb = new StringBuilder(hash.Length * 2);
			foreach (byte b in hash)
			{
				sb.Append(b.ToString("x2"));
			}

			return sb.ToString();
		}

		public string md5Pwd(string strPwd)
		{
			MD5 md5Hash = MD5.Create();
			string hash = GetMd5Hash(md5Hash, strPwd);

			return hash;
		}

		private string GetMd5Hash(MD5 md5Hash, string input)
		{
			input += "lxjlhahiohlhxjlkl";

			// Convert the input string to a byte array and compute the hash. 
			byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

			// Create a new Stringbuilder to collect the bytes 
			// and create a string.
			StringBuilder sBuilder = new StringBuilder();

			// Loop through each byte of the hashed data  
			// and format each one as a hexadecimal string. 
			for (int i = 0; i < data.Length; i++)
			{
				sBuilder.Append(data[i].ToString("x2"));
			}

			// Return the hexadecimal string. 
			return sBuilder.ToString();
		}
	}

}
