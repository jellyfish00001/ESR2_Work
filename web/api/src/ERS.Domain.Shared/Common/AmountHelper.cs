using System;
using System.Collections.Generic;
using System.Linq;

namespace ERS
{
    /// <summary>
    /// 金額四捨五入、匯率換算、比例分攤與比對共用方法（入賬明細等金額計算）
    /// </summary>
    public static class AmountHelper
    {
        /// <summary>
        /// 四捨五入（AwayFromZero）到指定小數位
        /// </summary>
        public static decimal Round(decimal value, int decimals)
        {
            return Math.Round(value, decimals, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// 依匯率換算並四捨五入（AwayFromZero）
        /// </summary>
        public static decimal Exchange(decimal amount, decimal rate, int decimals)
        {
            return Round(amount * rate, decimals);
        }

        /// <summary>
        /// 依權重比例分攤總額，每筆四捨五入（AwayFromZero），尾差放最後一筆
        /// </summary>
        public static List<decimal> Allocate(decimal total, IList<decimal> weights, int decimals)
        {
            List<decimal> result = new List<decimal>();
            if (weights == null || weights.Count == 0)
            {
                return result;
            }

            decimal weightSum = weights.Sum();
            decimal allocated = 0m;
            for (int i = 0; i < weights.Count; i++)
            {
                if (i == weights.Count - 1)
                {
                    result.Add(total - allocated);
                    break;
                }

                decimal share = 0m;
                if (weightSum != 0m)
                {
                    share = Round(total * weights[i] / weightSum, decimals);
                }

                result.Add(share);
                allocated += share;
            }

            return result;
        }

        /// <summary>
        /// 兩個金額四捨五入到指定小數位後是否相等
        /// </summary>
        public static bool IsEqual(decimal left, decimal right, int decimals)
        {
            return Round(left, decimals) == Round(right, decimals);
        }
    }
}
