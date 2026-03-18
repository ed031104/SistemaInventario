using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public string Error { get; set; }

        protected Result(bool success, string error)
        {
            IsSuccess = success;
            Error = error;
        }

        public static Result Ok()
        {
            return new Result(true, "");
        }
        public static Result Fail()
        {
            return new Result(false, "");
        }
        public static Result Fail(string error)
        {
            return new Result(false, error);
        }
    }
}
