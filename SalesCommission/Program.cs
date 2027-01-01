// ==========EMPLOYEE DATA===========
using System.Runtime.CompilerServices;

string employeeName = "Mona Adel";
decimal basicMonthlySalary = 8000;
decimal grossMonthlySalary = 210000;
decimal returnedProductsValue = 6000;
decimal monthlySalesTarget = 120000;

//==========VALIDATION==============
// isValid, errorMessage
// the checks (task2)


bool isValid = true;
string errorMassage = "";

if (basicMonthlySalary < 0)
{
    isValid = false;
    errorMassage = "Basic salary cannot be negative.";
}
else if (grossMonthlySalary < 0)
{
    isValid = false;
    errorMassage = "Gross sales vannot be negative.";
}
else if (returnedProductsValue < 0)
{
    isValid = false;
    errorMassage = "Returned products value cannot be negative.";
}
else if (returnedProductsValue > grossMonthlySalary)
{
    isValid = false;
    errorMassage = "Returned products value cannot exceed gross sales.";
}
else if (monthlySalesTarget <= 0)
{
    isValid = false;
    errorMassage = "Monthly target must be greater than zero.";
}
if (isValid)
{
    // ========== CALCULATIONS ==========

    // Net Sales (T1)

    decimal NetSales = grossMonthlySalary - returnedProductsValue;

    // Commission (T3)

    // Return Rate + Penalty (T4)

    // Bonus + Final Compensation (T5)


    // ========== REPORT ==========

    // All the Console.WriteLine lines
}
else
{
    // Print errorMessage

}