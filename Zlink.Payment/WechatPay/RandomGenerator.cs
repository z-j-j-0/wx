using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Zlink.Payment.WechatPay
{
    public class RandomGenerator
    {
        private readonly RNGCryptoServiceProvider csp;

        public RandomGenerator()
        {
            csp = new RNGCryptoServiceProvider();
        }

        public int Next(int minValue, int maxExclusiveValue)
        {
            if (minValue >= maxExclusiveValue)
                throw new ArgumentOutOfRangeException("minValue must be lower than maxExclusiveValue");
            long num1 = maxExclusiveValue - (long)minValue;
            long num2 = uint.MaxValue / num1 * num1;
            uint randomUint;
            do
            {
                randomUint = GetRandomUInt();
            }
            while (randomUint >= num2);
            return (int)(minValue + randomUint % num1);
        }

        public uint GetRandomUInt()
        {
            return BitConverter.ToUInt32(GenerateRandomBytes(4), 0);
        }

        private byte[] GenerateRandomBytes(int bytesNumber)
        {
            byte[] data = new byte[bytesNumber];
            csp.GetBytes(data);
            return data;
        }
    }
}
