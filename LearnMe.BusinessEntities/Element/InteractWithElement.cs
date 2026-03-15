namespace LearnMe.DefineMe
{
    public class InteractWithElement
    {
        public int? ProcedureId { get; set; }

         
        public string Title { get; set; }
        public LocateElement LocateElementDetail { get; set; }

        public InputSpecification InputDetail { get; set; }


        public InteractWithElement NextStep { get; set; }

        public bool IsEmpty
        {
            get
            {
                bool r_isEmpty = true;

                if (LocateElementDetail != null && (LocateElementDetail.Locator != null || LocateElementDetail.TargetAttributeDetail != null))
                {
                    r_isEmpty = false;
                }
                else if (InputDetail != null)
                {
                    r_isEmpty = false;
                }
                return r_isEmpty;
            }
        }
    }
}