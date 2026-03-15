using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public class UseTabularElementRule
    {
        public int? TabularRuleId { get; set; } 
        public InteractWithElement DataRowLocator { get; set; }
        public InteractWithElement RowHeaderLocator { get; set; }
        public InteractWithElement DataColumnLocator { get; set; }

        public List<TableCellRule> CellRuleList { get; set; }
 
    }

    public class TableCellRule
    {
        public int? CellRuleId { get; set; }

        public string TextIdentifier { get; set; }
        public int? PositionalIdentifier_Start { get; set; }
        public int? PositionalIdentifier_End { get; set; }

        public string DerivedTextIdentifier { get; set; }

        public InteractWithElement HowToFindCellItem { get; set; }
        public UseElementRule HowToUseCellItem { get; set; }
    }


}
