using LearnMe.DefineMe;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace LearnMe.DefineMe
{
    public class TreeNodeInfo
    {
        public ElementBranch BranchData { get; set; }

        public ActivityItem ActivityData { get; set; }

        public TreeNodeTypeEnum NodeType { get; set; }

        public bool IsTargetItem { get; set;
        }
        public TreeNode MyNode { get; set; } 
    }
}
