using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common
{
    public class ResultT<T> : Result
    {
        public T Value { get; }
        protected ResultT(bool success, string error, T value) : base(success, error)
        {
            Value = value;
        }

        public static ResultT<T> Success(T value)
        {
            return new ResultT<T>(true, "", value);
        }

        public static ResultT<T> Failure()
        {
            return new ResultT<T>(false, "", default(T));
        }
        public static ResultT<T> Failure(string error)
        {
            return new ResultT<T>(false, error, default(T));
        }
    }
}
