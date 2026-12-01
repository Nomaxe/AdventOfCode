using System.Numerics;

namespace AdventOfCode.Utils.Extensions;

internal static partial class EnumarableExtension
{
    extension<T>(IEnumerable<T> list) where T : INumber<T>
    {
        internal long Mul()
        {
            long result = 1;

            foreach (var number in list)
            {
                result *= long.CreateChecked(number);
            }

            return result;
        }
    }
}
