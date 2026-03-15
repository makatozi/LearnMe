using System;
using System.Collections.Generic;
using System.Text;
using LearnMe.DefineMe;
using LearnMe.PersistMe;

namespace LearnMe.InformMe
{
    public class InbuiltFunctionIM
    {
        public static InbuiltFunction GetFunction(int? p_functionId)
        {
            return new InbuiltFunctionPM().GetFunction(p_functionId);
        }


        public static List<InbuiltFunction> GetFunctionList()
        {
            return new InbuiltFunctionPM().GetFunctionList();
        }


        public static int? SaveFunction(InbuiltFunction p_function)
        {
            if (p_function != null)
            {
                if (p_function?.FunctionId == null)
                {
                    return new InbuiltFunctionPM().CreateFunction(p_function);
                }
                else
                {
                    new InbuiltFunctionPM().UpdateFunction(p_function);

                    return p_function.FunctionId;
                }
            }
            return null;
        }

    }
}
