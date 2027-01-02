// ==========EMPLOYEE DATA===========
string employeeName = "Mona Adel";
decimal basicMonthlySalary = 8000;
decimal grossMonthlySalary = 210000;
decimal returnedProductsValue = 6000;
decimal monthlySalesTarget = 120000;

//==========VALIDATION==============
// isValid, errorMessage
// the checks (task2)


bool isValid = true;
string errorMessage = "";

if (basicMonthlySalary < 0)
{
    isValid = false;
    errorMessage = "Basic salary cannot be negative.";
}
else if (grossMonthlySalary < 0)
{
    isValid = false;
    errorMessage = "Gross sales cannot be negative.";
}
else if (returnedProductsValue < 0)
{
    isValid = false;
    errorMessage = "Returned products value cannot be negative.";
}
else if (returnedProductsValue > grossMonthlySalary)
{
    isValid = false;
    errorMessage = "Returned products value cannot exceed gross sales.";
}
else if (monthlySalesTarget <= 0)
{
    isValid = false;
    errorMessage = "Monthly target must be greater than zero.";
}
if (isValid)
{
    // ========== CALCULATIONS ==========

    // Net Sales (T1)

    decimal NetSales = grossMonthlySalary - returnedProductsValue;

    // Commission (T3)
    decimal targetAchievement = (NetSales / monthlySalesTarget) * 100;
    decimal commissionRate = 0;
    if (targetAchievement < 50)
    {
        commissionRate = 0;
    }
    else if (targetAchievement < 100)
    {
        commissionRate = 2;
    }
    else if (targetAchievement < 150)
    {
        commissionRate = 5;
    }
    else if (targetAchievement >= 150)
    {
        commissionRate = 8;
    }

    decimal returnRate = 0;
    if (grossMonthlySalary != 0)
    {
        returnRate = Math.Round((returnedProductsValue / grossMonthlySalary) * 100, 2);
    }




    decimal originalCommission = (NetSales * commissionRate) / 100;

    decimal deducation = 0;

    if (returnRate > 10)
    {
        deducation = originalCommission * (50 / 100);
    }
    decimal finalCommission = originalCommission - deducation;

    // Return Rate + Penalty (T4)

    // Bonus + Final Compensation (T5)

    decimal performanceBonus = 0;
    if (targetAchievement >= 150 & returnRate <= 5)
    {
        performanceBonus = 2000;
    }

    decimal finalCompensation = basicMonthlySalary + finalCommission + performanceBonus;

    // ========== REPORT ==========


    Console.WriteLine("===========SALES REPORT===========");
    Console.WriteLine($"Employee Name : {employeeName}");
    Console.WriteLine($"Basic Salary : {basicMonthlySalary} EGP");
    Console.WriteLine("==================================");
    Console.WriteLine($"Gross Sales : {grossMonthlySalary} EGP");
    Console.WriteLine($"Returned Products : {returnedProductsValue} EGP");
    Console.WriteLine($"Net Sales : {NetSales} EGP");
    Console.WriteLine($"Monthly Target : {monthlySalesTarget} EGP");
    Console.WriteLine($"Target Achievement : {targetAchievement} %");
    Console.WriteLine($"Return Rate : {returnRate}%");
    Console.WriteLine("==================================");
    Console.WriteLine($"Commission Rate : {commissionRate}%");
    Console.WriteLine($"Original Commission : {originalCommission} EGP");
    Console.WriteLine($"Commission Deduction : {deducation} EGP");
    Console.WriteLine($"Final Commission : {finalCommission} EGP");
    Console.WriteLine($"Performance Bonus : {performanceBonus} EGP");
    Console.WriteLine("==================================");
    Console.WriteLine($"Final Compensation : {finalCompensation} EGP");
}
else
{
    // Print errorMessage

}