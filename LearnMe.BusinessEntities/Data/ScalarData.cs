using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.DefineMe
{
    public class ScalarData
    {
        public string TextValue { get; set; }
        public double? NumericValue { get; set; }
        public DateTime? DateValue { get; set; }
        public bool? BooleanValue { get; set; }

        public static bool operator ==(ScalarData dataItem1, ScalarData dataItem2)
        {
            bool r_isEqual = false;

            if ((object)dataItem1 == null)
            {
                if ((object)dataItem2 == null)
                {
                    r_isEqual = true;
                }
                else
                {
                    r_isEqual = false;
                }
            }
            else if((object)dataItem2 == null)
            {
                if ((object)dataItem1 == null)
                {
                    r_isEqual = true;
                }
                else
                {
                    r_isEqual = false;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(dataItem1.TextValue))
                {
                    if (dataItem1.TextValue == dataItem2.TextValue)
                    {
                        r_isEqual = true;
                    }
                }
                else
                {
                    if (dataItem1.BooleanValue.HasValue)
                    {
                        if (dataItem1.BooleanValue == dataItem2.BooleanValue)
                        {
                            r_isEqual = true;
                        }
                    }
                    else
                    {
                        if (dataItem1.DateValue.HasValue)
                        {
                            if (dataItem1.DateValue == dataItem2.DateValue)
                            {
                                r_isEqual = true;
                            }
                        }
                        else
                        {
                            if (dataItem1.NumericValue.HasValue)
                            {
                                if (dataItem1.NumericValue == dataItem2.NumericValue)
                                {
                                    r_isEqual = true;
                                }
                            }
                        }

                    }

                }
            }
            return r_isEqual;
        }

        public static bool operator !=(ScalarData dataItem1, ScalarData dataItem2)
        {
            return !(dataItem1 == dataItem2);
        }

        public static bool operator >(ScalarData dataItem1, ScalarData dataItem2)
        {
            bool r_isGreater = false;
            if (dataItem1 != null && dataItem2 != null)
            {
                if (dataItem1.DateValue.HasValue)
                {
                    if (dataItem1.DateValue.Value > dataItem2.DateValue.Value)
                    {
                        r_isGreater = true;
                    }
                }
                else
                {
                    if (dataItem1.NumericValue.HasValue)
                    {
                        if (dataItem1.NumericValue.Value > dataItem2.NumericValue.Value)
                        {
                            r_isGreater = true;
                        }
                    }
                }
            }
            return r_isGreater;
        }

        public static bool operator <(ScalarData dataItem1, ScalarData dataItem2)
        {
            bool r_isLess = false;
            if (dataItem1 != null && dataItem2 != null)
            {
                if (dataItem1.DateValue.HasValue)
                {
                    if (dataItem1.DateValue.Value < dataItem2.DateValue.Value)
                    {
                        r_isLess = true;
                    }
                }
                else
                {
                    if (dataItem1.NumericValue.HasValue)
                    {
                        if (dataItem1.NumericValue.Value < dataItem2.NumericValue.Value)
                        {
                            r_isLess = true;
                        }
                    }
                }
            }
            return r_isLess;
        }


    }
}
