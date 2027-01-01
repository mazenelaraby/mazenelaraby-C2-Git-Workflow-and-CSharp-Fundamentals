// ==========EMPLOYEE DATA===========
using System.ComponentModel;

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

if (isValid)
{
    // ========== CALCULATIONS ==========

    // Net Sales (T1)

    decimal NetSales = grossMonthlySalary - returnedProductsValue;

    // Commission (T3)
    decimal targetAchievement = (NetSales / monthlySalesTarget) * 100;

    // Return Rate + Penalty (T4)

    // Bonus + Final Compensation (T5)


    // ========== REPORT ==========

    // All the Console.WriteLine lines

}
else
{
    // Print errorMessage

}