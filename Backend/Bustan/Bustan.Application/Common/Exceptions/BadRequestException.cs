using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bustan.Application.Common.Exceptions
{
    public class BadRequestException : ApplicationException
    {
        public string MessageKey { get; }
        public object[] Args { get; }

        public BadRequestException(string messageKey, params object[] args)
            : base(messageKey)
        {
            MessageKey = messageKey;
            Args = args;
        }
    }
}
