namespace LearnMe.DefineMe
{
    public class InputSpecification
    {
        public int? ElementUsageRuleId { get; set; }
        public int? InputSpecificationId { get; set; }
        public InputTypeEnum InputType { get; set; }
        public SpecialKeysEnum SpecialKey { get; set; }

        public string InputText { get; set; }

        public bool IsUseDataValue { get; set; }

        public bool IsSelectBeforeInput { get; set; }
    }
}