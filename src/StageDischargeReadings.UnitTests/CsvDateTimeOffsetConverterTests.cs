using System;
using FileHelpers;
using FluentAssertions;
using NUnit.Framework;
using StageDischargeReadings.Helpers;

namespace StageDischargeReadings.UnitTests
{
    [TestFixture]
    class CsvDateTimeOffsetConverterTests
    {

        private CsvDateTimeOffsetConverter DateTimeConverter;
        [OneTimeSetUp]
        public void Setup()
        {
            DateTimeConverter = new CsvDateTimeOffsetConverter();
        }

        [TestCase("2017-08-30T13:00:00.1Z", 1000000)]
        [TestCase("2017-08-30T13:00:00.12+04", 1200000)]
        [TestCase("2017-08-30T13:00:00.000-2:00", 0)]
        [TestCase("2017-08-30T13:00:00.1234+08:30", 1234000)]
        [TestCase("2017-08-30T13:00:00.12345-7", 1234500)]
        [TestCase("2017-08-30T13:00:00.123456Z", 1234560)]
        public void FractionalSeconds_AreScaledToTicks(string dateString, int expectedTicks)
        {
            var value = (DateTimeOffset)DateTimeConverter.StringToField(dateString);

            Assert.That(value.Ticks % TimeSpan.TicksPerSecond, Is.EqualTo(expectedTicks));
        }

        [TestCase("2017-08-30T13:00:00.0020409Z")]
        [TestCase("2017-08-30T13:00:00.0000000+11:00")]
        [TestCase("2017-08-30T13:00:00Z")]
        [TestCase("2017-08-30T13:00:00-7:00")]
        [TestCase("2017-08-30T13:00:00+4:00")]
        [TestCase("2017-08-30T13:00:00-0:00")]
        [TestCase("2017-08-30T13:00:00+0:00")]
        [TestCase("2017-08-30T13:00:00+00:00")]
        [TestCase("2017-08-30T13:00:00-00:00")]
        [TestCase("2017-08-30T13:00:00-8")]
        [TestCase("2017-08-30T13:00:00+08")]
        [TestCase("2017-08-30T13:00:00-0")]
        [TestCase("2017-08-30T13:00:00+00")]
        [TestCase("2017-08-30T13:00:00+08:30")]
        [TestCase("2017-08-30T13:00:00-7:30")]
        public void ValidFormats_CanBeParsed_WithoutException(string dateString)
        {
            Action action = () => DateTimeConverter.StringToField(dateString);
            action.ShouldNotThrow();
        }

        [TestCase("2017 -08-30T13:00:00.0000000")]
        [TestCase("2017-08-30T13:00:00")]
        [TestCase("2017-08-30T13:00:00.0000000")]
        [TestCase("2017-08-30T13:00:00+45:00")]
        [TestCase("2017-08-30T13:00:00-18:00")]
        [TestCase("2017-08-40T13:00:00-7:00")]
        [TestCase("2017-00-10T13:00:00-7:00")]
        [TestCase("2017-08-30T13:00:00.12345678Z")]
        [TestCase("2017-08-30T13:00:00.Z")]
        public void InvalidFormats_CannotBeParsed_WithoutThrowingException(string dateString)
        {
            Action action = () => DateTimeConverter.StringToField(dateString);
            action.ShouldThrow<ConvertException>();
        }
    }
}
