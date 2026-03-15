using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Text;

namespace LearnMe.HepMe
{
    public class ConversionHelper
    {
 
        public static string StringToHexidecimal(string sourcetext)
        {
            byte[] byteArray;
            StringBuilder hexNumbers = new StringBuilder();

            byteArray = ASCIIEncoding.ASCII.GetBytes(sourcetext);

            for (int i = 0; i <= byteArray.Length - 1; i++)
                hexNumbers.Append(byteArray[i].ToString("x").ToUpper().PadLeft(2, '0'));
            return hexNumbers.ToString();
        }

        public static int StringToInt(string stringVal, int defaultVal = 0)
        {
            int retVal = defaultVal;

            int.TryParse(stringVal, out retVal);

            return retVal;
        }

        public static Guid? ObjToGuid(object val)
        {
            Guid? retVal = null;

            if ((!DBNull.Value.Equals(val) && val != null))
            {
                retVal = Guid.Parse(ObjToString(val));
            }
            return retVal;
        }

        public static DateTime? ObjToDate(object val)
        {
            DateTime? retVal = null;

            DateTime tmpRetVal;
            if ((!DBNull.Value.Equals(val) && val != null))
            {
                var valStr = val.ToString().Trim();
                if ((valStr.Length == 8 && !valStr.Contains(" ")))
                {
                    if ((DateTime.TryParseExact(valStr, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out tmpRetVal)))
                        retVal = tmpRetVal;
                }
                else if ((valStr.Length == 14 && !valStr.Contains(" ")))
                {
                    if ((DateTime.TryParseExact(valStr, "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out tmpRetVal)))
                        retVal = tmpRetVal;
                }
                else if ((DateTime.TryParse(valStr.ToString(), out tmpRetVal)))
                    retVal = tmpRetVal;
            }

            return retVal;
        }


        public static string ObjToString(object val, string valIfNull = null)
        {
            string retVal = null;

            if ((!DBNull.Value.Equals(val) && val != null))
                retVal = val.ToString();
            else
                retVal = valIfNull;

            return retVal;
        }


        public static short BoolToInt(bool blnValue)
        {
            short retVal;
            if ((blnValue))
                retVal = 1;
            else
                retVal = 0;
            return retVal;
        }

        public static DateTime? StringToDateTime(string textValue)
        {
            DateTime? retval = null;

            if(!string.IsNullOrEmpty(textValue))
            {
                var myArr = textValue.Split(':');
                if(myArr.Length > 1)
                {
                    retval = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, ObjToInteger(myArr[0]), ObjToInteger(myArr[1]),0);
                }
            }
            return retval;

        }


        public static bool ObjToBool(object Val)
        {
            bool retVal = false;

            if ((!DBNull.Value.Equals(Val) && Val != null))
            {
                bool tmpRetVal;
                var strVal = Val.ToString().Trim().ToLower();

                if ((strVal == "1" || strVal == "true" || strVal == "yes" || strVal == "on"))
                    retVal = true;
                else if ((bool.TryParse(strVal, out tmpRetVal)))
                    retVal = tmpRetVal;
            }

            return retVal;
        }


        public static string BoolToYN(object val)
        {
            var blValue = ObjToBool(val);
            if ((blValue))
                return "Yes";
            else
                return "No";
        }

        public static int ObjToInteger(object val)
        {
            int retVal = 0;

            if ((!DBNull.Value.Equals(val) && val != null))
                int.TryParse(val.ToString(), out retVal);

            return retVal;
        }

        public static int? ObjToIntegerNullable(object val)
        {
            int? retVal = null;

            int outVal;
            if ((!DBNull.Value.Equals(val) && val != null))
            {
                int.TryParse(val.ToString(), out outVal);
                retVal = outVal;
            }

            return retVal;
        }


        public static decimal ObjToDecimal(object val)
        {
            decimal retVal = 0;

            if ((!DBNull.Value.Equals(val) && val != null))
                decimal.TryParse(val.ToString(), out retVal);

            return retVal;
        }


        public static double ObjToDouble(object val)
        {
            double retVal = 0;

            if ((!DBNull.Value.Equals(val) && val != null))
                double.TryParse(val.ToString(), out retVal);

            return retVal;
        }

        public static double? ObjToDoubleNullable(object val)
        {
            double? retVal = null;

            if ((!DBNull.Value.Equals(val) && val != null))
            {
                double outVal = 0;
                if (double.TryParse(val.ToString(), out outVal))
                {
                    retVal = outVal;
                }
            }

            return retVal;
        }

        public static long? ObjToDLongNullable(object val)
        {
            long? retVal = null;            

            if ((!DBNull.Value.Equals(val) && val != null))
            {
                long outVal = 0;
                if(long.TryParse(val.ToString(), out outVal))
                {
                    retVal = outVal;
                }
            }

            return retVal;
        }

        public static string DateToString(DateTime dateValue)
        {
            return dateValue.ToString("dd/MMM/yyyy");
        }

        public static string NumberToString(double numericValue)
        {
            return Math.Round(numericValue, 2).ToString();
        }

        public static Bitmap ResizeImage(Image image, int width, int height)
        {
            var destRect = new Rectangle(0, 0, width, height);
            var destImage = new Bitmap(width, height);

            destImage.SetResolution(image.HorizontalResolution, image.VerticalResolution);

            using (var graphics = Graphics.FromImage(destImage))
            {
                graphics.CompositingMode = CompositingMode.SourceCopy;
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using (var wrapMode = new ImageAttributes())
                {
                    wrapMode.SetWrapMode(WrapMode.TileFlipXY);
                    graphics.DrawImage(image, destRect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, wrapMode);
                }
            }

            return destImage;
        }
    }
}
