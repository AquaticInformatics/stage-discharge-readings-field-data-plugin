using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using FileHelpers;

namespace StageDischargeReadings.Helpers
{
    public class CsvDateTimeOffsetConverter : ConverterBase
    {
        private readonly string[] _utcOffsets = { "Z", "zzz", "zz", "z" };
        private const string SecondsFormat = "yyyy-MM-ddTHH:mm:ss";
        private readonly string[] _supportedDateFormats;

        public CsvDateTimeOffsetConverter()
        {
            _supportedDateFormats = CreateDateTimeFormatsWithUtcOffsets();
        }

        private string[] CreateDateTimeFormatsWithUtcOffsets()
        {
            var formats = new List<string>();

            // FieldToString uses the first format, so keep seven fractional digits first.
            for (var digits = 7; digits >= 0; digits--)
            {
                var dateFormat = digits == 0 ? SecondsFormat : SecondsFormat + "." + new string('f', digits);
                formats.AddRange(_utcOffsets.Select(utcOffset => dateFormat + utcOffset));
            }

            return formats.ToArray();
        }


        public override object StringToField(string from)
        {
            if (DateTimeOffset.TryParseExact(from, _supportedDateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dateTimeOffset))
                return dateTimeOffset;

            throw new ConvertException(from, typeof(DateTimeOffset), 
                FormattableString.Invariant($"{from} is not in the expected DateTime format: {string.Join(" or ", _supportedDateFormats)}"));
        }

        public override string FieldToString(object from)
        {
            if (from == null) return "";

            var dateTimeOffset = (DateTimeOffset)from;
            return dateTimeOffset.ToString(_supportedDateFormats[0], CultureInfo.InvariantCulture);
        }
    }
}
