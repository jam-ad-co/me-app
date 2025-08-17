using App.Shared.Domain.Entites;
using System.Text;

namespace App.Core.Domain.Common.BarcodeTemplates
{
    public class BarcodeTemplate : VersionableAuditableApplicationAggregateRoot<BarcodeTemplate, int>
    {
        public const int TitleMaxLength = 256;
        public const int MaskMaxLength = 64;
        public const int SqlLikeMaskMaxLength = 64;
        public const int DescriptionMaxLength = 1024;

        public static Dictionary<BarcodeSegmentType, char> SegmentCharacters = new()
        {
            [BarcodeSegmentType.ItemCode] = 'C',
            [BarcodeSegmentType.IntegerValue] = 'I',
            [BarcodeSegmentType.DecimalValue] = 'D',
        };

        private BarcodeTemplate()
        {

        }

        public BarcodeTemplate(int id, string title, string mask, BarcodeTemplateType type, bool isActive, string description)
        {
            Id = id;
            Title = title;
            Mask = mask;
            SqlLikeMask = GenerateSqlLikeMask(mask);
            Type = type;
            IsActive = isActive;
            Description = description;

            RaiseCreatedEvent();
        }

        public string Title { get; private set; }
        public string Mask { get; private set; }
        public string SqlLikeMask { get; private set; }
        public BarcodeTemplateType Type { get; private set; }
        public bool IsActive { get; private set; }
        public string Description { get; private set; }

        public void Update(string title, string mask, BarcodeTemplateType type, bool isActive, string description)
        {
            Title = title;
            Mask = mask;
            SqlLikeMask = GenerateSqlLikeMask(mask);
            Type = type;
            IsActive = isActive;
            Description = description;

            RaiseUpdatedEvent();
        }

        public void Delete()
        {
            RaiseDeletedEvent();
        }

        public Dictionary<BarcodeSegmentType, string> GetSegments(string barcode)
        {
            var result = SegmentCharacters.Keys.ToDictionary(k => k, k => "");

            if (string.IsNullOrEmpty(barcode))
                return result;

            if (string.IsNullOrEmpty(Mask))
                return result;

            var builders = SegmentCharacters.Keys.ToDictionary(k => k, k => new StringBuilder());

            for (int i = 0; i < Mask.Length; i++)
            {
                char maskChar = Mask[i];
                char barcodeChar = barcode[i];

                foreach (var kvp in SegmentCharacters)
                {
                    if (kvp.Value == maskChar)
                    {
                        builders[kvp.Key].Append(barcodeChar);
                        break;
                    }
                }
            }

            foreach (var kvp in builders)
            {
                result[kvp.Key] = kvp.Value.ToString();
            }

            return result;
        }

        private string GenerateSqlLikeMask(string mask)
        {
            if (string.IsNullOrWhiteSpace(mask))
                return "";

            mask = mask.Replace("?", "_")
                .Replace("*", "%");

            foreach (var item in SegmentCharacters)
                mask = mask.Replace(item.Value, '_');

            return mask;
        }
    }
}
