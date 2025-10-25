using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace RestWithDotNet10.Controllers;

[ApiController]
[Route("[controller]")]
public class MathController : ControllerBase
{
    [HttpGet("sum/{firstNumber}/{secondNumber}")]
    public IActionResult Index(string firstNumber, string secondNumber)
    {
        if (IsNumeric(firstNumber) && IsNumeric(secondNumber))
        {
            var saum = ConvertToDecimal(firstNumber) + ConvertToDecimal(secondNumber);
        }
        return Ok();
    }

    private decimal ConvertToDecimal(string strNumber)
    {
        decimal decimalValue;
        if (decimal.TryParse(
            strNumber,
            System.Globalization.NumberStyles.Any,
            System.Globalization.NumberFormatInfo.InvariantInfo,
            out decimalValue))
        {
            return decimalValue;
        }

        return 0;
    }

    private bool IsNumeric(string strNumber)
    {
        decimal decimalValue;
        bool isNumber = decimal.TryParse(
            strNumber,
            System.Globalization.NumberStyles.Any,
            System.Globalization.NumberFormatInfo.InvariantInfo,
            out decimalValue);

        return isNumber;
    }
}
