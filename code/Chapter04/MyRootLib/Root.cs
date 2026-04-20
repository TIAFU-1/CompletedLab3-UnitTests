using System;

namespace MyRootLib
{
    public class Root
    {
        public static double MyPow(double baseNum, double exp, double? thirdExp = null)
        {
            double result = Math.Pow(baseNum, exp);
            
            if (thirdExp.HasValue)
            {
                result = Math.Pow(result, thirdExp.Value);
            }
            
            return result;
        }
    }
}