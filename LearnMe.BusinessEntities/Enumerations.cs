using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public enum ActionTypeEnum
    {
        Unknown = 0,
        InputScalar,
        ReadScalar,
        InputTabular,
        ReadTabular,
        SetSelection,
        SendSpecialKey,
        Verify,
        LoadAutomationDriver,
        Navigate,
        FindActivityScope,
        LocateElement,
        Abort,
        GetAttribute,
        GetProperty,
        ClickOnElement,
        SendText
    }

    public enum ActionStatusEnum
    {
        Other = 0,
        PreAction,
        Success,
        Fail,
        Error,
    }

    public enum InputEffectEnum
    {
        None = 0,
        URLChange,
        ContentChange,
        Skipped
    }

    public enum DataTypeEnum
    {
        Text = 0,
        Number,
        Date,
        Boolean,
        Tabular,
        Clickable,
        Other
    }

    public enum ProcessModeEnum
    {
        Input = 0,
        Read,
        Verify
    }

    public enum MoveDirectionEnum
    {
        Up = 0,
        Down
            
    }


    public enum InputGroupTypeEnum
    {
        Unknown = 0,
        Click,
        TextEntry,
        SingleSelect,
        MultiSelect,
        ListSingleSelect,
        ListMultiSelect,
        CustomSelect,
        TextInputSelect,
        Table,
        Date
    }

    public enum SpecialKeysEnum
    {
        None = 0,
        Esc,
        Up,
        Down,
        Left,
        Right,
        PgUp,
        PgDown,
        Home,
        End,
        Enter
    }


    public enum ElementTypeEnum
    {
        Unknown = 0,
        Button,
        Link,
        TextBox,
        CheckBox,
        RadioButton,
        Select,
        SelectOption,
        TextArea,
        Label,
        Span,
        Div,
        Table,
        TableHeaderRow,
        TableRow,
        TableCell,
        Break,
        Input,
        IFrame,
    }

    public enum NavigationTypeEnum
    {
        PageURL,
        ElementXPath,
        ElementId
    }

    public enum ElementAttributeEnum
    {
        Unknown = 0,
        Id,
        Name,
        Title,
        Value,
        Placeholder,
        InnerText,
    }

    public enum ElementPropertyEnum
    {
        Unknown = 0,
        Exists,
        Visible,
        Enabled,
        BorderColor

    }


    public enum InputTypeEnum
    {
        Unknown = 0,
        MouseClick,
        Keyboard
    }

    public enum TreeNodeTypeEnum
    {
        AttributeFolder,
        Attribute,
        Element,
        ActivityPlan,
        Activity,
        ActivitySwitch,
        ActivitySwitch_TruePath,
        ActivitySwitch_FalsePath,
        ActivitySwitch_Unconditional,
        ActivitySwitch_ConditionalActivity,
        ActivityTrace
    }

    public enum WebBrowserTypeEnum
    {
        Unknown = 0,
        Chrome,
        Edge,
        Firefox
    }

    public enum ContextMenuTypeEnum
    {
        Element,
        Activity

    }

    public enum PopulationSchemeEnum
    {
        Shallow,
        Deep
    }


    public enum ElementPathDirectionEnum
    {
        Descendant = 0,
        Ancestor
            
    }

    public enum ElementPathContextEnum
    {
        Relative,
        Absolute
    }


    public enum SelectionTypeEnum
    {
        MatchiingIdentifier = 0,
        First,
        Last,
        All
    }
}
