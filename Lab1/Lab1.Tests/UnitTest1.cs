using NUnit.Framework;
using System;
using Lab1.Core;
using NUnit.Framework.Legacy;

namespace Lab1.Tests
{
    [TestFixture]
    public class Lab1FunctionsTests
    {
        [Test]
        public void SortArray_UnsortedArray_ReturnsSortedArray()
        {
            int[] input = { 5, 2, 8, 1, 9, 3 };
            int[] expected = { 1, 2, 3, 5, 8, 9 };
            ClassicAssert.AreEqual(expected, Lab1Functions.SortArray(input));
        }

        [Test]
        public void SortArray_AlreadySorted_ReturnsSameArray()
        {
            int[] input = { 1, 2, 3, 4, 5 };
            int[] expected = { 1, 2, 3, 4, 5 };
            ClassicAssert.AreEqual(expected, Lab1Functions.SortArray(input));
        }

        [Test]
        public void SortArray_EmptyArray_ReturnsEmptyArray()
        {
            int[] input = { };
            int[] expected = { };
            ClassicAssert.AreEqual(expected, Lab1Functions.SortArray(input));
        }

        [Test]
        public void SortArray_SingleElement_ReturnsSameArray()
        {
            int[] input = { 42 };
            int[] expected = { 42 };
            ClassicAssert.AreEqual(expected, Lab1Functions.SortArray(input));
        }

        [Test]
        public void SortArray_NegativeNumbers_ReturnsSortedArray()
        {
            int[] input = { -3, -1, -7, 0, 5, -2 };
            int[] expected = { -7, -3, -2, -1, 0, 5 };
            ClassicAssert.AreEqual(expected, Lab1Functions.SortArray(input));
        }

        [Test]
        public void SortArray_NullInput_ThrowsArgumentNullException()
        {
            ClassicAssert.Throws<ArgumentNullException>(() => Lab1Functions.SortArray(null));
        }

        [Test]
        public void SortArray_DoesNotModifyOriginalArray()
        {
            int[] input = { 3, 1, 2 };
            int[] original = { 3, 1, 2 };
            Lab1Functions.SortArray(input);
            ClassicAssert.AreEqual(original, input);
        }

        [Test]
        public void IsPalindrome_SimplePalindrome_ReturnsTrue()
        {
            ClassicAssert.IsTrue(Lab1Functions.IsPalindrome("radar"));
        }

        [Test]
        public void IsPalindrome_NotPalindrome_ReturnsFalse()
        {
            ClassicAssert.IsFalse(Lab1Functions.IsPalindrome("hello"));
        }

        [Test]
        public void IsPalindrome_EmptyString_ReturnsTrue()
        {
            ClassicAssert.IsTrue(Lab1Functions.IsPalindrome(""));
        }

        [Test]
        public void IsPalindrome_SingleCharacter_ReturnsTrue()
        {
            ClassicAssert.IsTrue(Lab1Functions.IsPalindrome("a"));
        }

        [Test]
        public void IsPalindrome_WithSpacesAndCase_ReturnsTrue()
        {
            ClassicAssert.IsTrue(Lab1Functions.IsPalindrome("A man a plan a canal Panama"));
        }

        [Test]
        public void Factorial_Zero_ReturnsOne()
        {
            ClassicAssert.AreEqual(1, Lab1Functions.Factorial(0));
        }

        [Test]
        public void Factorial_One_ReturnsOne()
        {
            ClassicAssert.AreEqual(1, Lab1Functions.Factorial(1));
        }

        [Test]
        public void Factorial_Five_Returns120()
        {
            ClassicAssert.AreEqual(120, Lab1Functions.Factorial(5));
        }

        [Test]
        public void Factorial_Ten_Returns3628800()
        {
            ClassicAssert.AreEqual(3628800, Lab1Functions.Factorial(10));
        }

        [Test]
        public void Factorial_Negative_ThrowsArgumentException()
        {
            ClassicAssert.Throws<ArgumentException>(() => Lab1Functions.Factorial(-5));
        }

        [Test]
        public void Factorial_TooLarge_ThrowsArgumentOutOfRangeException()
        {
            ClassicAssert.Throws<ArgumentOutOfRangeException>(() => Lab1Functions.Factorial(21));
        }

        [Test]
        public void Fibonacci_Position0_Returns0()
        {
            ClassicAssert.AreEqual(0, Lab1Functions.Fibonacci(0));
        }

        [Test]
        public void Fibonacci_Position1_Returns1()
        {
            ClassicAssert.AreEqual(1, Lab1Functions.Fibonacci(1));
        }

        [Test]
        public void Fibonacci_Position10_Returns55()
        {
            ClassicAssert.AreEqual(55, Lab1Functions.Fibonacci(10));
        }

        [Test]
        public void Fibonacci_Position20_Returns6765()
        {
            ClassicAssert.AreEqual(6765, Lab1Functions.Fibonacci(20));
        }

        [Test]
        public void Fibonacci_NegativePosition_ThrowsArgumentException()
        {
            ClassicAssert.Throws<ArgumentException>(() => Lab1Functions.Fibonacci(-1));
        }

        [Test]
        public void Fibonacci_TooLargePosition_ThrowsArgumentOutOfRangeException()
        {
            ClassicAssert.Throws<ArgumentOutOfRangeException>(() => Lab1Functions.Fibonacci(93));
        }

        [Test]
        public void FindSubstring_SubstringExists_ReturnsIndex()
        {
            ClassicAssert.AreEqual(6, Lab1Functions.FindSubstring("hello world", "world"));
        }

        [Test]
        public void FindSubstring_SubstringAtStart_ReturnsZero()
        {
            ClassicAssert.AreEqual(0, Lab1Functions.FindSubstring("hello world", "hello"));
        }

        [Test]
        public void FindSubstring_SubstringNotFound_ReturnsMinusOne()
        {
            ClassicAssert.AreEqual(-1, Lab1Functions.FindSubstring("hello world", "xyz"));
        }

        [Test]
        public void FindSubstring_EmptySubstring_ReturnsZero()
        {
            ClassicAssert.AreEqual(0, Lab1Functions.FindSubstring("hello", ""));
        }

        [Test]
        public void FindSubstring_SubstringLongerThanText_ReturnsMinusOne()
        {
            ClassicAssert.AreEqual(-1, Lab1Functions.FindSubstring("hi", "hello"));
        }

        [Test]
        public void FindSubstring_NullText_ThrowsArgumentNullException()
        {
            ClassicAssert.Throws<ArgumentNullException>(() => Lab1Functions.FindSubstring(null, "a"));
        }

        [Test]
        public void FindSubstring_NullSubstring_ThrowsArgumentNullException()
        {
            ClassicAssert.Throws<ArgumentNullException>(() => Lab1Functions.FindSubstring("abc", null));
        }

        [Test]
        public void IsPrime_Two_ReturnsTrue()
        {
            ClassicAssert.IsTrue(Lab1Functions.IsPrime(2));
        }

        [Test]
        public void IsPrime_Seventeen_ReturnsTrue()
        {
            ClassicAssert.IsTrue(Lab1Functions.IsPrime(17));
        }

        [Test]
        public void IsPrime_Four_ReturnsFalse()
        {
            ClassicAssert.IsFalse(Lab1Functions.IsPrime(4));
        }

        [Test]
        public void IsPrime_One_ReturnsFalse()
        {
            ClassicAssert.IsFalse(Lab1Functions.IsPrime(1));
        }

        [Test]
        public void IsPrime_Zero_ReturnsFalse()
        {
            ClassicAssert.IsFalse(Lab1Functions.IsPrime(0));
        }

        [Test]
        public void IsPrime_Negative_ReturnsFalse()
        {
            ClassicAssert.IsFalse(Lab1Functions.IsPrime(-7));
        }

        [Test]
        public void ReverseInteger_PositiveNumber_ReturnsReversed()
        {
            ClassicAssert.AreEqual(321, Lab1Functions.ReverseInteger(123));
        }

        [Test]
        public void ReverseInteger_NegativeNumber_ReturnsReversed()
        {
            ClassicAssert.AreEqual(-21, Lab1Functions.ReverseInteger(-120));
        }

        [Test]
        public void ReverseInteger_Zero_ReturnsZero()
        {
            ClassicAssert.AreEqual(0, Lab1Functions.ReverseInteger(0));
        }

        [Test]
        public void ReverseInteger_Overflow_ReturnsZero()
        {
            ClassicAssert.AreEqual(0, Lab1Functions.ReverseInteger(1534236469));
        }

        [Test]
        public void ReverseInteger_SingleDigit_ReturnsSame()
        {
            ClassicAssert.AreEqual(7, Lab1Functions.ReverseInteger(7));
        }

        [Test]
        public void ReverseInteger_TrailingZero_RemovesZero()
        {
            ClassicAssert.AreEqual(21, Lab1Functions.ReverseInteger(120));
        }

        [Test]
        public void ToRoman_One_ReturnsI()
        {
            ClassicAssert.AreEqual("I", Lab1Functions.ToRoman(1));
        }

        [Test]
        public void ToRoman_Four_ReturnsIV()
        {
            ClassicAssert.AreEqual("IV", Lab1Functions.ToRoman(4));
        }

        [Test]
        public void ToRoman_Nine_ReturnsIX()
        {
            ClassicAssert.AreEqual("IX", Lab1Functions.ToRoman(9));
        }

        [Test]
        public void ToRoman_FortyNine_ReturnsXLIX()
        {
            ClassicAssert.AreEqual("XLIX", Lab1Functions.ToRoman(49));
        }

        [Test]
        public void ToRoman_ThreeThousandNineHundredNinetyNine_ReturnsMMMCMXCIX()
        {
            ClassicAssert.AreEqual("MMMCMXCIX", Lab1Functions.ToRoman(3999));
        }

        [Test]
        public void ToRoman_Zero_ThrowsArgumentOutOfRangeException()
        {
            ClassicAssert.Throws<ArgumentOutOfRangeException>(() => Lab1Functions.ToRoman(0));
        }

        [Test]
        public void ToRoman_Negative_ThrowsArgumentOutOfRangeException()
        {
            ClassicAssert.Throws<ArgumentOutOfRangeException>(() => Lab1Functions.ToRoman(-5));
        }

        [Test]
        public void ToRoman_TooLarge_ThrowsArgumentOutOfRangeException()
        {
            ClassicAssert.Throws<ArgumentOutOfRangeException>(() => Lab1Functions.ToRoman(4000));
        }
    }
}