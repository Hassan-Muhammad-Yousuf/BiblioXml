
namespace BiblioXml.Core;

public static class Isbn13
{
    public static int ComputeCheckDigit(string first12Digits)
    {
        if (first12Digits is null || first12Digits.Length != 12)
        {
            throw new ArgumentException(
                "Exactly 12 digits are required.",
                nameof(first12Digits));
        }

        int sum = 0;

        for (int i = 0; i < first12Digits.Length; i++)
        {
            char digit = first12Digits[i];

            if (digit < '0' || digit > '9')
            {
                throw new ArgumentException(
                    "Input must contain only ASCII digits.",
                    nameof(first12Digits));
            }

            int value = digit - '0';
            int weight = i % 2 == 0 ? 1 : 3;

            sum += value * weight;
        }

        return (10 - sum % 10) % 10;
    }

    public static bool IsValid(string isbn)
    {
        if (isbn is null || isbn.Length != 13)
        {
            return false;
        }

        foreach (char character in isbn)
        {
            if (character < '0' || character > '9')
            {
                return false;
            }
        }

        int expectedCheckDigit =
            ComputeCheckDigit(isbn[..12]);

        int actualCheckDigit = isbn[12] - '0';

        return expectedCheckDigit == actualCheckDigit;
    }
}
