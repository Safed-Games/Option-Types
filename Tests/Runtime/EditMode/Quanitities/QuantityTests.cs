#if UNITY_2022_1_OR_NEWER
using System;
using NUnit.Framework;
using SafedGames.UnionTypes.Options;

namespace SafedGames.UnionTypes.Quantities.Tests.Runtime
{
    public sealed class QuantityTests
    {
        public readonly int[] ManyTestValues = { 0, 1, 2, 3 };
        private const int OneTestValue = 100;

        private Quantity<int> _quantityUnderTest;

        [Test]
        public void IsMany_OnMany_ReturnsTrue()
        {
            SetQuantityToMany();
            Assert.True(_quantityUnderTest.IsMany);
        }

        [Test]
        public void IsOne_OnMany_ReturnsFalse()
        {
            SetQuantityToMany();
            Assert.False(_quantityUnderTest.IsOne);
        }

        [Test]
        public void IsZero_OnMany_ReturnsFalse()
        {
            SetQuantityToMany();
            Assert.False(_quantityUnderTest.IsZero);
        }

        [Test]
        public void IsMany_OnOne_ReturnsFalse()
        {
            SetQuantityToOne();
            Assert.False(_quantityUnderTest.IsMany);
        }

        [Test]
        public void IsOne_OnOne_ReturnsTrue()
        {
            SetQuantityToOne();
            Assert.True(_quantityUnderTest.IsOne);
        }

        [Test]
        public void IsZero_OnOne_ReturnsFalse()
        {
            SetQuantityToOne();
            Assert.False(_quantityUnderTest.IsZero);
        }

        [Test]
        public void IsMany_OnZero_ReturnsFalse()
        {
            SetQuantityToZero();
            Assert.False(_quantityUnderTest.IsMany);
        }

        [Test]
        public void IsOne_OnZero_ReturnsFalse()
        {
            SetQuantityToZero();
            Assert.False(_quantityUnderTest.IsOne);
        }

        [Test]
        public void IsZero_OnZero_ReturnsTrue()
        {
            SetQuantityToZero();
            Assert.True(_quantityUnderTest.IsZero);
        }

        [Test]
        public void ManyValues_IsMany_GetsCorrectQuantity()
        {
            SetQuantityToMany();

            Assert.AreEqual(ManyTestValues.Length, _quantityUnderTest.ManyValues.Length);
        }

        [Test]
        public void ManyValues_IsMany_GetsCorrectValues()
        {
            SetQuantityToMany();

            Assert.AreEqual(ManyTestValues, _quantityUnderTest.ManyValues);
        }

        [Test]
        public void ManyValues_IsOne_IsArrayOfOne()
        {
            SetQuantityToOne();

            Assert.AreEqual(1, _quantityUnderTest.ManyValues.Length);
        }

        [Test]
        public void ManyValues_IsOne_IsArrayOfOneWithCorrectValue()
        {
            SetQuantityToOne();

            Assert.AreEqual(OneTestValue, _quantityUnderTest.ManyValues[0]);
        }

        [Test]
        public void ManyValues_IsZero_IsEmpty()
        {
            SetQuantityToZero();

            Assert.IsEmpty(_quantityUnderTest.ManyValues);
        }

        [Test]
        public void OneValue_IsMany_ReturnsSome()
        {
            SetQuantityToMany();

            Assert.IsInstanceOf<Some<int>>(_quantityUnderTest.OneValue);
        }

        [Test]
        public void OneValue_IsMany_ReturnsSomeOfCorrectValue()
        {
            SetQuantityToMany();

            Assert.AreEqual(ManyTestValues[0], _quantityUnderTest.OneValue.OrThrow());
        }

        [Test]
        public void OneValue_IsOne_ReturnsSome()
        {
            SetQuantityToOne();

            Assert.IsInstanceOf<Some<int>>(_quantityUnderTest.OneValue);
        }

        [Test]
        public void OneValue_IsOne_ReturnsSomeOfCorrectValue()
        {
            SetQuantityToOne();

            Assert.AreEqual(OneTestValue, _quantityUnderTest.OneValue.OrThrow());
        }

        [Test]
        public void OneValue_IsZero_ReturnsNone()
        {
            SetQuantityToZero();

            Assert.IsInstanceOf<None<int>>(_quantityUnderTest.OneValue);
        }

        [Test]
        public void ManyValuesOr_IsMany_ReturnsCorrectValues()
        {
            SetQuantityToMany();

            Assert.AreEqual(ManyTestValues, _quantityUnderTest.ManyValuesOr(Array.Empty<int>()));
        }

        [Test]
        public void ManyValuesOr_IsOne_ReturnsCorrectValues()
        {
            SetQuantityToOne();

            var result = _quantityUnderTest.ManyValuesOr(Array.Empty<int>());

            Assert.AreEqual(1, result.Length);
            Assert.AreEqual(OneTestValue, result[0]);
        }

        [Test]
        public void ManyValuesOr_IsZero_ReturnsCorrectValues()
        {
            SetQuantityToZero();

            var expectedResult = new[] { 1, 3 };
            var result = _quantityUnderTest.ManyValuesOr(expectedResult);

            Assert.AreEqual(2, result.Length);
            Assert.AreEqual(expectedResult, result);
        }

        [Test]
        public void OneValueOr_IsMany_ReturnsCorrectValue()
        {
            SetQuantityToMany();

            Assert.AreEqual(ManyTestValues[0], _quantityUnderTest.OneValueOr(123456));
        }

        [Test]
        public void OneValueOr_IsOne_ReturnsCorrectValues()
        {
            SetQuantityToOne();

            Assert.AreEqual(OneTestValue, _quantityUnderTest.OneValueOr(123456));
        }

        [Test]
        public void OneValueOr_IsZero_ReturnsCorrectValues()
        {
            SetQuantityToZero();

            const int EXPECTED_RESULT = 123456;

            Assert.AreEqual(EXPECTED_RESULT, _quantityUnderTest.OneValueOr(EXPECTED_RESULT));
        }

        [Test]
        public void Indexer_IsMany_FirstIndex_ReturnsSome()
        {
            SetQuantityToMany();

            Assert.IsTrue(_quantityUnderTest[0].IsSome);
        }

        [Test]
        public void Indexer_IsMany_FirstIndex_ReturnsSomeOfCorrectValue()
        {
            SetQuantityToMany();

            Assert.AreEqual(ManyTestValues[0], _quantityUnderTest[0].OrThrow());
        }

        [Test]
        public void Indexer_IsMany_FinalIndex_ReturnsSome()
        {
            SetQuantityToMany();

            Assert.IsTrue(_quantityUnderTest[ManyTestValues.Length - 1].IsSome);
        }

        [Test]
        public void Indexer_IsMany_FinalIndex_ReturnsSomeOfCorrectValue()
        {
            SetQuantityToMany();

            Assert.AreEqual(ManyTestValues[^1], _quantityUnderTest[ManyTestValues.Length - 1].OrThrow());
        }

        [Test]
        public void Indexer_IsMany_InvalidIndex_ReturnsNone()
        {
            SetQuantityToMany();

            Assert.IsTrue(_quantityUnderTest[ManyTestValues.Length].IsNone);
        }

        [Test]
        public void Indexer_IsOne_IndexIsZero_ReturnsSome()
        {
            SetQuantityToOne();

            Assert.IsTrue(_quantityUnderTest[0].IsSome);
        }

        [Test]
        public void Indexer_IsOne_IndexIsZero_ReturnsSomeOfCorrectValue()
        {
            SetQuantityToOne();

            Assert.AreEqual(OneTestValue, _quantityUnderTest[0].OrThrow());
        }

        [Test]
        [TestCase(-1)]
        [TestCase(1)]
        [TestCase(999)]
        public void Indexer_IsOne_NonZeroIndex_ReturnsNone(int index)
        {
            SetQuantityToOne();

            Assert.IsTrue(_quantityUnderTest[index].IsNone);
        }

        [Test]
        [TestCase(-1)]
        [TestCase(0)]
        [TestCase(1)]
        [TestCase(999)]
        public void Indexer_IsZero_ReturnsNone(int index)
        {
            SetQuantityToZero();

            Assert.IsTrue(_quantityUnderTest[index].IsNone);
        }

        [Test]
        public void Match_IsMany_ProcessesMany()
        {
            SetQuantityToMany();

            var processed = false;

            _quantityUnderTest.Match(
                ifMany: _ => processed = true,
                ifOne: _ => { },
                ifZero: () => { });

            Assert.IsTrue(processed);
        }

        [Test]
        public void Match_IsMany_DoesNotProcessOne()
        {
            SetQuantityToMany();

            var processed = false;

            _quantityUnderTest.Match(
                ifMany: _ => { },
                ifOne: _ => processed = true,
                ifZero: () => { });

            Assert.IsFalse(processed);
        }

        [Test]
        public void Match_IsMany_DoesNotProcessZero()
        {
            SetQuantityToMany();

            var processed = false;

            _quantityUnderTest.Match(
                ifMany: _ => { },
                ifOne: _ => { },
                ifZero: () => processed = true);

            Assert.IsFalse(processed);
        }

        [Test]
        public void Match_IsOne_ProcessesOne()
        {
            SetQuantityToOne();

            var processed = false;

            _quantityUnderTest.Match(
                ifMany: _ => { },
                ifOne: _ => processed = true,
                ifZero: () => { });

            Assert.IsTrue(processed);
        }

        [Test]
        public void Match_IsOne_DoesNotProcessMany()
        {
            SetQuantityToOne();

            var processed = false;

            _quantityUnderTest.Match(
                ifMany: _ => processed = true,
                ifOne: _ => { },
                ifZero: () => { });

            Assert.IsFalse(processed);
        }

        [Test]
        public void Match_IsOne_DoesNotProcessZero()
        {
            SetQuantityToOne();

            var processed = false;

            _quantityUnderTest.Match(
                ifMany: _ => { },
                ifOne: _ => { },
                ifZero: () => processed = true);

            Assert.IsFalse(processed);
        }

        [Test]
        public void Match_IsZero_ProcessesZero()
        {
            SetQuantityToZero();

            var processed = false;

            _quantityUnderTest.Match(
                ifMany: _ => { },
                ifOne: _ => { },
                ifZero: () => processed = true);

            Assert.IsTrue(processed);
        }

        [Test]
        public void Match_IsZero_DoesNotProcessMany()
        {
            SetQuantityToZero();

            var processed = false;

            _quantityUnderTest.Match(
                ifMany: _ => processed = true,
                ifOne: _ => { },
                ifZero: () => { });

            Assert.IsFalse(processed);
        }

        [Test]
        public void Match_IsZero_DoesNotProcessOne()
        {
            SetQuantityToZero();

            var processed = false;

            _quantityUnderTest.Match(
                ifMany: _ => { },
                ifOne: _ => processed = true,
                ifZero: () => { });

            Assert.IsFalse(processed);
        }

        [Test]
        public void MatchWithReturn_IsMany_ProcessesMany()
        {
            SetQuantityToMany();

            var processed = _quantityUnderTest.Match(
                ifMany: _ => true,
                ifOne: _ => false,
                ifZero: () => false);

            Assert.IsTrue(processed);
        }

        [Test]
        public void MatchWithReturn_IsMany_DoesNotProcessOne()
        {
            SetQuantityToMany();

            var processed = _quantityUnderTest.Match(
                ifMany: _ => false,
                ifOne: _ => true,
                ifZero: () => false);

            Assert.IsFalse(processed);
        }

        [Test]
        public void MatchWithReturn_IsMany_DoesNotProcessZero()
        {
            SetQuantityToMany();

            var processed = _quantityUnderTest.Match(
                ifMany: _ => false,
                ifOne: _ => false,
                ifZero: () => true);

            Assert.IsFalse(processed);
        }

        [Test]
        public void MatchWithReturn_IsOne_ProcessesOne()
        {
            SetQuantityToOne();

            var processed = _quantityUnderTest.Match(
                ifMany: _ => false,
                ifOne: _ => true,
                ifZero: () => false);

            Assert.IsTrue(processed);
        }

        [Test]
        public void MatchWithReturn_IsOne_DoesNotProcessMany()
        {
            SetQuantityToOne();

            var processed = _quantityUnderTest.Match(
                ifMany: _ => true,
                ifOne: _ => false,
                ifZero: () => false);

            Assert.IsFalse(processed);
        }

        [Test]
        public void MatchWithReturn_IsOne_DoesNotProcessZero()
        {
            SetQuantityToOne();

            var processed = _quantityUnderTest.Match(
                ifMany: _ => false,
                ifOne: _ => false,
                ifZero: () => true);

            Assert.IsFalse(processed);
        }

        [Test]
        public void MatchWithReturn_IsZero_ProcessesZero()
        {
            SetQuantityToZero();

            var processed = _quantityUnderTest.Match(
                ifMany: _ => false,
                ifOne: _ => false,
                ifZero: () => true);

            Assert.IsTrue(processed);
        }

        [Test]
        public void MatchWithReturn_IsZero_DoesNotProcessMany()
        {
            SetQuantityToZero();

            var processed = _quantityUnderTest.Match(
                ifMany: _ => true,
                ifOne: _ => false,
                ifZero: () => false);

            Assert.IsFalse(processed);
        }

        [Test]
        public void MatchWithReturn_IsZero_DoesNotProcessOne()
        {
            SetQuantityToZero();

            var processed = _quantityUnderTest.Match(
                ifMany: _ => false,
                ifOne: _ => true,
                ifZero: () => false);

            Assert.IsFalse(processed);
        }

        private void SetQuantityToMany()
        {
            _quantityUnderTest = Many<int>.Of(ManyTestValues);
        }

        private void SetQuantityToOne()
        {
            _quantityUnderTest = One<int>.Of(OneTestValue);
        }

        private void SetQuantityToZero()
        {
            _quantityUnderTest = Zero<int>.Object;
        }
    }
}
#endif
